# Agent check tools

These scripts are shared by all agents and developers. Run from any checkout; no Codex,
Claude or machine-local notes are required. They do not install permission rules.

## Git line endings

The repository uses LF for text. EditorConfig sets the default on save and
Git normalizes text on staging. To enable the staged-file check in a new
checkout, run `git config --local core.hooksPath .githooks` from the root.
Check for an existing hooks path first. On Unix, ensure the script is executable
with `chmod +x .githooks/pre-commit`. Git for Windows includes Bash and awk.

Run `git hook run pre-commit` to test without committing. The hook checks the
index and leaves partial staging intact. Save flagged files with LF and stage
the intended changes again. For a fully staged file with legacy CRLF in the
index, use `git add --renormalize -- path/to/file`.

Git prints conversion warnings during staging, before the hook runs. Use
`git config --local core.safecrlf false` to allow automatic conversion silently
in this checkout. Use `git config --local --unset core.safecrlf` to restore
the inherited warning policy.

## Unity checks (Windows and WSL)

Requires Windows PowerShell 5.1 or PowerShell on Windows, plus the Unity version in
`ProjectSettings/ProjectVersion.txt`. The default executable is under
`%ProgramFiles%\Unity\Hub\Editor\<version>\Editor\Unity.exe`.
For a nonstandard installation, pass `-UnityEditor 'D:\Unity\<version>\Editor\Unity.exe'`.
The supplied editor must match the project version. Native macOS/Linux launching is not
implemented; use the raw Unity commands in `CLAUDE.md` on those platforms.

From the checkout on Windows:

```powershell
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\Tools\shipsim-check.ps1 -Action Status
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\Tools\shipsim-check.ps1 -Action EditMode
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\Tools\shipsim-check.ps1 -Action FastCrafts -DryRun
```

From WSL, pass the Windows path to the script:

```sh
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File "$(wslpath -w "$PWD/Tools/shipsim-check.ps1")" -Action Status
```

`RemoteSigned` applies only to that PowerShell process; organizational policy still takes
precedence. The launcher refuses another Unity process for this checkout and never stops
processes. `Status` prints process IDs without exposing licensing command-line details.
`DryRun` checks prerequisites and prints arguments without creating output or starting Unity.
Project and output paths containing spaces are supported.

| Action | Operation |
|---|---|
| Status | Inspect Unity processes for this checkout |
| Compile | Headless import and compile |
| EditMode / PlayMode | Test suites with timestamped XML results |
| Shakedown / FastCrafts | Full fleet / Meteor and Luch handling captures |
| BuildCatalogue | Regenerate vessel catalogue assets |
| PhaseOne | Lighting and temporal rendering checks |
| WaterWeather | Fog, rain, bank waves and running lights |
| Wake | Wake runtime capture |
| Buoys | Buoy day/night captures |
| Menu | Start/save/load smoke check |

Logs and test results go to ignored `Logs/` and `TestResults/` directories with timestamped
names. The launcher preserves Unity failure exit codes and rejects missing logs, compiler
errors and missing or unsuccessful test XML. Runtime checks own their pass/fail exit codes;
see `CLAUDE.md` for their PASS markers and screenshot paths. Graphics checks need a working
GPU desktop session. `BuildCatalogue` changes assets; capture checks may replace their own
screenshot folders. Review the resulting Git diff. No automatic timeout or process killing
is performed; inspect a stalled run before deciding to terminate its specific process.

## Test results (Python 3, any OS)

```sh
python3 -I Tools/read-test-results.py
```

Prints one JSON summary per XML file in this checkout's `TestResults/`, skipping symlinks.
Use `python` instead of `python3` where appropriate. Malformed files produce error summaries.
This is a historical report, not a test runner or a pass/fail gate: compare timestamps and
use the Unity launcher's exit status for the current run.

## Personal approvals

The old `.codex/tools/` paths are compatibility wrappers for this workstation's existing
approvals. New users should use `Tools/` directly and configure their own narrowly scoped
permissions. Do not copy workstation paths or allow arbitrary Python/PowerShell commands.
Shared launchers execute project code; review changes to them just like other source code.

## Launcher regression checks

Run `powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File
.\Tools\test-shipsim-tools.ps1`. It uses temporary fixtures and mocked Unity/process APIs,
including a checkout path with spaces. No Unity editor starts. It checks compile/test
success, compiler errors, exit codes, missing outputs and refusal of a busy project.


## Local Windows player and performance capture

`ShipSimulator.Editor.LocalWindowsBuild.Run` builds Windows x64 with the enabled
EditorBuildSettings scenes and the Unity version from ProjectVersion.txt. It checks
BuildReport and writes `build/StandaloneWindows64/ShipSim159.exe` and
`Logs/Part17/build-report.txt`. It is a Development build with frame timing enabled,
without deep profiling or script debugging. No Git/release operation is involved.
`RuntimeShaderBuildAssets` preserves the navigation and transparent rain shaders
that runtime Shader.Find calls would otherwise omit from a player build.

Validate the package with `bash scripts/release-smoke.sh --pkg-dir build/StandaloneWindows64`.
Run the Windows executable normally, without batchmode or nographics. Opt in to the
reproducible benchmark with `--shipsim-profile --profile-output <absolute-folder>`.
`--profile-smoke` runs only the first case with a 2 s warmup and 5 s sample; it is
an instrumentation/startup check, not the full acceptance run.
The full run uses 12 vessel cases (10 s warmup, 30 s samples) and 15 scene/vessel
switches (5 s warmup, 15 s samples). Extra setup lets motion/lines/anchors develop.
It checks pause, volume/mute and save/load, restores audio/vessel preferences, and
quits with a result file and exit status. The full watchdog is 30 minutes.

Summarize completed case pairs with:

```sh
python3 Tools/summarize-player-profile.py Logs/Part17/Player --output /tmp/player-summary.json
```

CPU/GPU timing comes from FrameTimingManager in the actual player; negative values
are unavailable. CSV frame_ms is the unscaled frame interval. ProfilerRecorder
values include script CPU costs, not GPU water cost or audio DSP execution. A
valid recorder can still return unusable zero data, which must be identified in
the report. CPU markers nest (tackle inside ship physics); do not add them together.
The measurement buffer is preallocated; CSV/JSON writes and screenshots occur
after sampling. Scene transition cost is recorded separately from warmed frames.

Use `--profile-case lod-transition --profile-repeat 3` to repeat one case with
identical setup, warmup and sampling, without the complete multi-vessel soak.

## Camera input review

Build the development player with `ShipSimulator.Editor.LocalWindowsBuild.RunCameraReview`
using the pinned Unity editor, then run `Tools/camera-input-probe.ps1` in Windows
PowerShell. It uses its own foreground player window, stops input on focus loss,
and writes a fresh trace under `Logs/Camera/`. Conventional and fractional wheel
and RMB motion events enter through Windows. This is synthetic OS input, not a
physical mouse or trackpad handling assessment. Normal launches of
`build/CameraReview/ShipSim159.exe` run the game interactively. See the
[Part 3 review](../Assets/ShipSimulator/Documentation/UsabilityPart3Review.md).

## Standalone adaptive HUD and window review

Build with `ShipSimulator.Editor.LocalWindowsBuild.RunHudReview` using the pinned Unity
editor. Run `build/HudReview/ShipSim159.exe --hud-window-probe --hud-window-output <folder>`
with a fresh output folder. Without these flags this is an ordinary interactive player.
The opt-in probe starts a passage without saving it, checks every tool tab at several
real window sizes and native borderless fullscreen, invokes the engine command buttons,
and records screenshots and actual sizes. It restores the three display preferences
it temporarily changes, including on failure. Require exit code 0 and `HUD_WINDOW|PASS`.
The monitor may constrain a requested window size; use the actual sizes in `results.txt`.
This is an automated UI/window check, not a manual handling or performance assessment.

### Grounded bow review

See [Usability Part 6](../Assets/ShipSimulator/Documentation/UsabilityPart6Review.md)
for the shared editor/player capture matrix, `BowWaterReviewLauncher.Run`,
`LocalWindowsBuild.RunBowReview` and the opt-in `--shipsim-bow-review` flag.
