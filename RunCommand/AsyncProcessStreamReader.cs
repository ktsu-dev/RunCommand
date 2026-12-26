// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.RunCommand;

using System.Diagnostics;
using System.Linq;
using System.Threading;

internal sealed class AsyncProcessStreamReader(Process process, OutputHandler outputHandler) : IDisposable
{
	private const char ByteOrderMark = '\uFEFF';

	private readonly char[] outputBuffer = new char[4096];
	private readonly char[] errorBuffer = new char[4096];

	private bool outputHasEmitted;
	private bool errorHasEmitted;

	// The two pipes are read concurrently, but their chunks are handed over one at a time. Without
	// this the standard output and standard error delegates ran inside each other on two thread-pool
	// threads, and a caller sharing one List<T> or StringBuilder between them lost lines silently.
	private readonly Lock deliveryLock = new();

	// Set, under deliveryLock, once the run stops waiting for end of stream: after the command has
	// exited and its pipes have gone quiet, when the caller cancels, or when one read fails. A read
	// that is still pending then delivers nothing more, so the handler is never called after the run
	// has completed it. Taking the lock to set it also waits out a delivery already in progress, so
	// the run never returns or throws while one of the handler's actions is still running.
	private bool stoppedDelivering;

	// The Stopwatch timestamp of when a chunk last arrived or a handler last returned, and how many
	// handlers are running now. Together they say whether the pipes have gone quiet.
	private long lastActivity = Stopwatch.GetTimestamp();
	private int handlersRunning;

	/// <summary>
	/// How long both pipes must stay quiet, once the command has exited, before the run stops waiting
	/// for end of stream.
	/// </summary>
	internal static TimeSpan QuietPeriodAfterExit { get; } = TimeSpan.FromMilliseconds(500);

	// Read the raw pipes with the caller's encoding rather than through
	// process.StandardOutput/StandardError. Process builds those StreamReaders with byte-order-mark
	// detection switched on, which replaces the encoding the caller asked for whenever the output
	// happens to begin with a BOM. Output starting with FF FE was decoded as UTF-16LE no matter what
	// OutputHandler.Encoding said, and a strict encoding reported no error on bytes it should have
	// rejected.
	private readonly StreamReader outputStream =
		new(process.StandardOutput.BaseStream, outputHandler.Encoding, detectEncodingFromByteOrderMarks: false);

	private readonly StreamReader errorStream =
		new(process.StandardError.BaseStream, outputHandler.Encoding, detectEncodingFromByteOrderMarks: false);

	// StreamReader skips the encoding's own preamble at the start of a stream whatever
	// detectEncodingFromByteOrderMarks says, so for an encoding that has one (Encoding.UTF8, the
	// default, and Encoding.Unicode among them) the BOM is already gone by the time a chunk arrives.
	// Stripping again there removed a U+FEFF that was real output.
	private readonly bool readerSkipsByteOrderMark = outputHandler.Encoding.GetPreamble().Length > 0;

	public void Dispose()
	{
		outputStream.Dispose();
		errorStream.Dispose();
	}

	/// <summary>
	/// Pumps the process's standard output and standard error to the handler until both pipes reach
	/// end of stream, or until <paramref name="cancellationToken"/> is signalled.
	/// </summary>
	/// <remarks>
	/// A read of a redirected pipe returns on new data or on end of stream, and nothing else — there
	/// is no token that reaches into it, and a pipe read is not reliably interruptible even on the
	/// targets whose <see cref="StreamReader"/> offers a cancellable overload. So cancellation is
	/// handled by giving up on the pending read rather than by cancelling it.
	/// <para>
	/// That distinction is the whole point. End of stream means every handle on the write end has
	/// closed, and killing the command closes only the handles the command itself held: one that a
	/// descendant inherited and carried past its parent's death keeps the pipe open. Waiting for end
	/// of stream after a kill therefore waits on something that may never happen, which left a
	/// cancelled call hanging indefinitely.
	/// </para>
	/// <para>
	/// End of stream can be just as far away when nobody cancels. A background descendant that
	/// inherited the handles keeps the pipes open after the command itself has exited, for as long as
	/// it lives: a build server, a daemon, any <c>cmd &amp;</c> in a script. So once
	/// <paramref name="exited"/> completes, the reads are given until the pipes have been quiet for
	/// <see cref="QuietPeriodAfterExit"/> and are then abandoned too. Quiet rather than a fixed delay,
	/// so a slow handler still gets everything the command wrote before it exited.
	/// </para>
	/// </remarks>
	/// <param name="exited">Completes when the command has exited.</param>
	/// <param name="cancellationToken">The token the caller cancelled the run with.</param>
	internal async Task Start(Task exited, CancellationToken cancellationToken)
	{
		// Continuations run asynchronously because the token's registration completes this source
		// from inside CancellationTokenSource.Cancel(). Run synchronously, they took the whole
		// unwind with them onto the cancelling thread, process-tree kill and the caller's own catch
		// block included, before Cancel() returned. A caller cancelling while holding a lock its
		// cleanup also needs then deadlocked.
		TaskCompletionSource<bool> cancellationSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

		using CancellationTokenRegistration registration = cancellationToken.Register(
			static state => ((TaskCompletionSource<bool>)state!).TrySetResult(true),
			cancellationSource);

		Task cancelled = cancellationSource.Task;

		// Each stream is read until it reports end of stream, not merely until the process exits. A
		// process can exit with far more output still sitting in the pipe than one read returns, and
		// stopping at exit plus a final read silently dropped everything past the first few kilobytes.
		Task outputTask = ReadToEnd(outputStream, outputBuffer, outputHandler.HandleStandardOutputData, isStandardOutput: true);
		Task errorTask = ReadToEnd(errorStream, errorBuffer, outputHandler.HandleStandardErrorData, isStandardOutput: false);
		using CancellationTokenSource stopWatching = new();
		Task quietAfterExit = WaitUntilQuietAfterExit(exited, stopWatching.Token);

		try
		{
			_ = await DrainOrAbandon(outputTask, errorTask, cancelled, quietAfterExit, StopDelivering).ConfigureAwait(false);
		}
		finally
		{
			await stopWatching.CancelAsync().ConfigureAwait(false);
			_ = quietAfterExit.ContinueWith(
				static watcher => _ = watcher.Exception,
				CancellationToken.None,
				TaskContinuationOptions.ExecuteSynchronously,
				TaskScheduler.Default);
		}
	}

	/// <summary>
	/// Completes once the command has exited and neither pipe has delivered anything, nor had a
	/// handler running, for <see cref="QuietPeriodAfterExit"/>.
	/// </summary>
	/// <param name="exited">Completes when the command has exited.</param>
	/// <param name="cancellationToken">Stops the watch once the reads no longer need it.</param>
	private async Task WaitUntilQuietAfterExit(Task exited, CancellationToken cancellationToken)
	{
		await exited.ConfigureAwait(false);

		// What the command wrote before exiting is still being read, so the quiet period starts at
		// exit at the earliest.
		_ = Interlocked.Exchange(ref lastActivity, Stopwatch.GetTimestamp());

		long quietPeriod = (long)QuietPeriodAfterExit.TotalMilliseconds;

		while (true)
		{
			long quietFor = (Stopwatch.GetTimestamp() - Interlocked.Read(ref lastActivity)) * 1000 / Stopwatch.Frequency;

			if (Volatile.Read(ref handlersRunning) == 0 && quietFor >= quietPeriod)
			{
				return;
			}

			await Task.Delay(TimeSpan.FromMilliseconds(Math.Max(1, quietPeriod - quietFor)), cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Makes reads that are still pending deliver nothing more, once a chunk being delivered now has
	/// been handed over.
	/// </summary>
	private void StopDelivering()
	{
		lock (deliveryLock)
		{
			stoppedDelivering = true;
		}
	}

	/// <summary>
	/// Waits for both reads to finish, unless cancellation gets there first or a read fails.
	/// </summary>
	/// <remarks>
	/// A read that fails stops draining its pipe, so the command blocks as soon as it fills that
	/// pipe, and never closes the other one either. Waiting for the other read to finish would then
	/// wait forever, so the first failure is thrown straight away, leaving the other read abandoned.
	/// <para>
	/// The command having exited and its pipes having gone quiet ends the wait as well. The reads are
	/// abandoned then because a descendant still holds the pipes, not because anything went wrong.
	/// </para>
	/// </remarks>
	/// <returns>
	/// <see langword="true"/> when both reads finished, or the pipes went quiet after the command
	/// exited, so the caller may carry on; <see langword="false"/> when cancellation won and the reads
	/// were abandoned.
	/// </returns>
	private static async Task<bool> DrainOrAbandon(Task outputTask, Task errorTask, Task cancelled, Task quietAfterExit, Action stopDelivering)
	{
		List<Task> pending = [outputTask, errorTask, cancelled, quietAfterExit];

		while (pending.Contains(outputTask) || pending.Contains(errorTask))
		{
			Task finished = await Task.WhenAny(pending).ConfigureAwait(false);

			if (ReferenceEquals(finished, cancelled))
			{
				// Waits for a chunk being delivered now before the run throws. Without it the caller's
				// catch block, or the next run on the same handler, ran alongside an action still
				// writing to whatever the two share.
				stopDelivering();
				Abandon(outputTask, errorTask);
				return false;
			}

			if (ReferenceEquals(finished, quietAfterExit) && finished.Status == TaskStatus.RanToCompletion)
			{
				await StopAfterQuiet(outputTask, errorTask, stopDelivering).ConfigureAwait(false);
				return true;
			}

			// Canceled counts as a failure too. A handler that throws OperationCanceledException (its
			// own token's ThrowIfCancellationRequested, or a call it awaited timing out) ends its read
			// Canceled rather than Faulted. Taken for a clean finish, that read stopped draining its
			// pipe while the loop went on waiting for the other one, so the run either reported
			// success or hung on a command blocked writing. Cancellation from the caller's own token
			// arrives through `cancelled` above, never through a read.
			// The watch for quiet after exit only fails or is cancelled once this call is done with
			// it, so it is simply dropped then.
			if (!ReferenceEquals(finished, quietAfterExit) && (finished.IsFaulted || finished.IsCanceled))
			{
				// The other stream's action may be running now. It is waited for, and nothing is
				// delivered after it, for the same reason as on cancellation.
				stopDelivering();
				Abandon(outputTask, errorTask);

				// Awaited rather than inspected so that the handler's exception, or a decode error
				// from a strict encoding, reaches the caller as itself.
				await finished.ConfigureAwait(false);
			}

			_ = pending.Remove(finished);
		}

		return true;
	}

	/// <summary>
	/// Stops waiting for end of stream once the command has exited and its pipes have gone quiet.
	/// </summary>
	/// <param name="outputTask">The standard output read.</param>
	/// <param name="errorTask">The standard error read.</param>
	/// <param name="stopDelivering">Makes pending reads deliver nothing more.</param>
	private static async Task StopAfterQuiet(Task outputTask, Task errorTask, Action stopDelivering)
	{
		stopDelivering();
		Abandon(outputTask, errorTask);

		// A read can have failed between the wait ending and the delivery stopping. That failure is
		// the handler's own, so it is reported rather than abandoned with the rest.
		foreach (Task read in new[] { outputTask, errorTask }.Where(read => read.IsFaulted || read.IsCanceled))
		{
			await read.ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Leaves reads this call has given up on to end however they end, observing the result.
	/// </summary>
	/// <remarks>
	/// Disposing the readers ends an abandoned read, but it ends by faulting, and a faulted task
	/// nobody ever looks at raises <see cref="TaskScheduler.UnobservedTaskException"/> when it is
	/// finalized. Looking at it here keeps a cancelled run from tripping that on an unrelated thread
	/// later. A read that never ends at all costs a buffer until the process handle is released,
	/// which is the price of not waiting on a pipe the caller has already walked away from.
	/// </remarks>
	private static void Abandon(params Task[] reads)
	{
		foreach (Task read in reads)
		{
			_ = read.ContinueWith(
				static abandoned => _ = abandoned.Exception,
				CancellationToken.None,
				TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
				TaskScheduler.Default);
		}
	}

	/// <summary>
	/// Reads a stream until it reports end of stream, handing each chunk to <paramref name="onData"/>.
	/// </summary>
	/// <param name="streamReader">The stream to read.</param>
	/// <param name="buffer">The buffer each read fills.</param>
	/// <param name="onData">The handler each chunk is passed to.</param>
	/// <param name="isStandardOutput">Whether the stream is standard output.</param>
	private Task ReadToEnd(StreamReader streamReader, char[] buffer, Action<string>? onData, bool isStandardOutput) =>
		ReadChunks(streamReader, buffer, chunk =>
		{
			string data = StripLeadingByteOrderMark(chunk, isStandardOutput);

			if (data.Length > 0 && onData is not null)
			{
				_ = Interlocked.Increment(ref handlersRunning);
				_ = Interlocked.Exchange(ref lastActivity, Stopwatch.GetTimestamp());

				try
				{
					lock (deliveryLock)
					{
						if (!stoppedDelivering)
						{
							onData(data);
						}
					}
				}
				finally
				{
					_ = Interlocked.Exchange(ref lastActivity, Stopwatch.GetTimestamp());
					_ = Interlocked.Decrement(ref handlersRunning);
				}
			}
		});

	/// <summary>
	/// Reads <paramref name="reader"/> until end of stream, handing each read to
	/// <paramref name="onChunk"/> without ever splitting a surrogate pair between two chunks.
	/// </summary>
	/// <remarks>
	/// A read stops wherever the buffer fills, which can be between the two halves of a surrogate
	/// pair. Passed on as it was, one chunk ended with a lone high surrogate and the next began with
	/// a lone low surrogate, so a handler that encoded or serialized each chunk on its own wrote two
	/// replacement characters instead of the one character the command printed. A trailing high
	/// surrogate is therefore held back and put in front of the next read, and handed over on its own
	/// only when the stream ends without the low half it was waiting for.
	/// </remarks>
	/// <param name="reader">The reader to drain.</param>
	/// <param name="buffer">The buffer each read fills.</param>
	/// <param name="onChunk">The callback each non-empty chunk is passed to.</param>
	internal static async Task ReadChunks(TextReader reader, char[] buffer, Action<string> onChunk)
	{
		string heldBack = string.Empty;
		int charsRead;
		while ((charsRead = await reader.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0)
		{
			int length = char.IsHighSurrogate(buffer[charsRead - 1]) ? charsRead - 1 : charsRead;
			string data = heldBack + new string(buffer, 0, length);
			heldBack = length == charsRead ? string.Empty : buffer[charsRead - 1].ToString();

			if (data.Length > 0)
			{
				onChunk(data);
			}
		}

		if (heldBack.Length > 0)
		{
			onChunk(heldBack);
		}
	}

	/// <summary>
	/// Drops a byte order mark from the front of a stream's first chunk.
	/// </summary>
	/// <remarks>
	/// Turning off the detection above also turned off the stripping that came with it for an
	/// encoding with no preamble, and a leading U+FEFF in captured output is a change no caller asked
	/// for. Every encoding decodes its own BOM to U+FEFF, so dropping that one character covers each
	/// of them without guessing at the encoding. A BOM belonging to a different encoding no longer
	/// decodes to U+FEFF, which is exactly the case that should surface as mis-decoded bytes rather
	/// than be silently honoured. An encoding with a preamble has had its BOM skipped by the reader
	/// already, so a U+FEFF at the front of its first chunk is content and is kept.
	/// </remarks>
	/// <param name="data">The chunk just read.</param>
	/// <param name="isStandardOutput">Whether the chunk came from standard output.</param>
	/// <returns>The chunk, less a leading byte order mark if this was the stream's first.</returns>
	private string StripLeadingByteOrderMark(string data, bool isStandardOutput)
	{
		bool hasEmitted = isStandardOutput ? outputHasEmitted : errorHasEmitted;

		if (isStandardOutput)
		{
			outputHasEmitted = true;
		}
		else
		{
			errorHasEmitted = true;
		}

		if (hasEmitted || readerSkipsByteOrderMark || data[0] != ByteOrderMark)
		{
			return data;
		}

		return data[1..];
	}
}
