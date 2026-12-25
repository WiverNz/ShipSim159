# Volgoneft 1577 | Technical reference and trials

Revised 2026-12-25. Engineering and gameplay estimates only. No maritime training validation.
The existing catalogue key is `volgoneft-1577`. The [runtime specification](../Data/Vessels/Volgoneft1577.json)
uses SI units and local x starboard, y up, z forward. Origin is midship at loaded waterline.
The serial Soviet 1577 with open screws is the baseline throughout. No particular vessel's refit is reproduced.

[Blender and test files](../../../Art/Source/Volgoneft1577/) · [Side view](../../../Art/Source/Volgoneft1577/Previews/volgoneft-1577-3-port.png) · [Bridge view](../../../Art/Source/Volgoneft1577/Previews/volgoneft-1577-8-navigator.png)

## Evidence and variant decisions

H denotes the [original handbook scan, projects 1577 and 550A](https://russrivership.ru/public/files/doc347.pdf).
Page numbers are PDF pages. Pages 1 through 8 were read visually. Page 8 changes to Bulgarian equipment after the ballast ledger.
E denotes the [power plant tables](https://ru.scribd.com/document/513207243/ESEU-2-0), appendices 5 and 6, column 1577.
N denotes [Udachin and Solovyev, Inland navigation, 1990](https://ru.djvu.online/file/hp68q7TG3aIbL), printed pp. 15-19.

| Item | Value | Evidence | Classification and confidence |
|---|---|---|---|
| Overall and design length | 132.6 / 128.6 m | H2, E5 | Documented, high |
| Overall and moulded beam | 16.9 / 16.5 m | H2, E5 | Documented, high |
| Depth and fixed height above load line | 5.5 / 14 m | H2 | Documented, high. Antennas extend higher |
| Bottom and side spaces | 0.8-1.0 / 1.65 m | H3, [Murashov section, p. 8](https://www.afvgavt.ru/images/dokumenty/metod/26.02.02/lab/Murashov%203-4k.%20Korpusa%20morskih%20sudov.pdf#page=8) | Documented, high. 6.6 m each side of the centre bulkhead |
| Cargo frame pitch, bulkheads | 0.66 m, frames 34, 61, 97, 133, 169 | H1, H3 | Documented, high |
| Block, midship, waterplane coefficients | 0.845, 0.998, 0.902 at T=3.5 m | H2 | Documented, high. Offsets approximate these |
| Light with crew | 1,502 t, F/A 0.06/1.82 m | H2, H7 | Documented, high |
| Ballast | 4,402 t, F/A 1.99/2.98 m | H2, H8 | Documented, high |
| Loaded | 6,513 t, F/A 3.54/3.62 m | H2, H7 | Documented, high |
| Nominal payload and trial cargo | 4,800 / 4,875 t | E5 and H2, H7 | Documented, high. Trial uses kerosene case |
| Available deadweight | 5,011 t | H7 difference 6513 minus 1502 | Derived, high. Includes stores |
| Main machinery | 2 x 8NVD48A, 736 kW at 375 rpm each, reversible, air start | H3, E6 | Documented, high. 1:1 direct drive selected for this configuration |
| Engine torque | 18.74 kNm each | Power / angular speed | Derived, high. Shaft efficiency 0.98 estimated |
| Screws | 2 x 1.55 m, pitch 1.47 m, 4 blades, area ratio 0.72 | H3 | Documented, high. Excludes early 1.70 m ducted screws |
| Balanced hanging rudders | 2, area entry 6.8 m² | H6 | Documented count, high. Per-blade interpretation medium-low |
| Bow unit | 70 kW, 0.70 m, 0.9 tf or 8.826 kN | H7 | Documented and converted, high. Reversible |
| Main tanks | 1-2 x 560, 3-8 x 760 m³ | H3 | Documented, high |
| Side tanks | 9-10 x 278, 11-12 x 163 m³ | H3 | Documented, high. All twelve sum to 6,562 m³ |
| Ballast | Double bottom 1330, wings 1314, fore 200, aft 70 m³ | H5, H8 | Documented, high. H5 separate 880 m³ side entry approximates the 882 m³ side cargo volume, excluded as additional ballast space |
| Pumps | Cargo 2 x 450 m³/h, 125 kW each. Strip 78 m³/h, 32 kW. Ballast 250 m³/h, 32 kW | H5-6 | Documented, high. Electric ballast option selected |
| Main fuel tank and reserve | 88 m³, 77 t | H4, H7 | Documented, high. Effective full density 875 kg/m³ derived |
| Generator sets | 3 x 100 kW, emergency 50 kW | H3-4 | Documented, high. No early 88 kW sets |
| Hall anchors and chain | Bow 2 x 2000 kg, 46 mm x 250 m each. Stern 1000 kg, 34 mm x 200 m | H7 | Documented, high. Excludes early 3100 kg bows |
| Instruments | Radar, compass, echo sounder, log | H7 | Documented presence, high. Shared simulator instruments |
| Service speed | 20 km/h loaded in calm deep water | H2, E5 | Documented, high |

The [fleet list](https://fleetphoto.ru/projects/1775/) and [ship records](https://www.korabel.ru/fleet/view/9353.html)
include later engine variants. The [alternative particulars](https://www.korabel.ru/fleet/info/9353.html)
previously used for 6477 t, 3.515 m and 16.8 m are superseded. The [structural survey](https://www.rus-shipping.ru/ru/stats/?id=202)
covers several generations. H3 and the section drawing take precedence over a 1580 mm side spacing.
H11 and H17 identify Volgoneft-204 as a 1577 and show its blue bow, white accommodation and orange boats.
Only appearance was taken from the photograph. H1 governs layout.

## Reconstruction and physics assumptions

* [Offsets](../../../Art/Source/Volgoneft1577/offsets.py) interpolate manually estimated station breadths.
  H1 shows an arrangement, with no complete table of offsets. Stem and stern centreline termination,
  shaft axes (±4, 1.15 above keel, z -58 m), stock z -61 m, tunnel z +56 m, and eye
  (-0.5, 10.73, -50.6 m) are estimates. H6 lists a singular rudder followed by quantity and area,
  like the individual engine ratings. A 2.45 m span and 2.78 m chord fit the stern envelope.
  13.6 m² totals about 2.95% of Lpp T. The scan does not explicitly identify total versus individual area.
* H1 frame 34 is near z +52 m. Successive midpoints at 43.1, 22.6, -1.16 and -24.92 m
  follow the 27/36/36/36 frame intervals. Port and starboard centres are symmetric.
  Side tank splits at ±17 m, pump room envelope, grouping into four bottom and four wing cells,
  free surface lengths and box inertia dimensions are low-confidence estimates. Capacity is the
  published volume, independent of the equivalent inertia box. Cargo density 750 kg/m³ is an estimate.
  H7 stores are 77 t fuel plus 59 t other supplies. H8 uses 77 + 79 t plus 1330 + 1314 + 100 t ballast.
  The ship is light with no consumable reserve. Bunker fuel before commanding propulsion in this preset.
* Fresh water 1000 kg/m³. Mass is the light hull plus actual compartment masses.
  Each slack tank contributes density times length times breadth cubed divided by 12 to the
  destabilising small-angle roll moment per g and radian. Vertical liquid centroid rises with fill.
  Diagonal inertia uses filled cuboids and parallel axes. No transient sloshing, contamination,
  longitudinal liquid motion, or pipe network simulation. Equivalent wing and cargo boxes can overlap.
* The shared [MMG formulation](https://link.springer.com/article/10.1007/s00773-014-0293-y),
  [MSS](https://github.com/cybergalactic/MSS) Clarke estimates and [Fossen background](https://github.com/cybergalactic/FossenHandbook)
  guide the planar calculation. The article abstract was accessible, full Springer text was unavailable.
  Soding surge and Clarke lateral estimates use L=128.6, B=16.5, T=3.58 m.
  Nonlinear KVLCC2 priors were scaled by fullness 0.845/0.81 as a first cross-flow area proxy.
  This scaling, gyration radii 5.9/32.15/32.15 m, wind areas 150/560 m², bank factors, damping
  and all other JSON fields marked estimated have low confidence. No captive 1577 test derivatives were located.
  Relative air and water velocities, bank flow areas, depth, squat and shaft-specific rudder wash
  use existing models. Restoring forces use section strips. Estimated wind waves are one 42 m gravity wave
  with amplitude up to 0.14 m at 16 m/s, independent of the rendered wake.
* Shaft inertia 2800 kg m², 15 s governor ramp, 25% reversal threshold, 8 s restart delay,
  50% brake torque, 225 g/kWh fuel and 5 s tunnel ramp are estimates. Fuel updates in 1 kg increments.
  Air start represents braking and restart delay without receiver pressure. The 0.567 tunnel merit factor
  converts actuator disc ideal thrust to the H7 bollard value. Calibrated KT polynomials use coefficients
  (0.465, -0.25, -0.12) ahead and (0.375, -0.122, -0.07) astern. KQ ahead (0.056, -0.022, -0.012),
  governor band 0.002 and rudder gain 1.15 are also calibration choices. The remaining KQ, resistance,
  wake, stall and post-stall values are estimated. No measured four-quadrant map is claimed.
* Ten line leads and holding factors are estimated. Chain mass, stiffness and breaking load scale
  with diameter squared from the shared equipment baseline. H7 supports 12 and 6 m/min heave rates.
  The shared diesel, air, blade, chain, line and water recordings are illustrative. No six-cylinder
  firing loop is used. Tunnel sound uses the wash loop. The horn is a generated sound effect.

## Hydrostatic checks

The reference tables H2-3 use different masses from the three operating conditions. Their printed
mean drafts of 0.90 and 2.47 m do not exactly average the end marks. Acceptance uses the individual marks.

| Condition | Computed bow / stern m | Signed error m | KG / effective GM m |
|---|---|---|---|
| Light | 0.071 / 1.728 | +0.011 / -0.092 | 3.250 / 20.466 |
| Ballasted | 1.975 / 3.016 | -0.015 / +0.036 | 2.327 / 7.494 |
| Loaded | 3.551 / 3.639 | +0.011 / +0.019 | 3.245 / 4.338 |

Independent upright integration of the offsets at 5 mm vertical resolution, fresh water.
Each pair below gives **handbook / model**. KG is the handbook input to the geometric GM calculation.

| Mass t | t/cm | KB m | LCB m | Transverse BM m | KG m | GM m |
|---|---|---|---|---|---|---|
| 1420 | 17.3 / 17.46 | 0.42 / 0.418 | 3.00 / 2.29 | 23.90 / 24.43 | 3.25 | 21.70 / 21.60 |
| 3332 | 18.2 / 18.13 | 0.98 / 0.965 | 2.34 / 2.19 | 11.25 / 10.99 | 2.10 | 9.91 / 9.86 |
| 6300 | 19.1 / 19.48 | 1.80 / 1.785 | 1.46 / 1.67 | 6.20 / 6.38 | 3.25 | 4.14 / 4.92 |

H2 lists LCG -12.72, -4.03 and +0.54 m in ascending mass order. The lightship uses -12.72 m as
a proxy. The other operating centres come from compartment moments. H3 transverse GM does not
always equal KB + BM - KG. At 6300 t that difference alone is 0.61 m. Free-surface treatment and
the incomplete lines plan limit comparisons. Do not equate static draft agreement with validated stability.

## Manoeuvring results

[Recorded data](../../../Art/Source/Volgoneft1577/Trials.csv) · [Plots](../../../Art/Source/Volgoneft1577/Trials.svg)

Unity 6000.6.0f1, `VolgoneftTrials.Run`, 40 ms steps, fixed loaded mass, straight deep-water
runs without wind or current unless stated. Samples every 5 s plus first zero-speed crossing.
The initial calibration yielded 17.801 km/h and 266.20 s stopping time. The following are the
recalibrated results on the same targets, not independent validation.

| Test | Target | Computed | Error | Engineering tolerance |
|---|---:|---:|---:|---:|
| Full ahead, 1200 s | 20 km/h | 20.016 km/h at 374.37 rpm | +0.08% | 5% |
| Crash stop from 20.4 km/h | 660 m | 629.26 m | -4.66% | 15% |
| Crash stop time | 222 s | 234.88 s | +5.80% | 15% |
| Settled port and starboard circle at 37° | 239.20 m | 239.44 m | +0.10% | 15% |
| Absolute static end errors | 0 m | maximum 0.092 m | 0.092 m | 0.10 m |

N names project 1577 for the stop, time 3.70 minutes. The 375 rpm, 20 km/h, 37° circle row
only identifies the type. The provisional target is 1.86 times design length. The result uses
twice steady ground speed divided by absolute yaw rate after 1200 s in still water, separate from tactical diameter.

At 1200 s passive coast-down from 20 km/h left 3.982 km/h. Port shaft alone gave 14.722 km/h,
opposed shafts turned 159.77°, full astern gave -18.845 km/h, and bow unit alone turned 244.75°.
A 10 m/s transverse wind and 1 m/s current yielded -36.19° heading. At 5 m depth full ahead
gave 15.111 km/h. The 10°/10° zigzag reached -14.11° and +14.06°. These are diagnostic results.

The RiverTrainingScene Play Mode run reached 3.88 m/s through water, 3.95 m under keel,
0.1° heel and 3.3 m minimum orbit clearance. The reach ended before steady speed.
The run did not have a grounding controller. Separate flat-bed tests exercise grounding,
anchor drop and a shore line. LOD0/1/2 measured 81980/31572/12068 triangles. A 60 s single-engine
physics loop took 475 ms on this workstation with 2 kg debited. This excludes rendering and does
not certify GPU performance. No full-route or refit-specific sea-trial validation is implied.

## Verification record, 2026-12-25

Unity 6000.6.0f1 Win64 batch, isolated project copies with the same Assets, Packages,
ProjectSettings and audio provenance files. Full regressions passed 351/351 EditMode and
207/207 PlayMode. After adding the menu and equipment drawer capture test and correcting
button flow, 14/14 focused PlayMode tests and 351/351 EditMode tests passed. The focused
set overlaps the full set. River shakedown and the Gorodets vessel switch, save and
restore smoke check passed. The [menu](../../../Art/Source/Volgoneft1577/Previews/volgoneft-menu.png)
and [HUD-only capture](../../../Art/Source/Volgoneft1577/Previews/volgoneft-controls.png) show the final panel.
Local XML files in Logs/1577 are regressionPlay.xml, latestEdit.xml and tanker.xml.
The physics loop varied from 475 to 542 ms over repeated checks.

The auxiliary switchboard models available power for lights, pumps and bow thrust.
It does not simulate voltage transients, auxiliary fuel, pneumatic pressure or engine-room
procedures. Tank masses persist in voyage saves. Generator selection, deck lights and
active internal transfer routing reset on a fresh spawn. Bridge dial faces are static.
The main cargo pumps also represent shore filling in gameplay. The stripped volume,
manifold positions and ballast subdivisions remain estimates.
