using System;
using AriaSymphony;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class PolishVisuals
{
    public static string Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
        const string scene = "Assets/Scenes/AriaSymphony.unity";
        if (EditorSceneManager.GetActiveScene().path != scene) EditorSceneManager.OpenScene(scene);
        var world = UnityEngine.Object.FindAnyObjectByType<FlightWorld>();
        var serialized = new SerializedObject(world);
        var materials = serialized.FindProperty("materials");
        materials.arraySize = 11;
        materials.GetArrayElementAtIndex(9).objectReferenceValue = Material("IonParticles", "Aria/Particle", Color.white);
        materials.GetArrayElementAtIndex(10).objectReferenceValue = Material("PlanetAtmosphere", "Aria/Atmosphere", AriaPalette.Alpha(AriaPalette.Cyan, .85f));
        serialized.ApplyModifiedPropertiesWithoutUndo();
        var hull = Material("CeramicHull", "Universal Render Pipeline/Lit", AriaPalette.Ink);
        hull.SetFloat("_Metallic", .32f);
        hull.SetFloat("_Smoothness", .76f);
        var canopy = Material("Canopy", "Universal Render Pipeline/Lit", AriaPalette.Cyan * .40f);
        canopy.SetFloat("_Metallic", .65f);
        canopy.SetFloat("_Smoothness", .88f);
        Material("VioletPlanet", "Aria/Planet", AriaPalette.Violet * .48f);
        var sky = RenderSettings.skybox;
        sky.SetColor("_Cloud", AriaPalette.Violet * .45f);
        sky.SetColor("_Signal", AriaPalette.Cyan * .32f);
        EditorUtility.SetDirty(sky);
        RenderSettings.ambientLight = AriaPalette.Violet * .32f;
        foreach (var light in UnityEngine.Object.FindObjectsByType<Light>())
        {
            if (light.name == "WarmKey") { light.color = Color.Lerp(AriaPalette.Ink, AriaPalette.Gold, .22f); light.intensity = 1.7f; }
            if (light.name == "CyanRim") light.intensity = 20;
        }
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Aria/Materials/OrbitalVolume.asset");
        if (profile.TryGet<Bloom>(out var bloom)) { bloom.intensity.Override(.24f); bloom.threshold.Override(1.2f); bloom.scatter.Override(.65f); }
        if (!profile.TryGet<Vignette>(out var vignette))
        {
            vignette = profile.Add<Vignette>(true);
            AssetDatabase.AddObjectToAsset(vignette, profile);
        }
        vignette.intensity.Override(.16f);
        vignette.smoothness.Override(.45f);
        EditorUtility.SetDirty(profile);
        foreach (var component in profile.components) EditorUtility.SetDirty(component);
        EditorSceneManager.MarkSceneDirty(world.gameObject.scene);
        EditorSceneManager.SaveScene(world.gameObject.scene);
        AssetDatabase.SaveAssets();
        return "Updated visual materials, atmosphere, lighting, bloom and vignette; chart, rules and player settings preserved.";
    }

    static Material Material(string name, string shaderName, Color color)
    {
        var shader = Shader.Find(shaderName);
        if (shader == null) throw new InvalidOperationException("Missing shader " + shaderName);
        string path = "Assets/Aria/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.SetColor("_BaseColor", color);
        EditorUtility.SetDirty(material);
        return material;
    }
}
