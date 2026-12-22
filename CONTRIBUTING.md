# Contributing to Motif

Use a short-lived branch from main. See [release checks](RELEASING.md) and [sensitive reporting](SECURITY.md). Do not include personal profiles in commits or issue attachments.

Start with one observable behavior. For example, if a dance appears in the library but cannot be added to a set, follow the visibility filter and the emote assignment separately. A visible entry can still have no usable ID.

## Alpha contribution standards

Open a pull request against `main`. Describe the observable change, reproduction steps and recovery plan. For example, a set that loses a music link must still reopen with its movements and timing intact. Use synthetic fixtures and redact screenshots.

| Evidence | Who verifies it |
| --- | --- |
| `test-changes`, `timing` and `relay` pass on the latest revision | GitHub Actions runs the checks. The maintainer verifies the results before merging. |
| Tests exercise the behavior and a failure or boundary case | Author supplies evidence. Maintainer reviews assertions and warnings. |
| Changes affecting saved work preserve existing routines | Author tests a disposable copy, including interrupted writes. Maintainer reviews recovery evidence. |
| Candidate passes the full Windows release check | Maintainer runs it on trusted code before packaging. Contributors without game access should identify unrun checks. |

The release check requires 100% of measured lines and branches for timing, instrumented integration and relay, plus all measured relay functions. Report covered and total counts. Do not narrow the scope or lower thresholds. Live rendering, native behavior and two-client playback need separate evidence. Documentation-only changes need link and accuracy checks.

## Include tests with code changes

Every change to new or existing application code needs an accompanying automated test update. For a refactor, pin down the behavior that must stay the same. For a fix, show the failing case before the change and the passing result after it. For example, when rejecting a broken backup, compare the saved set file before and after the attempted restore.

| Changed component | Where to add or update tests |
| --- | --- |
| Plugin C# including Motif.cs | Integration test cases in Integration/*Tests.cs, their .txt fixtures or harness.txt |
| Shared C# in Core | C# tests in Tests |
| Relay JavaScript | Tests/relay.test.cjs |

A PR changing multiple components needs matching test updates for each. The test-changes job checks filenames. Reviewers verify the assertions actually cover the change. Documentation-only PRs and separate test additions can stand alone. For tooling changes, include a test or reproducible verification with the change.

Run `node --test Tests/test-changes.cjs Tests/repository.cjs` to verify the rule. Use `node .github/test-changes.cjs BASE_SHA HEAD_SHA` with full Git commit IDs to check a local branch. Report the affected test results and branch outcomes. Keep live checks separate from simulated interactions. The Windows integration suite runs on a trusted Windows checkout.

## Set up a working copy

Extract the source into a writable folder. Follow [BUILD.md](BUILD.md) for the Windows, PowerShell 7, Dalamud API 15 and .NET 10 prerequisites. Check the reference paths before compiling. Use Node.js 24 for relay tests. Run each command from the project root in a fresh process.

```powershell
pwsh -NoProfile -File ./build.ps1
pwsh -NoProfile -File ./check.ps1
pwsh -NoProfile -File ./live-test.ps1
```

The smoke harness uses local audio devices. The live suite needs loopback port 17893 free. Keep generated folders outside your changes. The test scripts instrument temporary source by matching literal code. If you rename a hook such as Panel or WritePose, update the corresponding replacement and verify that the test reaches it. Keep Motif.cs in LF format because multiline strings include their source line endings.

## Find the right code

Search for these symbols in Motif.cs. Follow one row from left to right before changing the behavior.

| Task | Starting points | Invariant to check |
| --- | --- | --- |
| Scan a pack | Catalog → Dance → MovementLink | Keep user overrides across rescans and collapse equivalent race variants. |
| Change dance filtering | DanceMatch → EffectiveId → WriteLink | Respect hidden packs. Never guess between ambiguous emotes. |
| Edit a set | LayoutEditor → ApplySet → Routine | Guided and Studio share one draft. Undo must restore the previous arrays. |
| Change timing | Clip → DanceRange → Curve → Retimed | Song offsets, source loop positions and elapsed set time have different origins. |
| Run a cue | StartSet → SequenceTick → JumpSet | A requested emote takes time to appear in the game. Reconstruct state after a seek. |
| Replace an emote | RoutePair → RedirectSession | Record recovery data before a temporary change. Preserve the saved set. |
| Change playback | AudioTick → Score → PlayQueue | Keep blocking work off the audio callback. Check silent sets separately. |
| Share audio | SetFeed → AirRoom → relay/relay.cjs | HTTP reads may split a frame. Preserve legacy frame lengths. |
| Follow a performer | WatchTick → MatchLoop | Release control on target change. Respect external speed edits. |
| Share through LivePose | BridgeTick → PublishLocalPose → EndBridge | Sharing may reach people outside the room. Keep consent explicit and restore on stop. |

## Try a small change

**Add a dance candidate.** Start with a fixture in harness.txt. Test a known matching motion, a similarly named unrelated file and a hidden pack. Check the result with the dance filter on and off. Confirm the same entry in the set picker, then assign an explicit ID, rescan and check that the assignment survives.

**Adjust speed handling.** Use a 12-second loop. At a constant 75% it consumes 16 seconds of set time. A fixed 12-second block advances through only 9 seconds of that loop. Test each timing choice, then seek halfway through a ramp. A ramp needs the accumulated movement over time, so multiplying the current speed by total elapsed time gives the wrong position.

**Extend a live frame.** Document the units and wire offsets on both ends. Negotiate the extension per listener. Exercise a legacy listener and a new listener in the same room. Test a partial read, a late join and an abrupt disconnect. Keep room creation, publishing and listening credentials separate.

## Before submitting

1. Reproduce the issue on a disposable set. Add a failing check where possible, make the change and rerun both suites.
2. For game-facing changes, rehearse first. With a willing tester, verify start, stop, cancellation and restoration in game. Record which checks required a second client.
3. Edit [Motif-Wiki.md](Motif-Wiki.md) and run `pwsh -NoProfile -File ./wiki.ps1`. Open the HTML offline and test navigation, search and printing. Change wiki-template.html for presentation.
4. If adding a required file, update the allowlist in package.ps1. Leave candidate packaging and extracted archive verification to the maintainer following [the release process](RELEASING.md). Include the matching source, AGPL-3.0-only license and applicable notices.
5. Describe the result, exact reproduction steps, version, test coverage and any remaining uncertainty. Remove character names, real addresses, local paths, host keys, room codes and private media from reports and screenshots.

## Standalone timing tests

Use the .NET 10 SDK and NuGet access from the source root. Run **pwsh -NoProfile -File ./unit-tests.ps1**. Find TRX, Cobertura XML and HTML in the new artifacts subdirectory. The test project references only Motif.Timing. The plugin compiles the same Core/Timing.cs directly, so there is no extra plugin DLL to deploy.

Without the SDK, **pwsh -NoProfile -File ./offline-tests.ps1** runs the simple equality cases through Roslyn in memory. This fallback cannot verify discovery, package restore or coverage. Use the SDK for new test shapes.

See [future coverage proposals](Contribution-Standards-DRAFT.md) and [Alpha milestones](Alpha-Milestones.md).

## Synchronization and performance checks

Integration/PerformanceTests.cs exposes named xUnit cases. Integration/Performance.txt provides access to private state in the temporary harness. Only the integration build replaces the clock and native loop access inside MatchLoop. Keep live game services out of these tests. The test clock uses milliseconds and wire rates use thousandths of normal speed. Two observations must come from distinct packets before a correction can be considered.

Run the Windows integration suite from BUILD.md. Inspect the fresh Cobertura file and confirm that only Instrumented.cs and Timing.cs contribute. Do not count a test helper or a mock as production coverage.

### Two-client rehearsal before release

Use demo audio and a consenting viewer. Record the build, settings, expected result and observed result for both clients. Keep private room codes and player names out of reports.

1. Use a private broadcast with dance timing enabled. Start with the separate LivePose sharing path disabled. Follow the performer at 100%, then change to 75%, 185.9% and 100%. Check the viewer sees one speed change per transition and stable playback after a loop.
2. During a slowdown, clear the viewer target and then select a different performer. Following should end. The second performer must remain untouched. Retarget the original performer and explicitly re-enable following.
3. With loop alignment on, briefly interrupt incoming updates. Confirm stale packets never drive a correction. Verify that a fresh, matching emote is required before following resumes. End the room while slowed and check restoration.
4. Repeat with LivePose sharing enabled. Verify only one speed controller is active. If another tool changes the speed, confirm Motif leaves that external value alone.
5. Run a dance-only rehearsal, pause halfway through the first movement, seek into the second and resume. Verify the right cue without a live emote request. In performance mode, cancel during a transition and check Stop, Pause, Free and Rejoin separately. Rejoin must skip a busy dancer.

## Timeline regression checks

Integration/TimelineTests.cs runs the edit contracts defined in Integration/Timeline.txt. The Windows smoke sequence runs TimelinePointer in the same process as the other ImGui checks. It creates a dedicated ImGui context and feeds mouse events to SetTimeline at widths of 560 and 1150 pixels. Input positions use the measured origin and width of the current canvas. Keep these checks serialized with other ImGui work.

The ten-second fixture has a song boundary at five seconds, a 120 BPM grid and an accent at 4.1 seconds. A click at 4.05 seconds should prefer the marker over the equally distant beat. Inserting a 2.5-second movement after the first block should move the second block to 4.5 seconds and leave the last block at seven seconds. One undo should restore the original draft.

Before shipping, verify in XIV with a real library. Test dragging both handles at custom interface scales and holding Shift near a grid line. Check that a valid resize survives reopening a saved set. Check that the visible selection and Trim Song target agree on either side of a track boundary. Test both Guided and Studio. The isolated checks exercise their shared timeline, not the full in-game layouts.

## Audio and library checks

MediaTests.cs creates a disposable folder for each test. Integration/Media.txt generates PCM and floating-point fixtures, checks individual frames and exercises the real importer against temporary catalogs. Wait for tag indexing to finish before disposing of a fixture. LibraryPages runs in the serialized ImGui smoke test. Test recovery with copies only, including a missing file on retry, and check that rejected writes preserve the last good backup.

## Movement Library

Integration/Movement.txt builds temporary Penumbra-style manifests and synthetic emote rows. MovementPages runs inside the serialized ImGui test. MovementTests.cs checks the scanner and editor without installed mods. RefreshChoices must invalidate the performance-name index whenever assignments change. Keep an ambiguous name unresolved even if a later entry repeats one of its IDs.

For a local comparison run the Windows integration suite once, then run the following from the repository root in PowerShell with the .NET 10 SDK. Repeat in fresh processes and compare medians. Do not compare instrumented coverage timings to these results.

    dotnet test Integration/Integration.csproj -c Release --no-build --no-restore --filter FullyQualifiedName~TenThousandEntries
    Get-Content Integration/bin/Release/net10.0/movement-times.txt

The test uses 100 packs of 100 options, 1000 unrelated saved performances and no matching game motions. It stresses the fallback lookup. It measures manifest scanning, library indexing, initial tree construction, cached access and a search separately. It excludes animation decoding, in-game drawing and actual user files. Timing is diagnostic. Entry counts and search results are required checks.

## Scheduling and wizard tests

Run the Windows integration suite first to generate the harness. To repeat just the six behavior tests, run the following from the checkout root.

    dotnet test Integration/Integration.csproj -c Release --no-build --no-restore --filter FullyQualifiedName~ScheduleTests

These tests use temporary catalogs, synthetic audio and a fixed world list. They verify the command text and unavailable-plugin response without issuing travel commands. The full suite also renders calendar boundaries, the booking dialog, Settings and the performance wizard in the shared ImGui smoke test. Verify real world selection and travel separately in game.

## Profile recovery and unload

StartupTests uses a separate temporary Music folder per case. The fixture calls the production profile loader without registering commands or attaching game services. It exercises unreadable assignments, corrupt JSON, conflicting backups, settings bounds and a throwing cancellation callback. A second Dispose must have no effect.

For a manual check in a disposable test profile, verify that /motif opens after reload and one command opens one window. Check that closing and unloading while previewing stops audio and restores any active animation override. Confirm a subsequent reload starts without a duplicate handler. Never damage a real profile for testing.

If assignments.json cannot be read, keep the file and restore a known good copy before reloading. Performance saves and permanent music deletion stay locked for that session. Malformed browser.json can fall back to defaults when an exact backup exists at browser.json.invalid-backup. A conflicting backup or read error makes preferences temporary until repaired. Preserve both files before troubleshooting.

## Active performance recovery

FailureTests plays generated, muted WAV files through Windows audio. It deliberately stops output while playing and paused, verifies a natural song transition, injects an old decoder error, and checks recovery after a missing or locked file. The emote and temporary redirect checks use simulated game state. The shared smoke test uses the loopback relay to exercise listener output loss, explicit rejoin and failure of the broadcast decoder while the local song continues.

For an in-game check, use a disposable set and a consenting listener. Switch off the active output device during a song and again while paused. Confirm a reported early stop retains the last position without triggering the next cue. Restore the device and restart manually. Repeat at a normal song boundary to check uninterrupted playback. Confirm that the listener can rejoin a running room and that live speed overrides and emote replacements are released after an interruption.

## Catalog integrity and upgrade testing

IntegrityTests uses synthetic JSON based on the Dev662, Dev6712 and Dev710 record definitions. The fixtures intentionally omit fields those versions did not write. A rename must keep all other decoded fields and preserve the original file in the backup. A missing song must keep its relative reference and resolve again when the same path returns. Include a representative old-format fixture whenever the persistent schema changes.

Before testing a new build with valued routines, unload Motif and copy the entire configuration folder, including Music, into a separate dated folder. Verify the copy opens in an isolated test profile. Keep it outside the active folder. A rolling .bak contains only the last replaced version.

If a save is blocked, keep the draft open and record unsaved changes before closing. Preserve copies of the main JSON, .bak and .tmp files separately. A temporary file may contain a newer draft or only part of one. Compare candidate copies in a disposable profile, checking movement order, trims, speed keys, markers and bookings. Restore only a verified copy with the original filename while Motif is unloaded. Move any preserved .tmp out of the active folder before retrying a save. Never blindly replace a newer library with a backup.

A stale editor does not merge changes automatically. Reopen the current catalog and reapply the intended edits. Avoid concurrent edits from multiple clients. Recovery does not recreate missing music or mod files.

## Windows experience tests

ExperienceTests runs the production constructor with simulated Dalamud service interfaces. It verifies handler registration and disposal, startup backup creation, and loss of the player. The Studio collection disables parallel execution because the ImGui context is process-wide. Screen tests check rendering, picker results and preservation of editor state. They cannot certify every button or the visual layout in game.

Metadata cases use small generated packets with a .bin suffix to exercise tag parsing independently of native audio decoding. Switch cases count requests and verify that a late, interrupted or rejected transition cannot fire twice.

## Interaction tests

After running the Windows integration suite, repeat this group with the command below.

    dotnet test Integration/Integration.csproj -c Release --no-build --no-restore --filter FullyQualifiedName~InteractionTests

Keep these tests in the serialized Studio collection. They use the ImGui input queue and generated, muted audio. Waveform coordinates use seconds and set coordinates use milliseconds. When checking a trim, compare the timeline and original audio after undo.

The audience test supplies a local placeholder character for rejection paths only. It never calls game slot methods. Keep real game interactions in [the in-game acceptance checklist](Motif-In-Game-Acceptance.md). An offline pass cannot establish that the game rendered an animation or that another client saw it.
