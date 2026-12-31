## v1.9.7 (patch)

Changes since v1.9.6:

- Settle the spin test on one quiet run, not on every run being quiet (Claude)
- Wait for a running output action before a cancelled or failed run throws [patch] (Claude)
- Move the quiet-after-exit stop into its own method (Claude)
- Filter the failed reads with Where (Claude)
- Return once the command exits even if a background child holds the output pipes [patch] (Claude)
- ci: call the shared Update SDKs workflow instead of the inline script (#157) (matt-edmondson)

## v1.9.6 (patch)

Changes since v1.9.5:

- Split RunCommandTests by area so the test project builds again [patch] (#154) (matt-edmondson)
- Never resolve a bare name to a batch file on the overlay PATH [patch] (#140) (matt-edmondson)
- Ask access(X_OK) whether an overlay PATH match may run, on every target [patch] (#141) (matt-edmondson)
- Kill the whole process tree from the netstandard builds where the runtime can [patch] (#142) (matt-edmondson)
- Treat a read whose handler threw OperationCanceledException as failed [patch] (#146) (matt-edmondson)
- Strip a leading byte order mark once, not twice, for an encoding with a preamble [patch] (#147) (matt-edmondson)
- Resolve ".." in a relative executable from where a symlinked working directory points [patch] (#149) (matt-edmondson)
- Deliver a line ending in a bare CR at once instead of on the next write [patch] (#129) (matt-edmondson)
- Look a bare executable name up on the overlay PATH [patch] (#137) (matt-edmondson)
- [patch] End output lines only at CR, LF and CRLF (#136) (matt-edmondson)
- [patch] Keep a surrogate pair in one output chunk (#135) (matt-edmondson)
- Split each run's output into lines in a handler of its own (#132) (matt-edmondson)
- Resolve a relative executable path against WorkingDirectory [patch] (#131) (matt-edmondson)
- Regenerate CompatibilitySuppressions.xml after the Polyfill 11.4.5 bump [patch] (#127) (matt-edmondson)
- [patch] Never run the standard output and standard error delegates at once (Claude)

## v1.9.6-pre.2 (prerelease)

Changes since v1.9.6-pre.1:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.9.6-pre.1 (prerelease)

Changes since v1.9.5:

- Bump the ktsu group with 2 updates (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.9.5 (patch)

Changes since v1.9.4:

- Assert that Cancel() returns and that only the failing kill ran (Claude)
- Merge main into fix/107-trykill-aggregate (Claude)
- [patch] Treat a partly failed process-tree kill as best effort, so Cancel() never throws (matt-edmondson)

## v1.9.4 (patch)

Changes since v1.9.3:

- [patch] Run continuations of the cancellation signal asynchronously, so Cancel() returns before the unwind (matt-edmondson)
- Drop a reused handler's leftover partial line at the start of each run (matt-edmondson)

## v1.9.4-pre.2 (prerelease)

Changes since v1.9.4-pre.1:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.9.4-pre.1 (prerelease)

Changes since v1.9.3:

- Bump the ktsu group with 2 updates (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.9.3 (patch)

Changes since v1.9.2:

- Split the pending-CR handling out of ProcessDataByLine (Claude)
- Mark the line buffers readonly (Claude)
- Scan only new data in LineOutputHandler so long lines cost linear time [patch] (Claude)

## v1.9.2 (patch)

Changes since v1.9.1:

- Move CI onto the shared ci-shared.yml pipeline (Claude)
- Merge main into claude/kill-on-read-fault (Claude)
- Kill the command and rethrow when an output read fails [patch] (Claude)

## v1.9.1 (patch)

Changes since v1.9.0:

- Pin that a command closing its output does not make the reader spin [patch] (Claude)
- Kill the process tree whenever a cancelled wait ends the call [patch] (Claude)

## v1.9.1-pre.1 (prerelease)

Changes since v1.9.0:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.9.0 (minor)

Changes since v1.8.0:

- Deliver a final unterminated line when a LineOutputHandler run ends (matt-edmondson)

## v1.8.0 (minor)

Changes since v1.7.0:

- Advance the line scanner without changing a for loop's counter in its body (Claude)
- Reuse one StringBuilder across the large-output test's attempts (Claude)
- Read each output stream to end of stream, not just until exit (Claude)
- Keep a CRLF split across two reads as one line break (Claude)

## v1.7.0 (minor)

Changes since v1.6.0:

- Fold the Windows note into one remarks element (Claude)
- Report the Windows read without shell expansion (Claude)
- Report the Windows read through delayed expansion (Claude)
- Let a caller close a command's standard input (Claude)
- Bound the output pump by the cancellation token [patch] (Claude)

## v1.6.3 (patch)

Changes since v1.6.2:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.6.2 (patch)

Changes since v1.6.1:

- Bound the output pump by the cancellation token [patch] (Claude)

## v1.6.1 (patch)

Changes since v1.6.0:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.6.0 (minor)

Changes since v1.5.0:

- Make the byte-emitting test harness work on Windows and self-diagnose (Claude)
- Honour OutputHandler.Encoding regardless of a byte order mark (Claude)
- Gate Dependabot auto-merge on CI actually being green (Claude)
- ci: adopt the consolidated .NET workflow [patch] (Claude)
- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)
- docs: refresh README, CLAUDE.md, DESCRIPTION and TAGS for the 1.5.0 API (matt-edmondson)

## v1.5.26 (patch)

Changes since v1.5.25:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.5.25 (patch)

Changes since v1.5.24:

- Bump the ktsu group with 11 updates (dependabot[bot])
- Bump Polyfill from 11.3.0 to 11.4.0 (dependabot[bot])

## v1.5.24 (patch)

Changes since v1.5.23:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.5.23 (patch)

Changes since v1.5.22:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.5.22 (patch)

Changes since v1.5.21:

- Bump the ktsu group with 2 updates (dependabot[bot])
- Bump MSTest.Sdk from 4.4.0 to 4.4.1 (dependabot[bot])
- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.5.21 (patch)

Changes since v1.5.20:

- Gate Dependabot auto-merge on CI actually being green (Claude)

## v1.5.20 (patch)

Changes since v1.5.19:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.19 (patch)

Changes since v1.5.18:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.5.18 (patch)

Changes since v1.5.17:

- ci: adopt the consolidated .NET workflow [patch] (Claude)

## v1.5.17 (patch)

Changes since v1.5.16:

- Bump Polyfill from 11.2.0 to 11.3.0 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.16 (patch)

Changes since v1.5.15:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.15 (patch)

Changes since v1.5.14:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.14 (patch)

Changes since v1.5.13:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.13 (patch)

Changes since v1.5.12:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.12 (patch)

Changes since v1.5.11:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.11 (patch)

Changes since v1.5.10:

- Bump MSTest.Sdk from 4.3.3 to 4.4.0 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.10 (patch)

Changes since v1.5.9:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.9 (patch)

No significant changes detected since v1.5.8.

## v1.5.8 (patch)

Changes since v1.5.7:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.7 (patch)

Changes since v1.5.6:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.5.6 (patch)

Changes since v1.5.5:

- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)

## v1.5.5 (patch)

Changes since v1.5.4:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.5.4 (patch)

No significant changes detected since v1.5.3.

## v1.5.3 (patch)

Changes since v1.5.2:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.5.2 (patch)

Changes since v1.5.1:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.5.1 (patch)

Changes since v1.5.0:

- docs: refresh README, CLAUDE.md, DESCRIPTION and TAGS for the 1.5.0 API (matt-edmondson)

## v1.5.0 (minor)

Changes since v1.4.0:

- [minor] Obsolete the command-string overloads (matt-edmondson)
- [minor] Add environment variables to CommandOptions (matt-edmondson)
- [minor] Add CommandOptions with a working directory for the spawned process (matt-edmondson)
- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- [patch] Throw on cancellation instead of returning a killed process's exit code (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)
- Stop Update SDKs failing when there is nothing to update (matt-edmondson)
- Fix build against ktsu.Sdk 2.27.0 (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync global.json (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- chore: update ktsu.Sdk to 2.21.1 [patch] (matt-edmondson)
- chore: remove unused SourceLink package versions (matt-edmondson)
- chore: remove SourceLink references and fix test attributes (matt-edmondson)

## v1.4.29 (patch)

Changes since v1.4.28:

- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- [patch] Throw on cancellation instead of returning a killed process's exit code (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)

## v1.4.28 (patch)

Changes since v1.4.27:

- Stop Update SDKs failing when there is nothing to update (matt-edmondson)

## v1.4.27 (patch)

Changes since v1.4.26:

- Fix build against ktsu.Sdk 2.27.0 (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync global.json (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.4.26 (patch)

Changes since v1.4.25:

- chore: update ktsu.Sdk to 2.21.1 [patch] (matt-edmondson)

## v1.4.25 (patch)

Changes since v1.4.24:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.4.24 (patch)

Changes since v1.4.23:

- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.4.23 (patch)

Changes since v1.4.22:

- Sync .github\workflows\update-sdks.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dependabot-merge.yml (ktsu[bot])
- Sync .gitattributes (ktsu[bot])

## v1.4.22 (patch)

Changes since v1.4.21:

- Bump MSTest.Sdk from 4.3.2 to 4.3.3 (dependabot[bot])

## v1.4.21 (patch)

Changes since v1.4.20:

- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.4.20 (patch)

Changes since v1.4.19:

- Bump Polyfill from 11.0.0 to 11.0.1 (dependabot[bot])

## v1.4.19 (patch)

Changes since v1.4.18:

- Bump Polyfill from 10.11.2 to 11.0.0 (dependabot[bot])

## v1.4.18 (patch)

Changes since v1.4.17:

- Bump MSTest.Sdk from 4.3.0 to 4.3.2 (dependabot[bot])

## v1.4.17 (patch)

Changes since v1.4.16:

- Bump MSTest.Sdk from 4.2.3 to 4.3.0 (dependabot[bot])

## v1.4.16 (patch)

Changes since v1.4.15:

- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.4.15 (patch)

Changes since v1.4.14:

- Bump Polyfill from 10.11.1 to 10.11.2 (dependabot[bot])

## v1.4.14 (patch)

Changes since v1.4.13:

- Bump Polyfill from 10.11.0 to 10.11.1 (dependabot[bot])
- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.4.13 (patch)

Changes since v1.4.12:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.4.12 (patch)

Changes since v1.4.11:

- chore: remove unused SourceLink package versions (matt-edmondson)
- chore: remove SourceLink references and fix test attributes (matt-edmondson)

## v1.4.11 (patch)

Changes since v1.4.10:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\dependabot.yml (ktsu[bot])
- Sync icon.png (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.4.10 (patch)

Changes since v1.4.9:

- Bump Polyfill from 10.10.0 to 10.11.0 (dependabot[bot])

## v1.4.9 (patch)

Changes since v1.4.8:

- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.4.8 (patch)

Changes since v1.4.7:

- Bump Polyfill from 10.8.1 to 10.10.0 (dependabot[bot])
- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.4.7 (patch)

Changes since v1.4.6:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.4.6 (patch)

Changes since v1.4.5:

- Sync .github\workflows\update-sdks.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\dependabot.yml (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.4.5 (patch)

Changes since v1.4.4:

- Bump Polyfill from 10.8.0 to 10.8.1 (dependabot[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.4.4 (patch)

Changes since v1.4.3:

- Bump Polyfill from 10.7.0 to 10.8.0 (dependabot[bot])

## v1.4.3 (patch)

Changes since v1.4.2:

- Bump Polyfill from 10.6.0 to 10.7.0 (dependabot[bot])

## v1.4.2 (patch)

Changes since v1.4.1:

- Bump Polyfill from 10.5.1 to 10.6.0 (dependabot[bot])

## v1.4.1 (patch)

Changes since v1.4.0:

- Bump MSTest.Sdk from 4.2.2 to 4.2.3 (dependabot[bot])

## v1.4.0 (minor)

Changes since v1.3.0:

- Fix overload ambiguity in tests (Claude)
- Follow-ups for elevation support (Claude)
- Use single return path in ExecuteAsync (Claude)
- Add elevation support to RunCommand (Claude)
- Add TAGS.md with NuGet package tags (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Remove legacy build scripts (matt-edmondson)
- Add CLAUDE.md for project guidance and documentation (matt-edmondson)
- Remove .github\workflows\project.yml (matt-edmondson)
- Migrate to dotnet 10 (matt-edmondson)
- [patch] Force patch (matt-edmondson)
- [patch] Force patch (matt-edmondson)
- Refactor project files and update SDK references. Remove unused package versions from Directory.Packages.props, enhance PSBuild.psm1 for optional NuGet and Ktsu package publishing, and streamline GitHub Actions workflows for better clarity and functionality. Add CompatibilitySuppressions.xml for compatibility diagnostics. (matt-edmondson)
- Update package versions in Directory.Packages.props, enhance PSBuild.psm1 for coverage and release processes, and adjust .runsettings for output directory. Clean up whitespace in multiple files. (matt-edmondson)
- Update .editorconfig settings, enhance RunCommand functionality to return exit codes, and add SonarLint configuration (matt-edmondson)
- Add project configuration files and update SDK references (matt-edmondson)
- Remove Directory.Build.props, Directory.Build.targets, and several PowerShell scripts for metadata and version management. Add copyright headers to several source files in the RunCommand namespace. (matt-edmondson)
- Update DESCRIPTION.md to clarify shell command execution support and change project SDK references to ktsu.Sdk.Lib and ktsu.Sdk.Test version 1.8.0. (matt-edmondson)

## v1.3.6-pre.5 (prerelease)

Changes since v1.3.6-pre.4:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.3.6-pre.4 (prerelease)

Changes since v1.3.6-pre.3:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.3.6-pre.3 (prerelease)

Changes since v1.3.6-pre.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.3.6-pre.2 (prerelease)

Changes since v1.3.6-pre.1:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.3.6-pre.1 (prerelease)

Changes since v1.3.5:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.3.5 (patch)

Changes since v1.3.4:

- Add CLAUDE.md for project guidance and documentation (matt-edmondson)

## v1.3.4 (patch)

Changes since v1.3.3:

- Remove .github\workflows\project.yml (matt-edmondson)

## v1.3.4-pre.1 (prerelease)

Changes since v1.3.3:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .gitignore (ktsu[bot])

## v1.3.3 (patch)

Changes since v1.3.2:

- Migrate to dotnet 10 (matt-edmondson)

## v1.3.3-pre.4 (prerelease)

Changes since v1.3.3-pre.3:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.3.3-pre.3 (prerelease)

Changes since v1.3.3-pre.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.3.3-pre.2 (prerelease)

Changes since v1.3.3-pre.1:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.3.3-pre.1 (prerelease)

Changes since v1.3.2:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.3.2 (patch)

Changes since v1.3.1:

- [patch] Force patch (matt-edmondson)
- [patch] Force patch (matt-edmondson)
- Refactor project files and update SDK references. Remove unused package versions from Directory.Packages.props, enhance PSBuild.psm1 for optional NuGet and Ktsu package publishing, and streamline GitHub Actions workflows for better clarity and functionality. Add CompatibilitySuppressions.xml for compatibility diagnostics. (matt-edmondson)
- Update package versions in Directory.Packages.props, enhance PSBuild.psm1 for coverage and release processes, and adjust .runsettings for output directory. Clean up whitespace in multiple files. (matt-edmondson)

## v1.3.2-pre.1 (prerelease)

Changes since v1.3.1:

- Refactor project files and update SDK references. Remove unused package versions from Directory.Packages.props, enhance PSBuild.psm1 for optional NuGet and Ktsu package publishing, and streamline GitHub Actions workflows for better clarity and functionality. Add CompatibilitySuppressions.xml for compatibility diagnostics. (matt-edmondson)
- Update package versions in Directory.Packages.props, enhance PSBuild.psm1 for coverage and release processes, and adjust .runsettings for output directory. Clean up whitespace in multiple files. (matt-edmondson)

## v1.3.1 (patch)

Changes since v1.3.0:

- Update .editorconfig settings, enhance RunCommand functionality to return exit codes, and add SonarLint configuration (matt-edmondson)
- Add project configuration files and update SDK references (matt-edmondson)
- Remove Directory.Build.props, Directory.Build.targets, and several PowerShell scripts for metadata and version management. Add copyright headers to several source files in the RunCommand namespace. (matt-edmondson)
- Update DESCRIPTION.md to clarify shell command execution support and change project SDK references to ktsu.Sdk.Lib and ktsu.Sdk.Test version 1.8.0. (matt-edmondson)

## v1.3.1-pre.2 (prerelease)

Changes since v1.3.1-pre.1:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.3.1-pre.1 (prerelease)

Changes since v1.3.0:

- Sync .editorconfig (ktsu[bot])

## v1.3.0 (minor)

Changes since v1.2.0:

- Add LICENSE template (matt-edmondson)

## v1.2.0 (minor)

Changes since v1.1.0:

- [minor] Improve Git tag retrieval in changelog and version scripts (matt-edmondson)
- Enhance RunCommand library with output handling features (matt-edmondson)

## v1.1.0 (major)

- Initial commit (matt-edmondson)

