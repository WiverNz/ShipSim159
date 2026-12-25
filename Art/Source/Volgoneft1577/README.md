# Volgoneft 1577

[Technical reference, confidence and calibration](../../../Assets/ShipSimulator/Documentation/Volgoneft1577_Sources.md)

![Volgoneft](Previews/Shell.png)

## Rebuild

Run from the repository root with Blender 5.2.2. The checked-in blend is editable.
Regenerating from code replaces manual edits to it. Keep custom versions separately.

1. Optionally render [handbook page 1](https://russrivership.ru/public/files/doc347.pdf#page=1)
   at 790 px width to `Logs/1577/0.png`. The two hidden image empties use this local file
   as a scale overlay, with 606 pixels spanning 132.6 m. The third-party scan is not redistributed.
2. Run `python Art/Source/Volgoneft1577/offsets.py` after changing the offset table.
3. Run `blender --background --factory-startup --python-exit-code 1 --python Art/Source/Volgoneft1577/build.py`.
   Blender uses X starboard, Y bow, Z up, keel at 0. The waterline datum is 3.58 m.
   The script emits the editable source, FBX and finish palette. Only level zero is shown initially.
4. Run `blender --background Art/Source/Volgoneft1577/Volgoneft1577.blend --python Art/Source/Volgoneft1577/review.py`
   for the four dry views and transparent selection portrait.
5. In Unity use **Ship Simulator > Integrate Volgoneft 1577 Blender Model**. The integrator
   updates the existing prefab, replacing its visual child and station group. Keep the existing
   root GUID, data loader, three collision boxes, eight orbit positions and audio profile.
   Catalogue regeneration also delegates to this integrator for the visual.
6. In dedicated Unity batch mode run `ShipSimulator.Editor.VolgoneftTrials.Run` with quit,
   then `python Art/Source/Volgoneft1577/plot.py Logs/1577.csv`. Archive the matching CSV beside
   the plot. Run `ShipSimulator.Editor.VesselShakedownCheck.RunVolgoneft` without quit or nographics
   for the nine on-water views. Use the repository launcher instructions for test modes.

## Review

[Underlying samples](Trials.csv) · [Plots](Trials.svg) · [Propellers](Previews/Stern.png) ·
[Deck](Previews/Manifold.png) · [Wheelhouse](Previews/Wheelhouse.png)

The hull uses estimated waterlines and a visually faired rake. It is a display mesh.
Physics integrates the station table and uses the existing box colliders. The reference
photo informed colours and broad placement. Individual deck fittings, anchor recesses,
paint, internal instruments and sightlines remain approximate. No complete build drawings,
recorded engine curves, material scans or yard measurements were available.
