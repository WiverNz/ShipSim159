using System.Globalization;
using System.IO;
using ShipSimulator.Physics;
using UnityEngine;

namespace ShipSimulator.Editor
{
    public static class VolgoneftTrials
    {
        public static void Run()
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            var data = JsonUtility.FromJson<VesselData>(File.ReadAllText("Assets/ShipSimulator/Data/Vessels/Volgoneft1577.json"));
            if (!VesselDataValidator.TryValidate(data, out string error)) throw new System.Exception(error);
            Directory.CreateDirectory("Logs");
            using var output = new StreamWriter("Logs/1577.csv");
            output.WriteLine("trial,time_s,east_m,north_m,kmh,heading_deg,port_rpm,stbd_rpm,diameter_m");
            foreach (string condition in new[] { "Light", "Ballast", "Loaded" })
            {
                var state = LoadingModel.Initial(data, condition == "Loaded" ? 1 : 0);
                if (condition == "Ballast")
                    for (int i = 0; i < state.massKg.Length; i++) state.massKg[i] = data.loading.compartments[i].ballastedKg;
                var p = VesselParameters.Create(data, state);
                var h = p.Equilibrium;
                Debug.Log($"VN {condition} {p.Mass} bow {p.DraftAt(64.3f)} stern {p.DraftAt(-64.3f)} KG {p.CentreOfGravityAboveKeel} GM {h.KbM + h.TransverseInertiaM4 / h.VolumeM3 - p.CentreOfGravityAboveKeel - p.FreeSurfaceMoment / p.Mass}");
            }
            var loaded = VesselParameters.Create(data);
            foreach (string trial in new[] { "Ahead", "Stop", "Port", "Starboard", "Coast", "Single", "Split", "Astern", "Bow", "Wind", "Shoal", "Zigzag" })
            {
                var sim = new ManoeuvringSimulator(loaded);
                if (trial == "Stop" || trial == "Port" || trial == "Starboard" || trial == "Coast" || trial == "Zigzag")
                    sim.Restore((trial == "Stop" ? 20.4f : 20) / 3.6f, 0, 0, 0, new[] { loaded.RatedRps, loaded.RatedRps });
                sim.SetEngineCommands(trial == "Stop" || trial == "Astern" ? -1 : trial == "Coast" || trial == "Bow" ? 0 : 1);
                if (trial == "Single") sim.EngineCommands[1] = 0;
                if (trial == "Split") sim.EngineCommands[1] = -1;
                if (trial == "Bow") sim.BowThrusterCommand = 1;
                if (trial == "Wind") { sim.WindMps = Vector2.right * 10; sim.CurrentMps = Vector2.right; }
                if (trial == "Shoal") sim.DepthM = 5;
                sim.RudderCommand = trial == "Port" ? -1 : trial == "Starboard" ? 1 : 0;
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
                    if (stop || i == 30000) { Debug.Log("VN " + row); break; }
                }
            }
        }
    }
}
