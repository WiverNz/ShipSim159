using System.Globalization;
using System.IO;
using ShipSimulator.Physics;
using UnityEngine;

namespace ShipSimulator.Editor
{
    public static class VolgoBaltTrials
    {
        public static void Run()
        {
            var previousCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                Simulate();
            }
            finally { CultureInfo.CurrentCulture = previousCulture; }
        }

        private static void Simulate()
        {
            var data = JsonUtility.FromJson<VesselData>(File.ReadAllText("Assets/ShipSimulator/Data/Vessels/VolgoBalt295AR.json"));
            if (!VesselDataValidator.TryValidate(data, out string error)) throw new System.Exception(error);
            Directory.CreateDirectory("Logs");
            using var output = new StreamWriter("Logs/295AR.csv");
            output.WriteLine("trial,time_s,east_m,north_m,kmh,heading_deg,port_rpm,stbd_rpm,diameter_m");
            foreach (string condition in new[] { "Light", "Ballast", "River", "Loaded" })
            {
                var state = condition == "River" ? LoadingModel.River(data) : LoadingModel.Initial(data, condition == "Loaded" ? 1 : 0);
                if (condition == "Ballast")
                    for (int i = 0; i < state.massKg.Length; i++) state.massKg[i] = data.loading.compartments[i].ballastedKg;
                var p = VesselParameters.Create(data, state);
                var h = p.Equilibrium;
                Debug.Log($"VB {condition} {p.Mass} bow {p.DraftAt(55f)} stern {p.DraftAt(-55f)} KG {p.CentreOfGravityAboveKeel} GM {h.KbM + h.TransverseInertiaM4 / h.VolumeM3 - p.CentreOfGravityAboveKeel - p.FreeSurfaceMoment / p.Mass}");
            }
            var loaded = VesselParameters.Create(data);
            foreach (string trial in new[] { "Ahead", "Stop", "Port", "Starboard", "Turn15", "Coast", "Single", "Split", "Astern", "Wind", "Shoal", "Zigzag" })
            {
                var sim = new ManoeuvringSimulator(loaded);
                if (trial == "Stop" || trial == "Port" || trial == "Starboard" || trial == "Turn15" || trial == "Coast" || trial == "Zigzag")
                    sim.Restore(data.controlLimits.maxLoadedSpeedMps, 0, 0, 0, new[] { loaded.RatedRps, loaded.RatedRps });
                sim.SetEngineCommands(trial == "Stop" || trial == "Astern" ? -1 : trial == "Coast" ? 0 : 1);
                if (trial == "Single") sim.EngineCommands[1] = 0;
                if (trial == "Split") sim.EngineCommands[1] = -1;
                if (trial == "Wind") { sim.WindMps = Vector2.right * 10; sim.CurrentMps = Vector2.right; }
                if (trial == "Shoal") sim.DepthM = 5;
                sim.RudderCommand = (trial == "Port" ? -30 : trial == "Starboard" ? 30 : trial == "Turn15" ? 15 : 0) / data.rudder.maxAngleDeg;
                int sign = 1;
                for (int i = 1; i <= 30000; i++)
                {
                    if (trial == "Zigzag")
                    {
                        if (sign * sim.HeadingRad >= 10 * Mathf.Deg2Rad) sign *= -1;
                        sim.RudderCommand = sign * 10f / data.rudder.maxAngleDeg;
                    }
                    sim.Step(.04f);
                    bool stop = trial == "Stop" && sim.SurgeSpeed <= 0;
                    if (i % 125 != 0 && !stop) continue;
                    float diameter = Mathf.Abs(sim.YawRate) > .00001f ? 2 * sim.GroundVelocity.magnitude / Mathf.Abs(sim.YawRate) : 0;
                    string row = $"{trial},{i * .04f:F2},{sim.Position.x:F3},{sim.Position.y:F3},{sim.SurgeSpeed * 3.6f:F3},{sim.HeadingRad * Mathf.Rad2Deg:F3},{sim.Model.Shafts[0].Rps * 60:F2},{sim.Model.Shafts[1].Rps * 60:F2},{diameter:F2}";
                    output.WriteLine(row);
                    if (stop || i == 30000) { Debug.Log("VB " + row); break; }
                }
            }
        }
    }
}
