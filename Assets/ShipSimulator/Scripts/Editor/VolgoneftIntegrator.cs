using System.IO;
using System.Linq;
using ShipSimulator.Physics;
using ShipSimulator.Visuals;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShipSimulator.Editor
{
    public static class VolgoneftIntegrator
    {
        private const string Folder = "Assets/ShipSimulator/Models/Volgoneft1577/";
        private const string Path = "Assets/ShipSimulator/Prefabs/Vessels/Volgoneft1577.prefab";

        [MenuItem("Ship Simulator/Integrate Volgoneft 1577 Blender Model")]
        public static void Run()
        {
            UpdatePrefab();
            ShipAudioBuilder.Tanker(AssetDatabase.LoadAssetAtPath<ShipSimulator.Audio.VesselSoundProfile>(
                ShipAudioBuilder.ProfilePath("volgoneft-1577")));
            AssetDatabase.SaveAssets();
        }

        public static GameObject UpdatePrefab()
        {
            string file = Folder + "Volgoneft1577.fbx";
            return BlenderVesselImport.Update(file, Path, "VN", 8.45f, 66.3f, (root, parts, finishes) =>
            {
                Vector3 Point(string name) => root.transform.InverseTransformPoint(parts[name].position);
                var data = JsonUtility.FromJson<VesselData>(File.ReadAllText("Assets/ShipSimulator/Data/Vessels/Volgoneft1577.json"));
                root.GetComponent<Rigidbody>().mass = data.massProperties.loadedMassKg;
                root.GetComponent<VesselLayout>().Configure("volgoneft-1577", 132.6f / 138.3f,
                    new Vector3(-.5f,10.73f,-50.6f), new Vector3(-.5f,9,50),
                    new Vector3(-7.32f,10.12f,-48),9, new Vector3(0,10.3f,44),4.3f,
                    new Vector3(0,13.8f,-52),11.5f, new Vector3(0,5.25f,-66.1f),4.22f);
                T Ensure<T>() where T : Component => root.GetComponent<T>() ?? root.AddComponent<T>();
                var equipment = Ensure<TankerEquipment>();
                equipment.screws = new[] { parts["ScrewPort"], parts["ScrewStarboard"] };
                equipment.rudders = new[] { parts["HelmPort"], parts["HelmStarboard"] };
                equipment.anchors = new[] { parts["HallPort"], parts["HallStarboard"], parts["HallStern"] };
                equipment.wash = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/ShipSimulator/Audio/Library/Propulsion/Loop_PropellerWash.wav");
                Ensure<GroundTackle>().Configure(new[] { "port", "starboard", "stern" },
                    equipment.anchors.Select(t => Point(t.name)).ToArray(), new[] { 1.05f,1.05f,.75f });
                Ensure<GroundTackleVisual>().Configure(finishes["Steel"], finishes["Timber"]);
                var stations = root.transform.Find("TankerStations");
                if (stations) Object.DestroyImmediate(stations.gameObject);
                stations = new GameObject("TankerStations").transform;
                stations.SetParent(root.transform, false);
                Vector3[] locations = { new(4.9f,4.6f,58), new(6,4.6f,54), new(7.6f,2.5f,35), new(7.6f,2.5f,-32), new(6.8f,4.8f,-55) };
                for (int i = 0; i < data.groundTackle.stations.Length; i++)
                {
                    string id = data.groundTackle.stations[i].id;
                    var point = new GameObject(id).AddComponent<MooringPoint>();
                    point.transform.SetParent(stations, false);
                    Vector3 pos = locations[i / 2];
                    if (i % 2 == 1) pos.x *= -1;
                    point.transform.localPosition = pos;
                    point.Configure(id, id, MooringPointKind.Ship, Vector3.right * Mathf.Sign(pos.x) * .4f, i);
                }
                foreach (float z in new[] { -36f, 5f, 44f })
                {
                    var lamp = new GameObject("DeckLamp").AddComponent<Light>();
                    lamp.transform.SetParent(stations, false);
                    lamp.transform.localPosition = new Vector3(0,7,z);
                    lamp.color = new Color(1,.83f,.57f);
                    lamp.range = 21;
                    lamp.intensity = 24;
                    lamp.enabled = false;
                }
            });
        }
    }
}
