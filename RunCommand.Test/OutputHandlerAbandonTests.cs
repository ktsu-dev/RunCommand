// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.RunCommand.Test;

using System.Runtime.InteropServices;

/// <summary>
/// Holds <see cref="OutputHandler"/>'s promise that its actions never run at the same time on the
/// paths where a run gives up on its reads: cancellation, and an action that throws.
/// </summary>
[TestClass]
public class OutputHandlerAbandonTests
{
	private int active;
	private int maxActive;
	private int enteredAfterThrow;
	private volatile bool thrown;

	private void Enter()
	{
		if (thrown)
		{
			Interlocked.Increment(ref enteredAfterThrow);
		}

		int now = Interlocked.Increment(ref active);
		int seen;
		while (now > (seen = Volatile.Read(ref maxActive)) && Interlocked.CompareExchange(ref maxActive, now, seen) != seen)
		{
		}
	}

	private void Exit() => Interlocked.Decrement(ref active);

	private static void SkipOnWindows()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			Assert.Inconclusive("Uses sh. The wait this covers is in platform independent code, so the other legs cover it.");
		}
	}

	[TestMethod]
	public async Task ACancelledRunThrowsOnlyAfterTheRunningActionReturns()
	{
		SkipOnWindows();

		int stdoutChunks = 0;
		OutputHandler handler = new(
			_ =>
			{
				Enter();
				if (Interlocked.Increment(ref stdoutChunks) == 2)
				{
					Thread.Sleep(1500);
				}
				Exit();
			},
			_ =>
			{
				Enter();
				Thread.Sleep(50);
				Exit();
			});

		int activeAtThrow = -1;
		using (CancellationTokenSource cancellation = new(TimeSpan.FromMilliseconds(300)))
		{
			try
			{
				_ = await RunCommand.ExecuteAsync(
					"sh",
					["-c", "echo run1a; sleep 0.1; echo run1b; sleep 30"],
					handler,
					cancellation.Token).ConfigureAwait(false);
				Assert.Fail("Expected the run to be cancelled.");
			}
			catch (OperationCanceledException)
			{
				activeAtThrow = Volatile.Read(ref active);
				thrown = true;
			}
		}

		Assert.AreEqual(2, Volatile.Read(ref stdoutChunks), "The command's second chunk never reached the slow action, so the race was not set up.");
		Assert.AreEqual(0, activeAtThrow, "The cancelled run threw while one of the handler's actions was still running.");

		// The same handler again, as the docs allow. Its standard error action must never run
		// alongside the first run's standard output action.
		thrown = false;
		_ = await RunCommand.ExecuteAsync(
			"sh",
			["-c", "for i in 1 2 3 4 5; do echo run2-$i >&2; sleep 0.1; done"],
			handler).ConfigureAwait(false);

		Assert.AreEqual(1, Volatile.Read(ref maxActive), "Two of the handler's actions ran at the same time.");
	}

	[TestMethod]
	public async Task AFailedRunThrowsOnlyAfterTheOtherStreamsActionReturns()
	{
		SkipOnWindows();

		OutputHandler handler = new(
			_ =>
			{
				Enter();
				try
				{
					// Long enough for the standard error chunk to arrive and wait for its turn, so it
					// is handed over as soon as this action gives up the delivery.
					Thread.Sleep(200);
					throw new InvalidOperationException("stdout action failed");
				}
				finally
				{
					Exit();
				}
			},
			_ =>
			{
				Enter();
				Thread.Sleep(1000);
				Exit();
			});

		int activeAtThrow = -1;
		try
		{
			_ = await RunCommand.ExecuteAsync(
				"sh",
				["-c", "echo out; sleep 0.05; echo err >&2; sleep 30"],
				handler).ConfigureAwait(false);
			Assert.Fail("Expected the standard output action's exception.");
		}
		catch (InvalidOperationException ex) when (ex.Message == "stdout action failed")
		{
			activeAtThrow = Volatile.Read(ref active);
			thrown = true;
		}

		await Task.Delay(1500).ConfigureAwait(false);

		Assert.AreEqual(0, activeAtThrow, "The failed run threw while the other stream's action was still running.");
		Assert.AreEqual(0, Volatile.Read(ref enteredAfterThrow), "An action started after the run had thrown.");
		Assert.AreEqual(1, Volatile.Read(ref maxActive), "Two of the handler's actions ran at the same time.");
	}
}
