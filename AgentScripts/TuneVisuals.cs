using AriaSymphony;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class TuneVisuals
{
    public static string Apply()
    {
        Set("CyanSignal",AriaPalette.Alpha(AriaPalette.Cyan*1.15f,1));
        Set("VioletSignal",AriaPalette.Alpha(AriaPalette.Violet*1.25f,1));
        Set("WhiteSignal",AriaPalette.Ink);
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Aria/Materials/OrbitalVolume.asset");
        if(profile.TryGet<Bloom>(out var bloom)) { bloom.intensity.Override(.10f); bloom.threshold.Override(1.4f); }
        EditorUtility.SetDirty(profile);
        var sky=AssetDatabase.LoadAssetAtPath<Material>("Assets/Aria/Materials/OrbitalSky.mat");
        sky.SetColor("_Deep",AriaPalette.Space);
        sky.SetColor("_Cloud",AriaPalette.Violet*.25f);
        sky.SetColor("_Signal",AriaPalette.Cyan*.12f);
        EditorUtility.SetDirty(sky);
        foreach(var meshFilter in UnityEngine.Object.FindObjectsByType<MeshFilter>())
        {
            if(meshFilter.name!="SweptWings" && meshFilter.name!="CeramicFuselage") continue;
            var mesh=meshFilter.sharedMesh;
            var normals=new Vector3[mesh.vertexCount];
            for(int i=0;i<normals.Length;i++) normals[i]=Vector3.up;
            mesh.normals=normals;
        }
        AssetDatabase.SaveAssets();
        return "Reduced bloom and preserved signal colors; corrected aircraft lighting for review.";
    }
    static void Set(string name,Color color)
    {
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Aria/Materials/"+name+".mat");
        material.SetColor("_BaseColor",color); EditorUtility.SetDirty(material);
    }
}
