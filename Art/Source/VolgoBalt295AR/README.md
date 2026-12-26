# Volgo-Balt 2-95A/R

The editable file is [VolgoBalt295AR.blend](VolgoBalt295AR.blend). It uses metres with +X starboard, +Y forward and Z up from the keel. The Unity model origin is midship on the summer waterline. The importer checks forward, up and starboard landmarks against physical dimensions. Folder [Previews](Previews) contains Cycles renders and in-game views.

See [engineering notes](../../../Assets/ShipSimulator/Documentation/VolgoBalt295AR_Sources.md) for the load lines, project variants, engineering assumptions and trial comparisons. The artwork represents a class reconstruction with approximate fittings and interior. The forecastle derrick is shown stowed. Wheelhouse instruments, anchors, boats and deck winches are fixed scenery. Actual helm, engine and cargo controls live in the HUD.

## Rebuild

Run from the repository root with Python 3 and Blender 5.2. The generator replaces the editable file and export. Preserve manual changes first. Arial Bold from the Windows fonts directory supplies the optional painted Cyrillic name. No font file or third-party photo is bundled.

```powershell
$v = "Art/Source/VolgoBalt295AR"
$b = "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe"
python "$v/offsets.py"
& $b --background --factory-startup --python-exit-code 1 --python "$v/build.py"
& $b --background "$v/VolgoBalt295AR.blend" --python-exit-code 1 --python "$v/review.py"
```

Use **Ship Simulator / Integrate Volgo-Balt 2-95A R Blender Model**. The batch equivalent is `-executeMethod ShipSimulator.Editor.VolgoBaltIntegrator.Run -quit`. This replaces the existing DetailedVisual and configures the renderer materials, camera and light fixtures, collision boxes and component references. The catalogue builder delegates to the same integrator. Preserve the prefab and JSON GUIDs.

The three levels use 75,858 / 23,234 / 20,386 triangles, counting moving meshes in each. Transition screen fractions are 0.43 / 0.13 / 0.002. Objects without LOD suffixes include the two screws, pivoting nozzles, centre blade, covers and cargo surfaces. The bridge interior and close deck detail drop out first. These are triangle counts. GPU frame time has not been measured.

## Trials

Run Unity in batch mode with `-executeMethod ShipSimulator.Editor.VolgoBaltTrials.Run -quit`. It validates the inputs, logs static loading results and writes `Logs/295AR.csv`. The checked-in copy uses LF. To regenerate the SVG run `python Art/Source/VolgoBalt295AR/plot.py Logs/295AR.csv`.

The planar simulator uses a 40 ms step with 5 s samples and a final exact stop step. The headings are unwrapped. Only the late still-water turning rows represent steady diameters. Wind uses 10 m/s transverse wind and 1 m/s lateral current. Shoal uses 5 m depth. The zigzag reverses its helm at ±10 degrees. Split runs the port shaft ahead and starboard astern.

For scene captures run `-executeMethod ShipSimulator.Editor.VesselShakedownCheck.RunVolgoBalt` without `-quit`. The runner enters Play Mode, starts the selected ship from the voyage menu, sails RiverTrainingScene and captures all nine views to `Logs/Shakedown`. The sample is taken during a steered river run, so compare rated speed only with the still-water trial. Run the Unity Test Framework EditMode and PlayMode suites for regression checks.

## Verification on Unity 6000.6.0f1

All 210 PlayMode cases passed after the astern correction. The final visual pass narrowed the hatch openings and refined the wheelhouse. After reimporting that FBX, all 354 EditMode tests, six targeted PlayMode cases and the nine-view river shakedown passed. Results and coverage are in [Verification.json](Verification.json).

| [Menu](Previews/volgobalt-menu.png) | [Loading controls](Previews/volgobalt-controls.png) | [Pilot view](Previews/volgobalt-295ar-8-navigator.png) |
|---|---|---|
| ![Hull](Previews/Shell.png) | ![Steering gear](Previews/Stern.png) | ![Open hatch](Previews/Holds.png) |
| ![Bow](Previews/volgobalt-295ar-5-bow.png) | ![Underway](Previews/volgobalt-295ar-0-chase.png) | ![Wheelhouse](Previews/Wheelhouse.png) |

![Trial plots](Trials.svg)
