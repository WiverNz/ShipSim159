using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShipSimulator.Editor
{
    internal static class BlenderVesselImport
    {
        public static GameObject Update(string file, string prefab, string prefix, float halfBeam, float halfLength,
            Action<GameObject, Dictionary<string, Transform>, Dictionary<string, Material>> configure)
        {
            string folder = file.Substring(0, file.LastIndexOf('/') + 1);
            var importer = (ModelImporter)AssetImporter.GetAtPath(file);
            importer.globalScale = 1;
            importer.useFileScale = true;
            importer.bakeAxisConversion = true;
            importer.importAnimation = importer.importCameras = importer.importLights = importer.addCollider = false;
            importer.importNormals = ModelImporterNormals.Import;
            importer.SaveAndReimport();
            var root = PrefabUtility.LoadPrefabContents(prefab);
            try
            {
                var old = root.transform.Find("DetailedVisual");
                if (old) Object.DestroyImmediate(old.gameObject);
                var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(file), root.transform);
                model.name = "DetailedVisual";
                var parts = model.GetComponentsInChildren<Transform>().ToDictionary(t => t.name);
                Vector3 Point(string name) => root.transform.InverseTransformPoint(parts[name].position);
                Vector3 origin = Point("Waterline");
                model.transform.localRotation = Quaternion.Inverse(Quaternion.LookRotation(Point("BowReference") - origin, Point("UpReference") - origin));
                model.transform.localPosition = -Point("Waterline");
                if ((Point("StarboardReference") - Vector3.right * halfBeam).magnitude > .01f ||
                    (Point("BowReference") - Vector3.forward * halfLength).magnitude > .01f)
                    throw new InvalidOperationException($"Check FBX axes {Point("StarboardReference")} {Point("BowReference")}");
                var finishes = new Dictionary<string, Material>();
                foreach (string line in File.ReadLines(folder + "Finish.json"))
                {
                    var values = line.Split('"');
                    if (values.Length < 4) continue;
                    string key = values[1], path = folder + "Materials/" + prefix + "_" + key + ".mat";
                    var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (!mat)
                    {
                        mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                        AssetDatabase.CreateAsset(mat, path);
                    }
                    ColorUtility.TryParseHtmlString("#" + values[3], out Color color);
                    mat.SetColor("_BaseColor", color);
                    mat.SetFloat("_Metallic", key == "Steel" || key == "Brass" ? .72f : .14f);
                    mat.SetFloat("_Smoothness", key == "Glass" ? .84f : .51f);
                    mat.SetFloat("_Cull", 0);
                    EditorUtility.SetDirty(mat);
                    finishes.Add(key, mat);
                }
                var renderers = model.GetComponentsInChildren<Renderer>(true);
                foreach (var r in renderers)
                    r.sharedMaterials = r.sharedMaterials.Select(m => finishes[m.name]).ToArray();
                var group = model.AddComponent<LODGroup>();
                var levels = new LOD[3];
                for (int i = 0; i < 3; i++)
                {
                    var level = renderers.Where(r => r.name.EndsWith("_" + i) || !r.name.Contains("_")).ToArray();
                    levels[i] = new LOD(i == 0 ? .43f : i == 1 ? .13f : .002f, level);
                }
                group.SetLODs(levels);
                group.RecalculateBounds();
                configure(root, parts, finishes);
                PrefabUtility.SaveAsPrefabAsset(root, prefab);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            return AssetDatabase.LoadAssetAtPath<GameObject>(prefab);
        }
    }
}
