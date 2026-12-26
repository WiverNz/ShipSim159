using Unity.Profiling;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ShipSimulator.Physics
{
    // Drives the vessel Rigidbody from the manoeuvring model. Surge, sway and yaw come from the MMG solve with
    // added mass and are applied as accelerations, so the Rigidbody's single scalar mass does not replace the
    // per-axis added mass. Heave, roll and pitch come from station hydrostatics applied as forces.
    [RequireComponent(typeof(Rigidbody), typeof(VesselDataLoader))]
    public sealed class ShipPhysicsController : MonoBehaviour
    {
        private static readonly ProfilerMarker PerformanceMarker = new ProfilerMarker(ProfilerCategory.Scripts, "ShipSim.Physics");

        private const int BankSamplesPerSide = 8;

        [Header("Environment")]
        [SerializeField] private float waterLevel;
        [SerializeField] private Vector3 ambientCurrentMps = new Vector3(0f, 0f, 0.35f);
        [SerializeField] private Vector3 windVelocityMps;
        [Header("Debug")]
        [SerializeField] private bool drawDebugForces = true;

        private Rigidbody body;
        private VesselData data;
        private VesselParameters parameters;
        private ManoeuvringModel model;
        private HydrostaticsModel hydrostatics;
        private float[] engineCommands = Array.Empty<float>();
        private float[] stationCurrent;
        private float rudderCommand;
        private float bowThrusterCommand;
        private Vector3 startPosition;
        private Quaternion startRotation;
        private readonly HashSet<RiverCurrentZone> activeCurrentZones = new HashSet<RiverCurrentZone>();
        private CurrentFieldProvider currentField;
        private ScenarioBathymetry bathymetry;
        private GroundingController grounding;
        private GroundTackle tackle;
        private Func<Vector3, float> depthProvider;
        private float externalX;
        private float externalY;
        private float externalN;
        private ManoeuvringOutput diagnostics;
        private Vector3 relativeWaterVelocity;
        private float effectiveDraft;
        private float[] shaftImmersion;
        private LoadingState loading;
        public ShipSimulator.Visuals.TankerEquipment Tanker { get; private set; }
        private int fuelIndex = -1;
        private float consumed, transferRemainder;
        private int transferSource = -1, transferTarget = -1;
        public float FuelKg => fuelIndex < 0 ? 0 : loading.massKg[fuelIndex];

        public bool SlidingCovers => loading != null && data.loading.slidingCovers;
        public bool RiverLoadLine => loading != null && loading.river;
        public Vector2 CoverTravel => loading?.coverTravel ?? Vector2.zero;
        public bool CoversMoving => SlidingCovers && !loading.coverTravel.Equals(loading.coverTarget);

        public void ToggleCover(int hold)
        {
            if (!SlidingCovers || hold < 0 || hold >= 4) return;
            int pair = hold / 2;
            float target = hold % 2 == 0 ? 1 : -1;
            loading.coverTarget[pair] = loading.coverTarget[pair] == target ? 0 : target;
        }

        public void SetTankPreset(int preset)
        {
            if ((!Tanker && !SlidingCovers) || preset < 0 || preset > (SlidingCovers ? 3 : 2)) return;
            if (SlidingCovers)
                foreach (float command in engineCommands)
                    if (Mathf.Abs(command) > .001f) { loadingStatus = "STOP ENGINES TO TRANSFER"; return; }
            if (body.linearVelocity.magnitude > data.loading.maximumTransferSpeedMps)
            {
                loadingStatus = "STOP TO CHANGE PRESET";
                return;
            }
            StopLoading();
            loading = preset == 3 ? LoadingModel.River(data) : LoadingModel.Initial(data, preset == 2 ? 1 : 0);
            if (preset == 1)
                for (int i = 0; i < loading.massKg.Length; i++)
                    loading.massKg[i] = data.loading.compartments[i].ballastedKg;
            consumed = 0;
            ApplyLoading(VesselParameters.Create(data, loading));
        }

        public void TransferTo(int target)
        {
            if (!Tanker || target < 0 || target >= loading.commands.Length) return;
            if (transferSource < 0)
            {
                StopLoading();
                transferSource = target;
                loadingStatus = "SELECT DESTINATION";
                return;
            }
            transferTarget = target;
            loadingStatus = "TRANSFER SELECTED";
        }

        private void StepTanker(float dt)
        {
            if (Tanker.AvailableKw < 70) bowThrusterCommand = 0;
            if (FuelKg <= 0) { SetThrottleCommand(0); return; }
            for (int i = 0; i < EngineCount; i++)
                consumed += dt * data.engine.powerPerEngineW * .001f * model.Shafts[i].FuelFraction *
                    Mathf.Abs(ShaftRpm(i)) / data.engine.ratedPropellerRpm * data.loading.fuelKgPerKwh / 3600;
            if (consumed < 1) return;
            loading.massKg[fuelIndex] = Mathf.Max(0, FuelKg - consumed);
            consumed = 0;
            ApplyLoading(VesselParameters.Create(data, loading, parameters));
        }
        public bool HasLoading => loading != null;
        public LoadingState CaptureLoading() => loading?.Copy();
        private string loadingStatus = "STOPPED";
        public string LoadingStatus => ShipSimulator.UI.Localization.Source(loadingStatus);
        public float CompartmentMassKg(int index) => loading.massKg[index];

        public void SetLoadingCommand(int index, float command)
        {
            if (loading == null || index < 0 || index >= loading.commands.Length || float.IsNaN(command) || float.IsInfinity(command)) return;
            if (transferSource >= 0) StopLoading();
            loading.commands[index] = Mathf.Clamp(command, -1, 1);
        }

        public void StopLoading()
        {
            transferSource = transferTarget = -1;
            transferRemainder = 0;
            if (loading != null) Array.Clear(loading.commands, 0, loading.commands.Length);
        }

        public Rigidbody Body => body;
        public VesselData Data => data;
        public VesselParameters Parameters => parameters;
        public ManoeuvringModel Model => model;
        public HydrostaticsModel Hydrostatics => hydrostatics;
        public ManoeuvringOutput Diagnostics => diagnostics;
        // Test and trial harnesses step the vessel themselves with Simulate.
        public bool ManualStepping { get; set; }
        public int EngineCount => engineCommands.Length;
        public float ThrottleCommand => Mean(engineCommands);
        public float RudderCommand => rudderCommand;
        public float ActualThrottle
        {
            get
            {
                if (model == null || model.Shafts.Length == 0) return 0f;
                float sum = 0f;
                foreach (EngineShaft shaft in model.Shafts) sum += shaft.Rps / shaft.RatedRps;
                return Mathf.Clamp(sum / model.Shafts.Length, -1f, 1f);
            }
        }
        public float RudderAngleDeg => model != null ? model.RudderAngleRad * Mathf.Rad2Deg : 0f;
        public Vector3 RelativeWaterVelocity => relativeWaterVelocity;
        public Vector3 EffectiveCurrentMps => CalculateEffectiveCurrent(transform.position);
        public float LoadFraction => parameters != null ? parameters.LoadFraction : 0f;
        public float CurrentMassKg => body != null ? body.mass : 0f;
        // Still-water draft for the loading condition.
        public float EstimatedDraftM => parameters != null ? parameters.Draft : 0f;
        // Still-water trim over Lpp for the loading condition, bow-down positive.
        public float EstimatedTrimM => parameters != null ? parameters.TrimM : 0f;
        public HydrostaticRange HydrostaticRange => parameters != null ? parameters.HydrostaticRange : HydrostaticRange.Supported;
        public float EstimatedSquatM => Mathf.Max(diagnostics.BowSquatM, diagnostics.SternSquatM);
        // Deepest keel point below the still water surface, including squat, trim and heel.
        public float EffectiveDraftM => effectiveDraft;
        public GroundingController Grounding => grounding;
        public Vector3 WindVelocityMps => windVelocityMps;
        public float WaterLevel => waterLevel;

        public float EngineCommand(int index) => engineCommands[index];
        public float ShaftRpm(int index) => model != null ? model.Shafts[index].Rps * 60f : 0f;
        public float EngineLoadFraction(int index) => model != null ? model.Shafts[index].LoadFraction : 0f;
        public float PropellerThrustN(int index) => model != null ? model.PropellerThrustN[index] : 0f;
        // Fraction of the propeller discs under water in the last step; 1 where the vessel has no loading model.
        public float PropellerImmersion { get; private set; } = 1f;
        // Counts restores and resets, which move the vessel and its machinery without simulating the way there.
        public int RestoreCount { get; private set; }
        public bool HasBowThruster => model != null && model.BowThruster != null;
        public float BowThrusterCommand => bowThrusterCommand;
        public float BowThrusterOutput => HasBowThruster ? model.BowThruster.Output : 0f;
        public float BowThrusterThrustN => HasBowThruster ? model.BowThruster.ThrustN : 0f;
        public ShipSimulator.Visuals.VesselMechanisms Mechanisms => GetComponent<ShipSimulator.Visuals.VesselMechanisms>();

        public void SetHatchPosition(ShipSimulator.Visuals.HatchPosition target) => Mechanisms?.SetHatches(target);
        public GroundTackle GroundTackle => tackle != null && tackle.IsFitted ? tackle : null;

        // Every anchor at once: let go, or heave up.
        public void SetAnchorsReleased(bool released)
        {
            GroundTackle anchors = GroundTackle;
            if (anchors == null) return;
            for (int i = 0; i < anchors.AnchorCount; i++)
                anchors.SetChainCommand(i, released ? ChainCommand.LetGo : ChainCommand.Heave);
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            data = GetComponent<VesselDataLoader>().Load();
            startPosition = transform.position;
            startRotation = transform.rotation;
            currentField = FindAnyObjectByType<CurrentFieldProvider>();
            bathymetry = FindAnyObjectByType<ScenarioBathymetry>();
            grounding = GetComponent<GroundingController>();
            tackle = GetComponent<GroundTackle>();
            if (data == null)
            {
                enabled = false;
                return;
            }
            Tanker = GetComponent<ShipSimulator.Visuals.TankerEquipment>();
            if (data.steeringNozzle?.centreRudder == true) shaftImmersion = new float[data.propeller.count];
            if (Tanker) fuelIndex = Array.FindIndex(data.loading.compartments, c => c.id == "Fuel");
            ConfigureLoading(data.massProperties.loadFraction);
        }

        public void ConfigureLoading(float loadFraction)
        {
            loading = LoadingModel.Supported(data) ? LoadingModel.Initial(data, loadFraction) : null;
            ApplyLoading(VesselParameters.Create(data, loadFraction));
        }

        private void ApplyLoading(VesselParameters next)
        {
            parameters = next;
            model = new ManoeuvringModel(parameters, model);
            hydrostatics = new HydrostaticsModel(parameters);
            if (engineCommands.Length != parameters.Data.propeller.count)
                engineCommands = new float[parameters.Data.propeller.count];
            stationCurrent = new float[model.Hull.StationCount];
            effectiveDraft = Mathf.Max(parameters.Draft, parameters.DraftAt(0.5f * parameters.Lpp),
                parameters.DraftAt(-0.5f * parameters.Lpp));

            body.mass = parameters.Mass;
            body.centerOfMass = parameters.CentreOfMassLocalM;
            // Unity body axes: x pitches, y yaws, z rolls.
            body.inertiaTensor = new Vector3(parameters.PitchInertia, parameters.YawInertiaAtG, parameters.RollInertia);
            body.inertiaTensorRotation = Quaternion.identity;
            body.useGravity = true;
            body.linearDamping = 0f;
            body.angularDamping = 0f;
            body.maxAngularVelocity = 1f;
            body.collisionDetectionMode = HullCollisionDetection.Mode;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.solverIterations = 12;
            body.solverVelocityIterations = 4;
        }

        private void Update()
        {
            if (ShipSimulator.UI.GameplayInput.KeyboardBlocked || data == null) return;
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            float throttleInput = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            float rudderInput = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float step = throttleInput * data.controlLimits.throttleCommandRatePerSecond * Time.deltaTime;
            for (int i = 0; i < engineCommands.Length; i++)
                engineCommands[i] = Mathf.Clamp(engineCommands[i] + step, -1f, 1f);
            rudderCommand = Mathf.MoveTowards(rudderCommand, rudderInput, data.controlLimits.rudderCommandRatePerSecond * Time.deltaTime);
            if (keyboard.spaceKey.wasPressedThisFrame) SetThrottleCommand(0f);
            if (keyboard.rKey.wasPressedThisFrame) ResetVessel();
        }

        private void FixedUpdate()
        {
            if (!ManualStepping) Simulate(Time.fixedDeltaTime);
        }

        public void Simulate(float dt)
        {
            using var measurement = PerformanceMarker.Auto();
            if (model == null) return;
            if (Tanker) StepTanker(dt);
            StepLoading(dt);
            if (grounding != null && grounding.isActiveAndEnabled) grounding.Step(dt);
            if (tackle != null && tackle.isActiveAndEnabled) tackle.Step(dt);
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
            forward = forward.sqrMagnitude > 1e-6f ? forward.normalized : Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 midship = transform.position;

            Vector3 current = CalculateEffectiveCurrent(midship);
            Vector3 shipVelocity = body.GetPointVelocity(midship);
            relativeWaterVelocity = shipVelocity - current;
            relativeWaterVelocity.y = 0f;
            float depth = SampleDepth(midship);
            SampleBankFlowAreas(midship, right, depth, out float portArea, out float starboardArea);
            Vector3 air = windVelocityMps - shipVelocity;

            var input = new ManoeuvringInput
            {
                SurgeSpeed = Vector3.Dot(relativeWaterVelocity, forward),
                SwaySpeed = Vector3.Dot(relativeWaterVelocity, right),
                YawRate = body.angularVelocity.y,
                EngineCommands = engineCommands,
                RudderCommand = rudderCommand,
                BowThrusterCommand = bowThrusterCommand,
                RelativeWind = new Vector2(Vector3.Dot(air, forward), Vector3.Dot(air, right)),
                DepthM = depth,
                PortFlowAreaM2 = portArea,
                StarboardFlowAreaM2 = starboardArea,
                StationSwayCurrent = SampleCurrentShear(midship, forward, right, current),
                ExternalX = externalX,
                ExternalY = externalY,
                ExternalN = externalN,
                HasPropellerImmersion = loading != null,
                PropellerImmersion = loading != null ? LocalPropellerImmersion() : 1f,
                ShaftImmersion = loading != null ? shaftImmersion : null
            };
            PropellerImmersion = input.PropellerImmersion;
            externalX = externalY = externalN = 0f;
            diagnostics = model.Step(input, dt);
            if (grounding != null && grounding.isActiveAndEnabled) grounding.ResolveFriction(model, ref diagnostics, dt);

            body.AddForce(forward * diagnostics.GravityCentreAccelerationX + right * diagnostics.GravityCentreAccelerationY,
                ForceMode.Acceleration);
            body.AddTorque(Vector3.up * diagnostics.YawAcceleration, ForceMode.Acceleration);

            // Roll moment about G: lateral hull forces act near half draft, wind at its centroid height.
            // Positive torque about forward heels to port in Unity's frame.
            float turningLever = parameters.CentreOfGravityAboveKeel - 0.5f * parameters.Draft;
            float windLever = parameters.WindCentroidHeight + 0.5f * parameters.Draft;
            float heel = parameters.Mass * diagnostics.GravityCentreAccelerationY * turningLever - diagnostics.WindY * windLever;
            body.AddTorque(forward * heel, ForceMode.Force);

            diagnostics.SupportLiftN = SupportModel.Apply(parameters, body, transform,
                waterLevel, diagnostics.SupportFraction);

            hydrostatics.Apply(body, transform, waterLevel, diagnostics.BowSquatM, diagnostics.SternSquatM,
                Tanker || SlidingCovers ? windVelocityMps : Vector3.zero);
            effectiveDraft = Mathf.Max(KeelDepth(0.5f * parameters.Lpp), KeelDepth(0f), KeelDepth(-0.5f * parameters.Lpp));
            // Skegs and foils reach below the lifted hull, so they set the clearance that matters.
            if (SupportModel.Lifts(data.support))
                for (int i = 0; i < 4; i++)
                    effectiveDraft = Mathf.Max(effectiveDraft,
                        waterLevel - transform.TransformPoint(SupportModel.ContactPoint(parameters, i)).y);
        }

        public float SampleDepth(Vector3 worldPosition)
        {
            if (depthProvider != null) return depthProvider(worldPosition);
            return bathymetry != null ? bathymetry.Sample(worldPosition).DepthM : FairwayModel.DepthAt(worldPosition);
        }

        // Depth and bottom type below a point; a depth provider set for tests reports sand.
        public BathymetrySample SampleBottom(Vector3 worldPosition)
        {
            if (depthProvider != null) return new BathymetrySample(depthProvider(worldPosition), RiverBottomType.Sand);
            return bathymetry != null ? bathymetry.Sample(worldPosition)
                : new BathymetrySample(FairwayModel.DepthAt(worldPosition), RiverBottomType.Sand);
        }

        public void SetDepthProvider(Func<Vector3, float> provider)
        {
            depthProvider = provider;
        }

        // Horizontal force from contact or lines, accumulated into the next manoeuvring solve.
        public void AddExternalForce(Vector3 worldForce, Vector3 worldPoint)
        {
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            float fx = Vector3.Dot(worldForce, forward);
            float fy = Vector3.Dot(worldForce, right);
            Vector3 offset = worldPoint - transform.position;
            externalX += fx;
            externalY += fy;
            externalN += Vector3.Dot(offset, forward) * fy - Vector3.Dot(offset, right) * fx;
        }

        // Fraction of the propeller disc below the local water surface in the hull's present attitude, lowered by
        // the stern squat of the previous step, as the still-water value is for the loading condition.
        private float LocalPropellerImmersion()
        {
            VesselPropeller propeller = data.propeller;
            float axis = parameters.KeelLocalY + data.loading.propellerAxisHeightAboveKeelM;
            float sum = 0f;
            for (int i = 0; i < propeller.count; i++)
            {
                Vector3 hub = transform.TransformPoint(propeller.lateralPositionsM[i], axis, propeller.longitudinalPositionsM[i]);
                float depth = waterLevel - diagnostics.SternSquatM - hub.y;
                float wet = Mathf.Clamp01((depth + 0.5f * propeller.diameterM) / propeller.diameterM);
                if (shaftImmersion != null) shaftImmersion[i] = wet;
                sum += wet;
            }
            return propeller.count > 0 ? sum / propeller.count : 1f;
        }

        private float KeelDepth(float localZ)
        {
            return waterLevel - transform.TransformPoint(0f, parameters.KeelLocalY, localZ).y;
        }

        private void SampleBankFlowAreas(Vector3 midship, Vector3 right, float depth, out float port, out float starboard)
        {
            port = starboard = float.PositiveInfinity;
            if (float.IsInfinity(depth)) return;
            float width = data.restrictedWater.bankSamplingWidthBeams * parameters.Beam;
            float step = width / BankSamplesPerSide;
            float portSum = 0f, starboardSum = 0f;
            for (int k = 0; k < BankSamplesPerSide; k++)
            {
                float offset = 0.5f * parameters.Beam + (k + 0.5f) * step;
                float starboardDepth = SampleDepth(midship + right * offset);
                float portDepth = SampleDepth(midship - right * offset);
                if (float.IsInfinity(starboardDepth) || float.IsInfinity(portDepth)) return;
                starboardSum += Mathf.Max(0f, starboardDepth) * step;
                portSum += Mathf.Max(0f, portDepth) * step;
            }
            port = portSum;
            starboard = starboardSum;
        }

        private float[] SampleCurrentShear(Vector3 midship, Vector3 forward, Vector3 right, Vector3 current)
        {
            if (currentField == null) return null;
            for (int i = 0; i < stationCurrent.Length; i++)
            {
                Vector3 local = currentField.Sample(midship + forward * model.Hull.StationPosition(i));
                stationCurrent[i] = Vector3.Dot(local - current, right);
            }
            return stationCurrent;
        }

        private void ResetVessel()
        {
            StopLoading();
            body.position = startPosition;
            body.rotation = startRotation;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            SetThrottleCommand(0f);
            rudderCommand = 0f;
            bowThrusterCommand = 0f;
            externalX = externalY = externalN = 0f;
            model?.RestoreActuators(0f, null);
            model?.BowThruster?.Restore(0f);
            Mechanisms?.RestoreState(null);
            if (tackle != null) tackle.ResetState();
            GetComponent<PushUnit>()?.Restore(null);
            RestoreCount++;
        }

        public void RestoreVoyage(ShipSimulator.Persistence.VoyageSave save)
        {
            transferSource = transferTarget = -1;
            transferRemainder = 0;
            consumed = 0;
            if (save.loading != null && save.loading.present)
            {
                LoadingModel.Validate(data, save.loading);
                loading = save.loading.Copy();
                ApplyLoading(VesselParameters.Create(data, loading));
            }
            else if (LoadingModel.Supported(data)) ConfigureLoading(data.massProperties.loadFraction);
            body.position = save.position;
            body.rotation = save.rotation;
            body.linearVelocity = save.velocity;
            body.angularVelocity = save.angularVelocity;
            rudderCommand = save.rudder;
            var rps = new float[engineCommands.Length];
            for (int i = 0; i < engineCommands.Length; i++)
            {
                bool perEngine = save.engineCommands != null && save.engineCommands.Length == engineCommands.Length;
                engineCommands[i] = perEngine ? save.engineCommands[i] : save.throttle;
                bool perShaft = save.shaftRps != null && save.shaftRps.Length == engineCommands.Length;
                rps[i] = perShaft ? save.shaftRps[i] : save.actualThrottle * parameters.RatedRps;
            }
            model.RestoreActuators(save.rudderAngle * Mathf.Deg2Rad, rps);
            bowThrusterCommand = HasBowThruster ? Mathf.Clamp(save.bowThrusterCommand, -1f, 1f) : 0f;
            model.BowThruster?.Restore(save.bowThrusterOutput);
            GetComponent<PushUnit>()?.Restore(save.pushUnit);
            RestoreCount++;
            activeCurrentZones.Clear();
            UnityEngine.Physics.SyncTransforms();
            foreach (RiverCurrentZone zone in FindObjectsByType<RiverCurrentZone>())
            {
                if (!zone.isActiveAndEnabled) continue;
                BoxCollider trigger = zone.GetComponent<BoxCollider>();
                foreach (Collider hull in GetComponentsInChildren<Collider>())
                {
                    if (!hull.enabled || hull.isTrigger) continue;
                    if (UnityEngine.Physics.ComputePenetration(hull, hull.transform.position, hull.transform.rotation,
                        trigger, trigger.transform.position, trigger.transform.rotation, out _, out _))
                    {
                        activeCurrentZones.Add(zone);
                        break;
                    }
                }
            }
        }

        public float[] CaptureEngineCommands() => (float[])engineCommands.Clone();

        private void StepLoading(float dt)
        {
            if (loading == null || dt <= 0) return;
            if (SlidingCovers && body.linearVelocity.magnitude <= data.loading.maximumTransferSpeedMps)
            {
                for (int pair = 0; pair < 2; pair++)
                {
                    float direction = pair == 0 ? 1 : -1;
                    float target = loading.coverTarget[pair] * direction;
                    float current = loading.coverTravel[pair] * direction;
                    // Opening the inner hold ends after pairing. The outer hold needs a second traverse.
                    float limit = target < 0 ? -.5f : target;
                    current = current < 0 ? current * .5f : current;
                    current = Mathf.MoveTowards(current, limit, dt / 90);
                    loading.coverTravel[pair] = direction * (current < 0 ? 2 * current : current);
                }
            }
            bool active = false;
            foreach (float command in loading.commands) active |= command != 0;
            if (!active && transferTarget < 0)
            {
                loadingStatus = transferSource >= 0 ? "SELECT DESTINATION" : "STOPPED";
                return;
            }
            foreach (float command in engineCommands)
                if (Mathf.Abs(command) > .001f) { loadingStatus = "STOP ENGINES TO TRANSFER"; return; }
            if (body.linearVelocity.magnitude > data.loading.maximumTransferSpeedMps)
            { loadingStatus = "TRANSFER PAUSED: VESSEL MOVING"; return; }
            bool accessible = Mechanisms == null || (!Mechanisms.HatchesMoving &&
                Mechanisms.Target == ShipSimulator.Visuals.HatchPosition.HalfOpen);
            float rate = 1;
            if (Tanker)
            {
                var spec = data.loading;
                bool cargo = false, ballast = false;
                for (int i = 0; i < loading.commands.Length; i++)
                {
                    if (loading.commands[i] == 0 && i != transferSource) continue;
                    cargo |= spec.compartments[i].kind == "cargo";
                    ballast |= spec.compartments[i].kind == "ballast";
                }
                int demand = Tanker.AuxiliaryKw + (cargo ? Tanker.PumpKw : 0) + (ballast ? 32 : 0);
                if (demand > Tanker.AvailableKw || (cargo && Tanker.Pumps == 0))
                { loadingStatus = "CHECK PUMPS / POWER"; return; }
                rate = Tanker.Pumps == 3 ? spec.strippingPumpM3H / (2 * spec.cargoPumpM3H) : Tanker.Pumps * .5f;
                if (transferTarget >= 0)
                {
                    var c = spec.compartments[transferSource];
                    float kg = dt * c.transferKgPerSecond * (cargo ? rate : 1) + transferRemainder;
                    float moved = LoadingModel.Transfer(data, loading, transferSource, transferTarget, kg);
                    transferRemainder = kg - moved;
                    if (moved <= 0)
                    { StopLoading(); return; }
                    loadingStatus = "TRANSFERRING";
                    ApplyLoading(VesselParameters.Create(data, loading, parameters));
                    return;
                }
            }
            bool changed = LoadingModel.Step(data, loading, dt, accessible, rate);
            loadingStatus = changed ? "TRANSFERRING" : Tanker ? "LIMIT REACHED" :
                SlidingCovers ? "CHECK HATCH / LIMIT" : "LIMIT REACHED / OPEN HATCHES HALFWAY";
            if (changed) ApplyLoading(VesselParameters.Create(data, loading, parameters));
        }

        public float[] CaptureShaftRps()
        {
            if (model == null) return Array.Empty<float>();
            var rps = new float[model.Shafts.Length];
            for (int i = 0; i < rps.Length; i++) rps[i] = model.Shafts[i].Rps;
            return rps;
        }

        public void SetThrottleCommand(float value)
        {
            for (int i = 0; i < engineCommands.Length; i++) engineCommands[i] = Mathf.Clamp(value, -1f, 1f);
        }

        public void SetEngineCommand(int index, float value)
        {
            engineCommands[index] = Mathf.Clamp(value, -1f, 1f);
        }

        public void SetRudderCommand(float value)
        {
            rudderCommand = Mathf.Clamp(value, -1f, 1f);
        }

        // -1 full to port, 1 full to starboard; ignored on a vessel without a bow thruster.
        public void SetBowThrusterCommand(float value)
        {
            bowThrusterCommand = HasBowThruster ? Mathf.Clamp(value, -1f, 1f) : 0f;
        }

        public void CenterRudder()
        {
            rudderCommand = 0f;
        }

        public void SetWindVelocity(Vector3 velocityMps)
        {
            windVelocityMps = velocityMps;
        }

        // Used where no current zone or field applies.
        public void SetAmbientCurrent(Vector3 velocityMps)
        {
            ambientCurrentMps = velocityMps;
        }

        public void ResetToStart()
        {
            ResetVessel();
        }

        public void RegisterCurrentZone(RiverCurrentZone zone)
        {
            if (zone != null) activeCurrentZones.Add(zone);
        }

        public void UnregisterCurrentZone(RiverCurrentZone zone)
        {
            if (zone != null) activeCurrentZones.Remove(zone);
        }

        private Vector3 CalculateEffectiveCurrent(Vector3 position)
        {
            if (currentField != null) return currentField.Sample(position);
            activeCurrentZones.RemoveWhere(zone => zone == null || !zone.isActiveAndEnabled);
            if (activeCurrentZones.Count == 0) return ambientCurrentMps;
            Vector3 total = Vector3.zero;
            foreach (RiverCurrentZone zone in activeCurrentZones)
                total += zone.CurrentVelocityMps;
            return total / activeCurrentZones.Count;
        }

        private static float Mean(float[] values)
        {
            if (values.Length == 0) return 0f;
            float sum = 0f;
            foreach (float value in values) sum += value;
            return sum / values.Length;
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawDebugForces || body == null || model == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, relativeWaterVelocity * 5f);
            VesselPropeller propeller = data.propeller;
            float axis = LoadingModel.Supported(data) ? data.loading.propellerAxisHeightAboveKeelM : 1f;
            Gizmos.color = Color.red;
            for (int i = 0; i < propeller.count; i++)
            {
                Vector3 position = transform.TransformPoint(propeller.lateralPositionsM[i], parameters.KeelLocalY + axis,
                    propeller.longitudinalPositionsM[i]);
                Gizmos.DrawRay(position, transform.forward * model.PropellerThrustN[i] / 50000f);
            }
            Gizmos.color = Color.yellow;
            for (int j = 0; j < data.rudder.count; j++)
            {
                Vector3 position = transform.TransformPoint(data.rudder.lateralPositionsM[j], parameters.KeelLocalY + 1f,
                    data.rudder.longitudinalPositionM);
                Gizmos.DrawRay(position, -transform.right * model.RudderNormalForceN[j] / 50000f);
            }
        }
    }
}
