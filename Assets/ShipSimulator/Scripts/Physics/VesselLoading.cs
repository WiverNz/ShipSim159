using System;
using System.IO;
using UnityEngine;

namespace ShipSimulator.Physics
{
    [Serializable]
    public sealed class VesselLoading
    {
        public bool enabled;
        public Vector3 lightshipCentreLocalM;
        public float propellerAxisHeightAboveKeelM;
        public float maximumTransferSpeedMps;
        public bool estimated;
        public LoadCompartment[] compartments;
        public bool liquidTransfer;
        public float fuelKgPerKwh;
        public float cargoPumpM3H;
        public float strippingPumpM3H;
        public float ballastPumpM3H;
        public float riverDeadweightKg;
        public bool slidingCovers;
        public float coamingHeightM;
    }

    [Serializable]
    public sealed class LoadCompartment
    {
        public string id;
        public string kind;
        public float capacityKg;
        public float volumeM3;
        public float densityKgM3;
        public float ballastedKg;

        public bool VariableHeight => densityKgM3 > 0 || (kind == "cargo" && volumeM3 > 0);
        public Vector3 Centre(float kg) => !VariableHeight ? centreLocalM :
            centreLocalM - Vector3.up * (.5f * sizeM.y * (1 - kg / capacityKg));
        public float initialKg;
        public float transferKgPerSecond;
        public Vector3 centreLocalM;
        public Vector3 sizeM;
    }

    [Serializable]
    public sealed class LoadingState
    {
        public bool present;
        public bool river;
        public Vector2 coverTravel, coverTarget;
        public string[] compartmentIds;
        public float[] massKg;
        public float[] commands;

        public LoadingState Copy() => new LoadingState
        {
            present = present, river = river, coverTravel = coverTravel, coverTarget = coverTarget,
            compartmentIds = (string[])compartmentIds.Clone(),
            massKg = (float[])massKg.Clone(), commands = (float[])commands.Clone()
        };

        public void Validate()
        {
            for (int pair = 0; pair < 2; pair++)
                if (!Finite(coverTravel[pair]) || Mathf.Abs(coverTravel[pair]) > 1 ||
                    !Finite(coverTarget[pair]) || Mathf.Abs(coverTarget[pair]) > 1 || coverTarget[pair] % 1 != 0)
                    throw new InvalidDataException("Invalid sliding cover position.");
            if (!present || compartmentIds == null || massKg == null || commands == null || massKg.Length == 0 ||
                massKg.Length > 32 || massKg.Length != commands.Length || massKg.Length != compartmentIds.Length)
                throw new InvalidDataException("Invalid loading state arrays.");
            for (int i = 0; i < massKg.Length; i++)
                if (string.IsNullOrWhiteSpace(compartmentIds[i]) || !Finite(massKg[i]) || massKg[i] < 0 ||
                    !Finite(commands[i]) || Mathf.Abs(commands[i]) > 1)
                    throw new InvalidDataException("Invalid compartment mass or transfer command.");
        }

        private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }

    public static class LoadingModel
    {
        public static bool Supported(VesselData data) => data.loading != null && data.loading.enabled;
        public static LoadingState Initial(VesselData data, float fraction = 1)
        {
            var state = new LoadingState
            {
                present = true,
                compartmentIds = new string[data.loading.compartments.Length],
                massKg = new float[data.loading.compartments.Length],
                commands = new float[data.loading.compartments.Length]
            };
            for (int i = 0; i < state.massKg.Length; i++)
            {
                state.compartmentIds[i] = data.loading.compartments[i].id;
                state.massKg[i] = data.loading.compartments[i].initialKg * Mathf.Clamp01(fraction);
            }
            return state;
        }

        public static LoadingState River(VesselData data)
        {
            var state = Initial(data);
            float cargo = 0;
            for (int i = 0; i < state.massKg.Length; i++)
                if (data.loading.compartments[i].kind == "cargo") cargo += state.massKg[i];
            float reduction = Payload(state) - data.loading.riverDeadweightKg;
            if (data.loading.riverDeadweightKg <= 0 || cargo <= 0 || reduction < 0 || reduction > cargo)
                throw new InvalidDataException("No valid river load for this vessel.");
            state.river = true;
            for (int i = 0; i < state.massKg.Length; i++)
                if (data.loading.compartments[i].kind == "cargo") state.massKg[i] *= 1 - reduction / cargo;
            return state;
        }

        public static float Payload(LoadingState state)
        {
            float mass = 0;
            foreach (float value in state.massKg) mass += value;
            return mass;
        }

        public static float Budget(VesselData data) => Mathf.Min(data.massProperties.deadweightKg,
            data.massProperties.loadedMassKg - data.massProperties.lightshipMassKg);

        public static void Validate(VesselData data, LoadingState state)
        {
            state.Validate();
            if (!Supported(data) || state.massKg.Length != data.loading.compartments.Length)
                throw new InvalidDataException("Loading state does not match this vessel.");
            for (int i = 0; i < state.massKg.Length; i++)
                if (state.compartmentIds[i] != data.loading.compartments[i].id ||
                    state.massKg[i] > data.loading.compartments[i].capacityKg + .1f)
                    throw new InvalidDataException("Compartment identity changed or capacity exceeded.");
            if (state.river && data.loading.riverDeadweightKg <= 0)
                throw new InvalidDataException("Vessel has no river load line.");
            if (Payload(state) > (state.river ? data.loading.riverDeadweightKg : Budget(data)) + .5f)
                throw new InvalidDataException("Cargo, ballast and stores exceed the shared deadweight budget.");
        }

        // Withdraw first, then admit only what the shared displacement budget permits.
        public static bool Step(VesselData data, LoadingState state, float dt, bool cargoAccessible, float cargoRate = 1)
        {
            if (float.IsNaN(dt) || float.IsInfinity(dt) || dt <= 0) return false;
            bool changed = false;
            float cargo = 0, ballast = 0;
            if (data.loading.liquidTransfer || data.loading.ballastPumpM3H > 0)
            {
                for (int i = 0; i < state.commands.Length; i++)
                {
                    float demand = Mathf.Abs(state.commands[i]);
                    if (data.loading.compartments[i].kind == "cargo") cargo += demand;
                    else if (data.loading.compartments[i].kind == "ballast") ballast += demand;
                }
            }
            for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < state.massKg.Length; i++)
            {
                LoadCompartment c = data.loading.compartments[i];
                float command = state.commands[i];
                if ((command < 0) != (pass == 0) || command == 0 || (c.kind == "cargo" && !cargoAccessible)) continue;
                if (data.loading.slidingCovers && c.kind == "cargo" && !CoverOpen(state, i)) continue;
                float delta = command * c.transferKgPerSecond * dt;
                if (data.loading.liquidTransfer || data.loading.ballastPumpM3H > 0)
                {
                    if (data.loading.liquidTransfer && c.kind == "cargo") delta *= cargoRate / Mathf.Max(1, cargo);
                    if (c.kind == "ballast") delta /= Mathf.Max(1, ballast);
                }
                if (delta > 0) delta = Mathf.Min(delta, Mathf.Max(0, (state.river ? data.loading.riverDeadweightKg : Budget(data)) - Payload(state)));
                float next = Mathf.Clamp(state.massKg[i] + delta, 0, c.capacityKg);
                changed |= next != state.massKg[i];
                state.massKg[i] = next;
            }
            return changed;
        }

        // A positive travel opens the forward hold of a pair onto its aft neighbour.
        public static bool CoverOpen(LoadingState state, int hold) =>
            state.coverTravel[hold / 2] == (hold % 2 == 0 ? 1 : -1);

        public static void MassProperties(VesselData data, LoadingState state, out Vector3 centre, out Vector3 inertia)
        {
            float light = data.massProperties.lightshipMassKg;
            centre = light * data.loading.lightshipCentreLocalM;
            for (int i = 0; i < state.massKg.Length; i++)
                centre += state.massKg[i] * data.loading.compartments[i].Centre(state.massKg[i]);
            centre /= light + Payload(state);
            VesselMassProperties m = data.massProperties;
            inertia = light * new Vector3(m.pitchGyrationRadiusM * m.pitchGyrationRadiusM,
                m.yawGyrationRadiusM * m.yawGyrationRadiusM, m.rollGyrationRadiusM * m.rollGyrationRadiusM);
            inertia += Parallel(light, data.loading.lightshipCentreLocalM - centre);
            for (int i = 0; i < state.massKg.Length; i++)
            {
                LoadCompartment c = data.loading.compartments[i];
                Vector3 s = c.sizeM;
                if (c.VariableHeight) s.y *= state.massKg[i] / c.capacityKg;
                inertia += state.massKg[i] / 12 * new Vector3(s.y * s.y + s.z * s.z,
                    s.x * s.x + s.z * s.z, s.x * s.x + s.y * s.y);
                inertia += Parallel(state.massKg[i], c.Centre(state.massKg[i]) - centre);
            }
        }

        // Small-angle transverse free-surface moment for rectangular slack tanks (kg m).
        public static float FreeSurface(VesselData data, LoadingState state)
        {
            float moment = 0;
            for (int i = 0; i < state.massKg.Length; i++)
            {
                var c = data.loading.compartments[i];
                float fill = state.massKg[i] / c.capacityKg;
                if (c.densityKgM3 > 0 && fill > 0 && fill < 1)
                    moment += c.densityKgM3 * c.sizeM.z * Mathf.Pow(c.sizeM.x, 3) / 12;
            }
            return moment;
        }

        public static float Transfer(VesselData data, LoadingState state, int from, int to, float kg)
        {
            Validate(data, state);
            if (!(kg > 0) || from == to || from < 0 || to < 0 ||
                from >= state.massKg.Length || to >= state.massKg.Length) return 0;
            var a = data.loading.compartments[from];
            var b = data.loading.compartments[to];
            if (a.kind != b.kind || a.densityKgM3 != b.densityKgM3) return 0;
            float moved = Mathf.Min(kg, Mathf.Min(state.massKg[from], b.capacityKg - state.massKg[to]));
            if (moved <= 0) return 0;
            // Round on the larger tank, whose floating-point spacing is coarser.
            if (state.massKg[from] > state.massKg[to] + 2 * moved)
                moved = state.massKg[from] - (state.massKg[from] - moved);
            else
                moved = (state.massKg[to] + moved) - state.massKg[to];
            moved = Mathf.Min(moved, Mathf.Min(state.massKg[from], b.capacityKg - state.massKg[to]));
            state.massKg[from] -= moved;
            state.massKg[to] += moved;
            return moved;
        }

        private static Vector3 Parallel(float mass, Vector3 d) => mass *
            new Vector3(d.y * d.y + d.z * d.z, d.x * d.x + d.z * d.z, d.x * d.x + d.y * d.y);
    }
}
