# Volgo-Balt 2-95A/R

The catalogue key is `volgobalt-295ar`. This reconstruction represents the class, with no claim to reproduce the conversion history of a particular hull. Use it for simulation and game development only. No maritime training validation.

## Evidence and baseline

The primary reference is [Sudostroenie 6/2005, table 1, printed p. 10, PDF p. 11](https://www.sstc.spb.ru/upload/iblock/d02/cniits-sudostroenie-2005_6.pdf#page=11). The second vessel column is headed 2-95A/R. Its authors discuss reclassified ships and raised deadweights. The data below apply to this article's load lines. In particular, the 95 kW tunnel thruster in the next column belongs to 05074A.

| Property | Value | Evidence and confidence |
|---|---|---|
| Length overall / between perpendiculars | 113.87 / 110.00 m | Table 1, documented, high |
| Beam overall / moulded | 13.186 / 13.0 m | Table 1, documented, high |
| Depth / highest fixed point above baseline | 5.50 / 13.42 m | Table 1, documented, high. The model approximates fixed heights. Rails, antennae, mastheads and stacks extend above the bare house |
| Lightship | 1,252 t | Table 1, documented, high |
| Sea summer line | 3.85 m, 3,508 t DWT, 4,760 t displacement | Table 1, high. Displacement derived by addition |
| River line | 3.60 m, 3,060 t DWT, 4,312 t displacement | Table 1, high. Displacement derived by addition |
| Holds to underside of covers | 4, total 4,724 m³ | Table 1, documented, high |
| Main engines | Two 6-27.5 A2L diesels, 515 kW each, 1,030 kW total | Table 1 and [Neva Diesel, A/R section](https://neva-diesel.com/teplohody-volgo-balt-zapchasti), high. Total derived |
| Service speed at rated power | 10 kn, 5.14444 m/s | Table 1, high. SI conversion derived |
| Steering | Two fixed-pitch screws in steering nozzles, one centreline rudder, no bow thruster | Table 1, documented, high |
| Additional reference particulars | 2,516 / 1,147 register tons gross / net, 116 / 68 TEU total / in holds, 15 days, 20 crew / 20 places | Table 1, high. Reference only, no container stowage or crew simulation |
| Ballast / fuel | 1,663 / 110 t | [Korabel, project 39818, reserves](https://www.korabel.ru/fleet/info/39818.html), documented, medium. Chain gauge 46 mm is reference only |

[Korabel](https://www.korabel.ru/fleet/info/39818.html) gives 110.52 m calculated length, 4,761 t and 3.86 m. Neva Diesel also lists 3,474 t DWT. Those data do not replace the internally consistent 2005 dimensions. [FleetPhoto](https://fleetphoto.ru/projects/1944/), [Riverships](https://riverships.ru/rossijskie-rechnye-suda-tip-volgo-balt/) and [Morvesti, Komarno series](https://morvesti.ru/themes/1693/68659/) help distinguish the generations. The earlier 791, 2-95 and 2-95A and the 92-096 are separate designs. [AO ECS](https://aoecs.ru/proekty-centra/gruzovye-suda/gruzovye-suda-smesannogo-reka-more-plavaniia/suxogruznyi-teploxod-klassa-m-pr-tipa-volgo-balt-101-proekta-2-95a) and [Rostov port](https://rostovport.ru/clients/tipy-sudov/?print=1) describe relatives. Their ship masses and propulsion ratings are excluded.

## Provisional reconstruction

| System | Implemented value or method | Basis |
|---|---|---|
| Shaft line | 600 rpm engine, reversing reduction gear, 300 rpm rated shaft | [Baltic Lloyd, 2-95, main engines](https://baltiyskiy-lloyd.ru/istoriya-moreplavaniya/torgovyj-flot-sssr/suda-mrf-rsfsr/gruzovoj-teplohod-tipa-volgo-balt-proekt-2-95/) gives 600 rpm and VSR-10B for the base project. Ratio 2:1 estimated, low confidence. Model integrates shaft speed and opposing torque, with 15 s governor ramp and 8 s reversal delay |
| Screws | Four blades each, diameter 1.65 m, geometric pitch 2.013 m | Same article, propulsors section. Family proxy, medium to low. Bilateral stock and shaft drawings are also listed by [Malstrem](https://malstrem.ru/?c=89-volgo-balt-proekt-2-95). Spares do not establish the build configuration |
| Ducts and fins | 1.67 m bore, 1.36 m long, 1.45 m² stabilizer per side | Same article, nozzles. Provisional. Each estimated passive area 3.72 m² includes the projected duct and fin |
| Steering stocks | Shafts at ±2.85 m, 51.5 m aft, 1.12 m above keel. Blade aft 53.45 m, 6.42 m², span 2.35 m | 2-95 rudder area from Baltic Lloyd. Positions and aspect estimated. Linked ±35° at 2.5°/s, jet deflection 0.94 times helm angle, passive slope 1.6, low confidence |
| Clear lengths / beam | 19.3, 19.8, 19.8, 19.5 m / 11.24 m | [ALShipping, 2-95 family, PDF p. 13](https://alshipping.ru/wp-content/uploads/2021/11/allshipping_28102021_v2en.pdf#page=13), provisional. No certified A/R tank plan |
| Clear hatch openings | 19.60 / 19.80 / 19.80 / 19.80 m × 9.50 m | [Korabel, Volgo-Balt 240, cargo hatches](https://www.korabel.ru/fleet/info/2217.html). Ship-specific proxy, medium. The wider 11.24 m dimension describes the compartment below deck |
| Hold volumes | 1,101 / 1,211 / 1,211 / 1,201 m³ | Neva Diesel A/R and ALShipping give 1,100 / 1,210 / 1,210 / 1,200. Proportional scaling by 4,724/4,720 rounded to whole m³. Medium confidence |
| Hold centres | 35.25, 14.95, -5.55, -25.90 m from midship | Estimated from clear lengths and spacing. Paired sliding sequence from Baltic Lloyd, hatch covers. 45 s per traverse estimated |
| Summer payload | 778 / 856 / 856 / 850 t dry cargo, 110 t fuel, 58 t other stores | Statistical stowage allowance 1.42 m³/t in table 1 suggests roughly 3.33 kt. Allocation estimated, total constrained by DWT. River cargo scales to 2,892 t with reserves unchanged |
| Ballast | Eight 100 t double-bottom cells, eight 52 t wing cells, peaks 217 and 230 t | Estimated subdivision of Korabel total. 1,000 kg/m³ tank contents. The effective rectangular cells approximate inertia and slack-water moments. Tank boundaries and peak capacities unverified |
| Loading rates | 2 × 100 m³/h shared ballast, 180 kg/s per open hold, 10 kg/s stores | Baltic Lloyd, ballast pumps, provisional. Dry transfer and replenishment rates estimated for gameplay. Stores are manually adjustable, with no automatic bunker consumption |
| Hydrostatics | 1,025 / 1,000 kg/m³ sea / river. Cb 0.8435, Cwp 0.934, Cm 0.998 | Conventional densities assumed. Block coefficient from displacement. Reconstructed offsets in [offsets.py](../../../Art/Source/VolgoBalt295AR/offsets.py) integrate to 4,644.72 and 4,311.99 m³. Longitudinal and vertical centres, inertias, damping and stability estimated |
| Artwork | Dark hull, oxide-red covers, white stern house, forward derrick | [Baltic Lloyd photographs of 195 and 240](https://baltiyskiy-lloyd.ru/istoriya-moreplavaniya/torgovyj-flot-sssr/suda-mrf-rsfsr/gruzovoj-teplohod-tipa-volgo-balt-proekt-2-95/) and ALShipping p. 12. [229](https://fleetphoto.ru/photo/64577/) is indexed with similar colours. Direct image downloads for 229 and [208](https://fleetphoto.ru/photo/391247/) returned error pages. Hidden surfaces and interiors reconstructed |

[Malstrem](https://malstrem.ru/?c=30-grebnoy-vint-dlya-sudna-volgo-balt) and [Akvastor](https://akvastor.ru/sklad_47) associate drawing 1361-898-1-01 with the base 2-95. A [lock gate impact comparison, table 1](https://www.rivtrans.ru/sites/default/files/science/NAUKA_RT_3-62_2013.pdf#page=13) uses a 1.70 m propeller at 360 rpm and a 3,920 t collision case. The paper does not establish an A/R installation matching the 2005 column. Those propeller figures are excluded.

## Dynamics and checks

The [MMG formulation](https://link.springer.com/article/10.1007/s00773-014-0293-y), [MSS](https://github.com/cybergalactic/MSS) and [Fossen Handbook examples](https://github.com/cybergalactic/FossenHandbook) inform the simulator architecture. Clarke linear derivatives and added masses use the 110 m length and sea design draft. Nonlinear hull derivatives start from the existing MMG estimates. The yaw terms nVVR, nVRR and nRRR are provisionally adjusted to -0.125, 0.018 and -0.005. Resistance scale 0.916 matches service speed. Wake and thrust deduction are both estimated at 0.20. The open-water polynomial coefficients in [the vessel data](../Data/Vessels/VolgoBalt295AR.json) represent effective ducted thrust and torque, with separate astern curves. Pitch shapes the blades. No measured four-quadrant map or gearbox curve was found.

The simulator sums each directed shaft thrust, each local cross-flow force and the centre rudder load about midship before solving for CG acceleration. The centre rudder sees hull wake without a direct port or starboard wash term. Local yaw velocity changes each screw’s advance. In Unity the hub depth on each side limits that screw and its passive nozzle force separately. Linked nozzles turn around fixed shaft axes. Existing independent engine orders, engine and water audio, wind, current, shallow water, squat, bank and sectional restoring forces remain in use. The wind-sea response is estimated. Cargo moves its vertical centroid with fill. Free surface applies to liquid ballast only.

| Condition | Displacement t | Bow / stern at perpendiculars m | Mean m | Estimated KG / initial GM m |
|---|---:|---:|---:|---:|
| Light | 1,252 | 0.941 / 1.265 | 1.103 | 4.500 / 6.866 |
| Ballast with stores | 3,083 | 2.200 / 2.987 | 2.593 | 2.849 / 3.575 |
| River | 4,312 | 3.520 / 3.679 | 3.600 | 3.802 / 1.920 |
| Sea | 4,760 | 3.848 / 3.851 | 3.849 | 4.030 / 1.580 |

Only the two loaded mean drafts have reference targets. Bow, stern, KG and GM are simulation outputs. Extremely uneven loads can take the solution outside the estimated table. Monitor the range indication.

[The study of Volgo-Balt 240, tables 1.1 and 1.2](https://www.bibliofond.ru/view.aspx?id=903459) gives a different DWT, 3,180 t, and an ambiguous diameter convention. Comparisons assume one cable equals 185.2 m. Treat these values as provisional, with no guarantee of equivalent loading, depth, time origin or helm rate.

| Manoeuvre | Simulation | Reference | Difference |
|---|---:|---:|---:|
| Loaded speed at 1,200 s | 18.532 km/h | 18.52 km/h | +0.06% |
| Full astern from 10 kn to first zero surge | 279.7 s | 420 s | -33.4% |
| Distance to first zero surge | 645.7 m | 555.6 m | +16.2% |
| Steady diameter at ±30° | 300.2 m | 277.8 m | +8.1% |
| First 360° at 30° | about 385 s | 280 s | +37.5% |

The stop distance, time and time to turn remain unresolved. The 15° steady result is 601.4 m against a provisional 351.9 m (+70.9%). No heading or distance is imposed.

The astern thrust polynomial [0.26, -0.14, -0.06] gives about 53% of the ahead static thrust coefficient. Its initial lower estimate did not overcome the simulated 64.1 kN sand holding force. With unchanged seabed properties the loaded hull now backs clear of the 1:100 test shoal in 93.6 s following a 0.3 m/s approach. The recovery time is a gameplay result. No corresponding full-scale recovery record was available.

Diameter is twice ground speed divided by absolute yaw rate in still water at 1,200 s. It differs from tactical diameter at the first 180°. See [tracks and time series](../../../Art/Source/VolgoBalt295AR/Trials.svg), [CSV](../../../Art/Source/VolgoBalt295AR/Trials.csv) and [build notes](../../../Art/Source/VolgoBalt295AR/README.md).
