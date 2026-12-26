using System.Linq;
using ShipSimulator.Visuals;
using UnityEditor;
using UnityEngine;

namespace ShipSimulator.Editor
{
    public static class VolgoBaltIntegrator
    {
        [MenuItem("Ship Simulator/Integrate Volgo-Balt 2-95A R Blender Model")]
        public static void Run()
        {
            UpdatePrefab();
            AssetDatabase.SaveAssets();
        }

        public static GameObject UpdatePrefab()
        {
            return BlenderVesselImport.Update("Assets/ShipSimulator/Models/VolgoBalt295AR/VolgoBalt295AR.fbx",
                "Assets/ShipSimulator/Prefabs/Vessels/VolgoBalt295AR.prefab", "VB", 6.593f, 56.935f, (root, parts, finishes) =>
            {
                var pane = finishes["Pane"];
                pane.SetColor("_BaseColor", new Color(.26f, .4f, .47f, .14f));
                pane.SetFloat("_Surface", 1);
                pane.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                pane.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                pane.SetFloat("_ZWrite", 0);
                pane.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                pane.SetOverrideTag("RenderType", "Transparent");
                pane.SetShaderPassEnabled("ShadowCaster", false);
                pane.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                EditorUtility.SetDirty(pane);
                root.GetComponent<Rigidbody>().mass = 4760000;
                root.GetComponent<VesselLayout>().Configure("volgobalt-295ar", 113.87f / 138.3f,
                    new Vector3(-.48f,8.02f,-38.09f), new Vector3(-.48f,6,47),
                    new Vector3(-6.22f,7.61f,-37.15f),6.55f, new Vector3(0,7.95f,48),3.6f,
                    new Vector3(0,11.35f,-42.5f),8.8f, new Vector3(0,4.81f,-56.6f),3.8f);
                var deck = root.GetComponent<VolgoBaltEquipment>() ?? root.AddComponent<VolgoBaltEquipment>();
                deck.screws = new[] { parts["ScrewPort"], parts["ScrewStarboard"] };
                deck.steering = new[] { parts["NozzlePort"], parts["NozzleStarboard"], parts["CentreRudder"] };
                deck.covers = Enumerable.Range(1,4).Select(i => parts["Cover" + i]).ToArray();
                deck.cargo = Enumerable.Range(1,4).Select(i => parts["Cargo" + i]).ToArray();
                foreach (var box in root.GetComponentsInChildren<BoxCollider>())
                {
                    Vector3 size = box.size;
                    size.y = 5.5f;
                    if (box.name == "MidshipCollision") size.x = 13.186f;
                    box.size = size;
                    Vector3 centre = box.center;
                    centre.y = -1.1f - root.transform.InverseTransformPoint(box.transform.position).y;
                    box.center = centre;
                }
            });
        }
    }
}
