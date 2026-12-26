# Ship Simulator Operator Guide

## Running the Prototype

Open the project with the Unity version in `ProjectSettings/ProjectVersion.txt`, load
`Assets/ShipSimulator/Scenes/RiverTrainingScene.unity`, and enter Play Mode.
The maritime start menu appears when either training scene starts, including in a
standalone player. Choose **New voyage**, pick a vessel, then River familiarisation or
Gorodets passage; or choose **Continue voyage** to restore the saved passage with the
vessel it was sailed in.

## Choosing HUD panels

The engine telegraph stays at the lower left and the head-up mini-map stays at the
lower right during a voyage, including in a small window. The yellow map marker is
the current vessel position. Neither essential panel is inside a tab or scroll area;
old hidden preferences cannot hide them. All seven telegraph commands, shaft RPM and
engine load remain available. Astern/stop and ahead commands reflow into separate rows.

Open **Settings > HUD panels** from Escape or the settings icon. Engines and Map are
marked **Always visible**. Other rows cycle through **Hidden**, **In tab** and **Pinned**.
Preferences persist between launches and vessel changes. Equipment controls appear only
when the selected vessel implements that equipment.

The bottom icon bar opens helm, deck, camera, weather, navigation and help. Hover or focus
an icon for its caption. Clicking the active icon collapses its optional drawer. Optional
pinned tools share the left drawer above the engine telegraph; scroll to reach additional
tools. M opens/closes the navigation tools without hiding the map. Hiding a tool does not
cancel its active commands. Warnings remain independent of panel choices.

**Panel size** controls the requested panel scale from 75% to 115%, with an 85% default.
**Interface & camera > Interface scale** still controls the overall requested size. The
voyage HUD caps the applied scale in small windows to keep essential controls on screen
and the central view clear. The map is fitted independently; resizing never changes its
navigation data or the vessel marker. **Restore defaults** resets only panel preferences.

## Window size and fullscreen

In the standalone player, open **Settings > Display**. The display button switches between
a resizable window and borderless fullscreen at the current monitor's native resolution.
**Window size** opens explicit choices from 800x600 to 3440x1440; selecting one enters
windowed mode. Requested window size and fullscreen choice are saved across launches.
Oversized window choices are fitted to the monitor's working area with room for borders.
The chosen window size remains available when returning from fullscreen.

Fresh installations start fullscreen. Existing fullscreen preferences are respected;
without a saved window size the window fallback is 1280x720. Explicit Unity command-line
screen arguments override the startup preference for that launch. Display changes are
disabled inside the editor; use the standalone player to check OS window transitions.

## Volgo-Don cargo and ballast

The loading panel above the deck-machinery controls provides **SELECT COMPARTMENT**,
**FILL**, **EMPTY** and **STOP ALL**. It shows compartment tonnes/capacity, total
displacement and estimated mean draft. Stop engine commands and reduce ground
speed below 0.3 m/s to transfer. Cargo also requires **HALF OPEN** hatches with
the mechanism stationary. Ballast and stores do not require open cargo hatches.

The default load reserves 200 t for fuel/stores and carries 4800 t of cargo.
All cargo, ballast and stores share the 5000 t deadweight limit. Unload before
adding ballast to the full ship. Rates are gradual and follow simulation time;
commands pause when conditions prevent transfer and resume when conditions allow.
Use **STOP ALL** to cancel them. Save/load preserves individual quantities and
commands; older saves use the default inventory. Tank groups and rates are
estimates, not an operational loading booklet. See
`Art/Source/VolgoDon507B/PART7_REVIEW.md` for limits and test conditions.

Open holds show the cargo actually carried in each hold as a heap of nominal bulk
cargo (an estimated 1.6 t/m3 sand/gravel class, not a documented cargo); an empty
hold shows its dry floor. The river surface no longer shows inside the hull.

## Volgo-Don deck machinery

The DECK MACHINERY panel shows the hatch target, the current phase and the time left.
Hatches run at real-time rates derived from the archive hydraulics and winches: about
6 minutes from closed to half open (outer covers lifted, inner covers rolled under them,
outer covers lowered onto the stack) and about 6 more to move a stack over the other hold.
Simulation speed shortens the wait; pause stops it. A new command reverses an operation
from wherever it is; switching holds always passes through the half-open stack. Cargo
transfer needs the hatches stationary at HALF OPEN.

Anchors and mooring lines have their own panel, below.

## Volgo-Don anchors and mooring lines

The ANCHORS & MOORING panel, available through Deck or independently pinned, lists each anchor with its state and
chain out, the selected mooring station, and every line made fast with its state and its load as a
percentage of the line's breaking load. Keys (also under F1):

| Key | Button | Action |
|---|---|---|
| G | ANCHOR | Select port, starboard or stern anchor |
| B | LET GO | Stowed: let go; the chain runs out freely until the anchor is on the bottom, then the brake is set. On the bottom: veer (pay out on the brake at 0.5 m/s) |
| Y | HOLD | Set the brake (stops veering or heaving) |
| U | HEAVE | Heave in at 10 m/min (bow) or 18 m/min (stern); slows above the windlass's nominal pull and stalls at its overload pull |
| O | STATION | Select a ship mooring station: bow head, bow breast, forward spring, aft spring, stern, starboard (S) or port (P) |
| P | BOLLARD | Select a shore bollard, nearest to the station first |
| I | PASS LINE | Pass a line from the station to the bollard: within 35 m, with less than 0.5 m/s way on |
| , | HAUL | Haul the line in at the winch rate, up to the winch's stall pull |
| / | HOLD | Hold the line at its length |
| . | SLACK | Pay the line out at 0.5 m/s |
| F | CAST OFF | Let the line go |

Anchor states: STOWED, LETTING GO, HANGING, NO BOTTOM DATA (no depth there: the anchor is not
landed on an invented bottom), ON BOTTOM, SLACK (on the bottom, chain carrying next to nothing),
SETTING (dragging over the first metres while it digs in), HOLDING, DRAGGING, VEERING, HEAVING,
HEAVING, AWEIGH, WINDLASS STALLED and CHAIN PARTED. Line states: SLACK, TAUT, OVERLOADED (above half
the breaking load) and PARTED, announced with a notice in the panel.

Practice: let go, let her drift back, then veer to three to five times the depth before relying on
the anchor; slow astern helps it set. Chain only to the bottom lifts the shank and drags. A 1750 kg
anchor holds about 45 kN in sand in this model, so engines or a strong beam wind will drag it.
Heaving brings the ship up to the anchor, or the anchor home if the ship is heavier to move, then
breaks it out. Mooring: stop alongside, pass lines to the nearest bollards, haul them taut, then
hold. Hauling cannot exceed the winch pull, but the ship's own momentum can part a short line.

Demonstration: in the Gorodets passage there is a 150 m demonstration quay on the starboard bank
just ahead of the start, bollards B1 to B7, with a dredged pocket alongside. It is an estimated
practice berth, not a surveyed Gorodets structure, and it lies outside the buoyed channel, so the
mission reports OUTSIDE FAIRWAY there. The straight above it is a good place to practise anchoring.

Saves keep each anchor's state, position on the bottom, chain out and current command, and every
line's bollards, length and command. A line to a bollard that is not in the loaded scenario is not
restored, and the panel says so. Part 13 saves restore the chain paid out; the anchors settle on
the bottom below the hawse. Holding, rope and soil values are estimates for a prototype, not a
mooring safety calculation; see `Art/Source/VolgoDon507B/PART14_REVIEW.md`.

## Vessel sound

Every vessel plays the same shared sound library through its own profile, and only for equipment it
has and facts its data establishes. Everything you hear follows what the simulation computes, never
a lever position on its own.

All five vessels: their diesels (generic engine-room and exhaust texture that follows shaft speed
and fuel, not synchronized with their firing), propeller wash with thrust (not on the Luch, whose
real craft has a waterjet), water along the hull with speed through the water, the bow wave and
lapping, and wind relative to the vessel. On foils or a cushion the hull water fades as the hull
leaves the water. The Volgo-Balt, Meteor and Luch have no firing rhythm, no starting air
and no blade beat: their engines' cylinders, gearing and propeller blades are not established in
their data, and sound that pretends to know them would be wrong. They have no hatch, anchor or
mooring sounds because those systems are not modelled for them. Their navigator views have no
wheelhouse muffling: their models have no wheelhouse interior.

The 507B, in addition:

- Each main engine separately: the firing rhythm of a six-cylinder four-stroke engine at that
  engine's rpm (direct drive: rpm / 20 firings per second), louder with the fuel
  the governor delivers. Moving a telegraph changes the sound only as the shaft speeds up or slows
  down. Reversing cuts the fuel (the firing stops), starting air hisses while it brakes the shaft,
  and a blast of starting air marks the restart in the new direction. There is no separate engine
  start or stop sound: the model has no such operation.
- Propellers: the blade-passing beat at four times the shaft rate, heard near the stern.
- Hatches: the hydraulic pump while covers are jacked up or lowered, the cover winches and rolling
  wheels while they slide or traverse, start and stop sounds, a clunk when the direction changes
  and a heavy seat at the end positions.
- Anchors: the chain running out when let go, veered or rendering on the brake; the windlass motor
  and links clanking over the gypsy while heaving, at the chain's speed; the brake being released
  and set; the anchor seating in its pocket; the windlass stopping when it stalls.
- Mooring lines: the winch while hauling or slackening, creaking that grows with the load and how
  fast it changes, and a snap when a line or a chain parts.

From the NAVIGATOR view the outside is muffled (an estimated wheelhouse filter, not a model of the
real superstructure); every other view hears the ship from outside.

None of these are recordings of any catalogue vessel or its engines. They are licensed recordings of
comparable equipment and some original synthesis; see `Art/Source/Audio/AUDIO_SOURCES.md`.

## Aground

The HUD shows the bottom's holding force in kN next to the grounding warning.
Full astern works the ship off only while that force stays below the effective
astern push, about 106 kN for the loaded 507B: a drift or very slow touch on a
gentle sand bank. A firmer entry holds her; reduce draft (discharge or deballast
the end that is aground), wait for different water levels, or treat it as needing
assistance. Split engines and nozzles do not add grip, but on a long flat-bottom
contact they will not free her on their own. Soil and friction values are estimates;
see `Art/Source/VolgoDon507B/PART12_REVIEW.md`.

## Vessels

| Vessel | Length | Deadweight | Engines | Handling notes |
|---|---:|---:|---|---|
| Volgo-Don 507B | 138.3 m | 5000 t | 2 x 662 kW, bow thruster | Longest and heaviest; the bow thruster helps at low speed |
| Volgo-Balt 2-95A/R | 113.9 m | 3508 / 3060 t | 2 x 515 kW | Sea 3.85 m, river 3.60 m. The helm turns both nozzles and the centre rudder together |
| Volgoneft 1577 | 132.6 m | 5011 t | 2 x 736 kW | Serial open screws, 70 kW bow thruster, 4800 t nominal cargo, 4875 t trial load |
| Meteor 342U | 34.6 m | 114 passengers | 2 x 736 kW | Hydrofoil: rises onto its foils above about 30 km/h and runs at 65 km/h; steer early, it covers ground three times faster than a cargo ship |
| Luch 14352 | 23.7 m | 57 passengers | 1 x 382 kW | Air cushion between two skegs: lifts partly out of the water above about 11 km/h, draft drops from 0.66 m to 0.45 m, service speed 40 km/h |

The two fast craft behave differently from the cargo ships. Below takeoff speed they push their
hulls through the water and feel sluggish; through the takeoff range drag peaks, then falls away as
the foils or the cushion take the weight. Once supported they draw much less water, so shoals that
stop a cargo ship can be crossed, and they answer the helm quickly.

The ships share the main controls. Volgo-Balt and Volgoneft provide interior navigator views.
Use the HUD for instrumentation. The physical dials in these two cabins are static. This eye follows the hull without positional lag. Luch has one engine: either
Q/Z or E/X operates the same telegraph. The speed readout shows the nominal foil/cushion transition,
and draft/under-keel clearance follows the physical hull and appendages. Radar prediction shortens
its horizon at high speed to keep the straight-ahead path within 300 m.
Particulars are published values; manoeuvring coefficients and generated models are estimates.

### Volgo-Balt cargo operations

Use the loading drawer. Stop both engines and bring the ship below 0.25 m/s. Select **SEA**
for 4,760 t in seawater or **RIVER** for 4,312 t in fresh water. **LIGHT** and **BALLAST**
use sea density. Presets replace the current load, shut covers and cancel outstanding orders.
The displayed deadweight percentage uses the sea rating for comparison across presets.

**H1** through **H4** toggle the corresponding cover, numbered from the bow. Each pair
(1/2 or 3/4) exposes one hold at a time. Wait for 100% before transferring cargo.
The inner cover moves under its raised neighbour. The pair slides back to expose the outer
hold. Allow 45 s for the first traverse and another 45 s for the second.

Use **SELECT COMPARTMENT** to cycle through holds, double bottom, side tanks, peaks, fuel
and stores. P and S mean port and starboard. **FILL** and **EMPTY** leave orders active,
including while a hatch is moving. **STOP ALL** clears them. Multiple ballast commands
share the 200 m³/h pump rate. Keep loads balanced and monitor draft, trim and heel.
The current load, water choice, cover position, destination and transfer commands travel
with a voyage save. Older saves without a compartment record use the summer load.

## Menu, Settings and Saved Voyages

Press **Escape** underway to pause the vessel, mission timing and simulation audio.
Choose **Resume voyage**, or press Escape again, to continue at the previous simulation
speed. Escape from a settings or confirmation page returns to the main menu first.
Menu buttons support mouse and keyboard navigation with arrow keys and Enter.

**Settings** provides sound, camera orbit sensitivity, graphics quality, VSync
and fullscreen/windowed display. Settings persist between launches. Display mode is
available in standalone players; the editor controls its own Game view.

**Settings > Sound** holds the master volume, separate levels for engines and propellers,
water, wind and deck machinery, and **Mute**, which silences everything but keeps the mix.
A standalone player also falls silent while another window has focus; the editor leaves that
to its own Mute Audio button. Pause stops all simulation sound and resumes it unchanged. At
2x and 4x simulation speed the machinery runs faster and the sound follows its state, but the
pitch is never raised by the speed-up itself. Loading a voyage brings the continuous sounds back
in from the loaded state over a fraction of a second and does not replay events such as an
anchor being let go.

Use **Save voyage** in the pause menu to record one passage. Replacing a save, loading
over an active voyage, starting a new passage and quitting require confirmation.
There is no autosave: save before leaving if you want to keep your progress.

The save restores the scenario, the vessel type, its position and rotation, linear/angular velocity,
commanded and actual engine/rudder state, camera view and orbit, day/night, weather,
simulation speed, water-level/current multipliers, grounding damage, the 507B's hatches,
anchors and mooring lines, and Gorodets mission phase, score and penalty accumulators. Transient visual effects and radar trails restart.

Saves use `voyage.json` in Unity's `Application.persistentDataPath`. On this Windows
machine the default location is `%USERPROFILE%\AppData\LocalLow\DefaultCompany\ShipSim159`.
A successful overwrite retains the previous save as `voyage.json.bak`. Invalid or
unsupported saves are rejected without applying their data. The menu reports read/write
failures; settings are stored separately in Unity PlayerPrefs.

Use `Ship Simulator > Build Prototype` to regenerate the prototype scene and
prefabs. Use `Ship Simulator > Apply Visual Upgrade` after manually changing
the generated environment.

## Vessel Controls

| Input | Action |
|---|---|
| `Escape` | Open pause menu; return from a submenu; resume voyage |
| `W` / `Up Arrow` | Increase both engine telegraphs |
| `S` / `Down Arrow` | Decrease both engine telegraphs |
| `Q` / `Z` | Increase / decrease the port engine telegraph |
| `E` / `X` | Increase / decrease the starboard engine telegraph |
| `Space` | Set both telegraphs to Stop |
| `A` / `Left Arrow` | Command port rudder |
| `D` / `Right Arrow` | Command starboard rudder |
| `C` / `Enter` | Rudder midships |
| `J` / `L` | Bow thruster 50 % step to port / starboard |
| `K` | Bow thruster off |
| `H` | Sound horn |
| `T` | Cycle simulation time through 1x, 2x, and 4x |
| `Shift+T` | Return simulation time to 1x |
| `F2` | Cycle wind force |
| `F3` | Rotate wind direction by 45 degrees |
| `F4` | Cycle rain intensity |
| `F5` | Cycle fog intensity |
| `R` | Reset vessel |

Engine thrust and rudder angle change gradually. The selected command is not
the same as the current physical response.

The two engines and propellers are separate. A split telegraph (one ahead, one
astern) turns the ship slowly on the spot; the rudders work best in the
propeller slipstream, so a short burst ahead with the helm over steers even at
low speed. Ordering astern while the shaft turns ahead cuts fuel, brakes the
shaft and restarts the engine astern after a delay of several seconds, so crash
stops take time and distance. In shallow water the ship is slower, turns wider
and sinks by the bow (squat); near a bank it is pulled toward the bank and its
bow is pushed away. Wind gusts push and heel the ship, more so when it is
lightly loaded.

The bow thruster swings the bow slowly when the ship is stopped or barely
moving, for berthing and for starting a turn in a narrow reach. It loses most
of its effect once the ship is making a few knots, and in lightship condition
its tunnel is out of the water, so it gives nothing. The rudder readout shows
its side and power. All of these follow an estimated model, not trial data.

## Cameras

Use number keys `1` through `8` for Chase, Bridge, Top, Port, Starboard, Bow,
Stern, and Docking views. `V` cycles views. Hold the right mouse button and
move the mouse to orbit; use the wheel to zoom.

## HUD

The top bar shows speed, course, drift, side slip, estimated depth,
under-keel clearance, current direction, cargo load, and each shaft's RPM and
engine load. A split telegraph is shown as separate port (P) and starboard (S)
orders.
Depth changes from normal to warning or critical colors as clearance reduces.

The map displays the scene's fairway, shorelines, actual buoys, obstacle footprints,
vessel heading, track, prediction and current mission goal. Depths remain estimated.
Use Zoom +/- or the wheel over the chart to select a 100-4000 m radius. Expand keeps
the map to the right of the permanent engine controls. Left-drag the expanded chart
to inspect another area; Follow ship returns to the vessel. North up / Heading up
changes orientation; Legend explains colours and the half/full-range rings.
Ship and goal markers outside the chart are clamped to its edge. MIN AHEAD stays ahead
of the vessel when panned. Range, orientation, expanded mode and legend persist;
panned positions do not. Loading/resetting a voyage recentres automatically.
M opens navigation tools without hiding the map. F1 opens the shortcut help.
See [Part 4 verification](UsabilityPart4Review.md).

The time panel provides `1x`, `2x`, and `4x` buttons. Time scaling affects
vessel physics, current response, mission timing, and visual simulation.

The weather panel controls wind direction and force, rain intensity, and fog.
Wind changes the force applied to the vessel and the procedural water surface.
Rain and fog are visual prototype effects and are not validated visibility
conditions. Fog also obscures the water surface and reflections. Rain produces small splashes
and expanding ripples on exposed water. Ship waves flatten and break near natural banks, with
an estimated, weak reflected component.

At night the vessel displays steady underway lights: red to port, green to starboard, two white
mastheads facing forward, and a white stern light. Visibility depends on viewing direction;
turning across a sector boundary is not a flash cycle. Buoy lights have their own flash cycles.
The prototype does not switch to anchor, towing or special-status signal patterns.

Depth, bathymetry, route geometry, RPM, and engine load are prototype
estimates. They must not be treated as validated navigation or training data.

## Landscape and Water Graphics

Both passages have continuous natural banks with meadow and wet-soil detail, varied
trees, bushes and reed clumps. Vegetation uses three levels of detail, with smaller
meshes at longer distances. The river reflects the vessel and banks, with animated
ripples, shoreline depth shading and sun highlights. Day/night and weather controls
continue to affect the scene.

Shorelines have irregular wet-sand margins and submerged shelves. Water reveals the
bed in the shallows, then becomes opaque with depth; reeds form patches across the
waterline. These visual shapes are inspired by Volga riverbank photographs. The
Gorodets collision boundaries and scenario bathymetry remain separate prototype data.

Use `Ship Simulator > Upgrade Water And Landscape` to regenerate these visuals in
both scenes. The normal scene builders also include the upgrade. Generated assets
are shared under `Assets/ShipSimulator/Settings/NaturalLandscape/`; edit the builder
to make lasting changes to placement or plant shapes.

Planar water reflections require an extra scene render. The default reflection is
768 pixels with reduced distant detail. This is procedural scenery, not surveyed
landscape or validated navigation geography.

## Verification

Run EditMode and PlayMode suites from `Window > General > Test Runner`.
Latest verified result (2026-09-12): EditMode `30/30`, PlayMode `8/8`.
The dedicated menu smoke check also passed save/load across both scenarios.
The landscape smoke check passed daylight, rain/fog and night rendering with reflections.

## Volgo-Don deck machinery

The Volgo-Don 507B has a DECK MACHINERY panel above the weather controls. CLOSE
stows its hatch covers; HALF OPEN opens both holds halfway; FORE OPEN and AFT OPEN
fully expose one hold. Transitions lift, slide and stack the covers, including
returning through the half-open arrangement when changing holds. Machinery follows
simulation time, pauses with the voyage and resumes its saved movement after load.

Anchors and mooring lines are described under "Volgo-Don anchors and mooring lines". Propeller
rotation follows actual shaft RPM and nozzle rotation follows actual steering.
Day/night controls continue to operate the ship's five sector navigation lights.

## Volgo-Don contact checks, Part 16

The hull now contacts quays along its corrected bow, stern and sides. Use low
approach speeds; chain/line tension remains active against the quay. A light sand
shoal may allow a gradual astern departure when thrust exceeds bottom holding,
while a heavy grounding may require reduced draft or external assistance. The
sideways recovery check uses a specified external 30 kN pull, not a promise of
sideways self-propulsion. No teleport or automatic release is applied.

Loading restores ground contact from the restored Rigidbody pose. Old saves keep
the existing fallback rules for loading, engines, mechanisms and ground tackle.
The physics and contact values are prototype estimates, not navigation guidance.


## Scalable interface and control groups

Settings > Interface & camera provides interface scale (80-150%), camera rotation
sensitivity and independent zoom sensitivity. Changes apply immediately; Back, Done,
pause-menu resume, focus loss and application exit flush preferences. Restore defaults
on this page resets only these three controls, preserving sound and display choices.
The previous camera-sensitivity preference migrates without losing its value.

The HUD uses labelled icon tabs: Helm, Deck, Camera, Weather, Map, Help and Settings.
Deck is disabled on vessels without loading or deck machinery. Panels scroll vertically
when space is limited. Use the visible scrollbar or mouse wheel; settings also scroll
to keyboard-selected controls. Important engine orders and warnings retain text.
The map and engine controls remain in separate permanent areas at every size.
M opens navigation tools; it never hides the map. F1 toggles Help.

Only left-click activates HUD commands. Wheel and right-button gestures that begin over
UI belong to UI; camera orbit started in the world retains its gesture until release.
Editing sliders blocks vessel keyboard commands. Opening the pause menu, changing
camera view or losing focus releases an orbit cursor. A held button after resume must
be released and pressed again before orbit starts.

Default wheel input changes distance by 20% closer / 25% farther per tick, with
fractional wheel motion retained. Default rotation is 0.06 degrees per pixel.
Rotation and zoom converge smoothly using real time, independent of simulation
speed. The exterior camera follows vessel heading with a stable horizon; navigator
follows the model eye. Numbered presets cut immediately, clearing previous motion.
Old origin-based orbit saves migrate to the new look-pivot coordinates, subject to
current vessel limits. See [the Part 3 review](UsabilityPart3Review.md) for tests
and the remaining physical-device/subjective handling assessment.


## Interface language

Open Settings > Language from the start menu or with Escape during a voyage.
Choose English, Русский, Deutsch or Español. The existing menu and HUD update
without reloading the scene, resetting controls or changing the save. The selection
is retained on the next launch. In Russian the path is Настройки > Язык.
Long menu rows wrap and scroll; language changes preserve open control panels.
See [Localization](Localization.md) for catalogue maintenance and display culture.

## Contact with navigation buoys

Buoys are physical floating marks. A hull strike displaces and tilts them; their
estimated mooring force and water drag restore them towards their stations. They
are not fixed posts. The map and lantern follow the displaced mark. Their state
is included in the normal voyage save; older saves place them at their stations.
Quays and laid-up craft remain solid obstacles. A lightly grounded ship may be
backed away, but deep grounding can still prevent movement. R remains the existing
startup-pose reset, not a validated safe-position recovery action.
See [Part 5 verification and limitations](UsabilityPart5Review.md).

## Volgoneft 1577

Choose River familiarisation or Gorodets. The 40 m zaton limit excludes this tanker.
Use Q/Z for port, E/X for starboard and W/S together. Space stops the engine orders.
J/K/L adjust, centre or reverse the bow unit. Use the existing anchor and mooring controls.
The bridge mesh shows static instrument faces. Use live HUD readouts for both shafts,
rudder angle, heading, speed, depth and radar.

Open the equipment drawer and scroll for loading, machinery and ground tackle.
Use LIGHT, BALLAST or LOADED while stopped for an immediate preset. LIGHT has empty fuel
tanks. Select Fuel and FILL before getting underway. For normal pumping stop both engines
and stay at or below 0.5 m/s. SELECT COMPARTMENT cycles the tanks, including port then
starboard for each numbered pair. FILL and EMPTY set persistent shore transfer orders.
STOP ALL clears orders. Press FROM/TO at the source, select the receiving compartment
and press FROM/TO again for a closed transfer of the same liquid.

PUMPS cycles two cargo pumps, stripping, off and one cargo pump. Ballast uses its own
250 m³/h pump automatically. DG cycles online main generators. EMERG enables the
50 kW backup after the last main set is stopped. Watch available power when using
the thruster and pumps together. DECK toggles work lights. HORN and H play the same 1.2 s signal.
Existing navigation lights follow the time of day. Engine and water layers share the
sound library, with starting air, four-blade wash, chain and line sounds enabled.

The [reference and trials](Volgoneft1577_Sources.md) explain presets and limitations.
