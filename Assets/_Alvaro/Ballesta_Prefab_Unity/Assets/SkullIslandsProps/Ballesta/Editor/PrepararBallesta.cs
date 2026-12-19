using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;

public static class PrepararBallesta
{
    private const string ModelGuid = "56790dda6b9b4ea391569789e59ed616";
    [InitializeOnLoadMethod]
    static void Schedule() => EditorApplication.delayCall += Reparar;
    [MenuItem("Tools/Skull Islands/Preparar Ballesta")]
    public static void Reparar()
    {
        string modelPath = AssetDatabase.GUIDToAssetPath(ModelGuid);
        if (string.IsNullOrEmpty(modelPath)) return;
        string folder = Path.GetDirectoryName(modelPath).Replace('\\', '/');
        string path = folder + "/Ballesta.prefab";
        Mesh mesh = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Mesh>().FirstOrDefault();
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(folder + "/Ballesta_Material.mat");
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/Ballesta_Albedo.png");
        if (!mesh || !mat || !tex) { Debug.LogWarning("Ballesta: falta importar la malla, material o textura."); return; }
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        if (shader && mat.shader != shader)
        {
            mat.shader = shader;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.12f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.4f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.4f);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
        }
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (!asset) { Debug.LogWarning("Ballesta: falta el prefab del paquete."); return; }
        MeshFilter old = asset.GetComponent<MeshFilter>();
        if (old && old.sharedMesh) return;
        GameObject obj = PrefabUtility.LoadPrefabContents(path);
        try {
            MeshFilter filter = obj.GetComponent<MeshFilter>() ?? obj.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = obj.GetComponent<MeshRenderer>() ?? obj.AddComponent<MeshRenderer>();
            if (!renderer.sharedMaterial) renderer.sharedMaterial = mat;
            PrefabUtility.SaveAsPrefabAsset(obj, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(obj); }
    }
}
