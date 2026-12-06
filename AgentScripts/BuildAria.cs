using System;
using System.IO;
using AriaSymphony;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class BuildAria
{
    public static string Create()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode before building the scene.");
        const string art="Assets/Aria/Resources/Art/";
        const string scenePath="Assets/Scenes/AriaSymphony.unity";
        Directory.CreateDirectory("Assets/Aria/Materials");
        AssetDatabase.Refresh();
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if(font==null) throw new InvalidOperationException("TMP Essentials import must finish before creating the scene.");
        foreach(string name in new[]{"Jacket","Auto","Judgment","Assist","Encore"})
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(art+name+".png");
            importer.maxTextureSize=1024;
            importer.mipmapEnabled=false;
            importer.textureType=TextureImporterType.Default;
            importer.SaveAndReimport();
        }
        var audio=(AudioImporter)AssetImporter.GetAtPath("Assets/Aria/Resources/Audio/WithGloryIShallFall.mp3");
        var sample=audio.defaultSampleSettings;
        sample.loadType=AudioClipLoadType.DecompressOnLoad;
        sample.compressionFormat=AudioCompressionFormat.Vorbis;
        sample.quality=.85f;
        sample.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
        sample.preloadAudioData=true;
        audio.defaultSampleSettings=sample;
        audio.loadInBackground=false;
        audio.SaveAndReimport();

        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var sky=Material("OrbitalSky","Aria/OrbitalSky",AriaPalette.Space);
        sky.SetColor("_Deep",AriaPalette.Space);
        sky.SetColor("_Cloud",AriaPalette.Violet*.25f);
        sky.SetColor("_Signal",AriaPalette.Cyan*.12f);
        RenderSettings.skybox=sky;
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=AriaPalette.Violet*.19f;
        RenderSettings.fog=true;
        RenderSettings.fogColor=AriaPalette.Space;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=100;
        RenderSettings.fogEndDistance=290;

        var cameraObject=new GameObject("FlightCamera",typeof(Camera),typeof(AudioListener));
        cameraObject.tag="MainCamera";
        var camera=cameraObject.GetComponent<Camera>();
        camera.clearFlags=CameraClearFlags.Skybox;
        camera.backgroundColor=AriaPalette.Space;
        camera.nearClipPlane=.1f;
        camera.farClipPlane=400;
        camera.allowHDR=true;
        camera.fieldOfView=56;
        camera.transform.position=new Vector3(0,6.9f,-13.2f);
        camera.transform.LookAt(new Vector3(0,.4f,28));
        var cameraData=cameraObject.AddComponent<UniversalAdditionalCameraData>();
        cameraData.renderPostProcessing=true;
        cameraData.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        var light=new GameObject("WarmKey",typeof(Light)).GetComponent<Light>();
        light.type=LightType.Directional; light.intensity=1.8f; light.color=AriaPalette.Gold;
        light.transform.rotation=Quaternion.Euler(42,-32,0);
        var fill=new GameObject("CyanRim",typeof(Light)).GetComponent<Light>();
        fill.type=LightType.Point; fill.range=40; fill.intensity=14; fill.color=AriaPalette.Cyan;
        fill.transform.position=new Vector3(-5,4,-3);
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Aria/Materials/OrbitalVolume.asset");
        if(profile==null)
        {
            profile=ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile,"Assets/Aria/Materials/OrbitalVolume.asset");
            var bloom=profile.Add<Bloom>(true); bloom.intensity.Override(.10f); bloom.threshold.Override(1.4f); bloom.scatter.Override(.60f);
            var tone=profile.Add<Tonemapping>(true); tone.mode.Override(TonemappingMode.ACES);
            foreach(var component in profile.components) AssetDatabase.AddObjectToAsset(component,profile);
        }
        var volume=new GameObject("OrbitalColorGrade",typeof(Volume)).GetComponent<Volume>();
        volume.isGlobal=true; volume.sharedProfile=profile;

        var materials=new[]{
            Material("Runway","Aria/Runway",AriaPalette.Track),
            Material("Panel","Universal Render Pipeline/Unlit",AriaPalette.Panel),
            Material("CyanSignal","Aria/Signal",AriaPalette.Alpha(AriaPalette.Cyan*1.15f,1),true),
            Material("VioletSignal","Aria/Signal",AriaPalette.Alpha(AriaPalette.Violet*1.25f,1),true),
            Material("WhiteSignal","Aria/Signal",AriaPalette.Ink,true),
            Material("Starlight","Universal Render Pipeline/Unlit",AriaPalette.Ink*1.1f),
            Material("VioletPlanet","Aria/Planet",AriaPalette.Violet*.48f),
            Material("CeramicHull","Universal Render Pipeline/Lit",AriaPalette.Ink),
            Material("Canopy","Universal Render Pipeline/Lit",AriaPalette.Cyan*.4f),
            Material("IonParticles","Aria/Particle",Color.white),
            Material("PlanetAtmosphere","Aria/Atmosphere",AriaPalette.Alpha(AriaPalette.Cyan,.85f))
        };
        var world=new GameObject("OrbitalFlightWorld").AddComponent<FlightWorld>();
        Set(world,"flightCamera",camera); Set(world,"font",font);
        var worldSo=new SerializedObject(world); var matField=worldSo.FindProperty("materials"); matField.arraySize=materials.Length;
        for(int i=0;i<materials.Length;i++) matField.GetArrayElementAtIndex(i).objectReferenceValue=materials[i];
        worldSo.ApplyModifiedPropertiesWithoutUndo();
        var portraits=new[]{Load<Texture2D>(art+"Auto.png"),Load<Texture2D>(art+"Judgment.png"),Load<Texture2D>(art+"Assist.png"),Load<Texture2D>(art+"Encore.png")};
        var ui=new GameObject("FlightInterface",typeof(RectTransform)).AddComponent<FlightUI>();
        ui.Construct(camera,font,Load<Texture2D>(art+"Jacket.png"),portraits);
        new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
        var game=new GameObject("AriaSymphony").AddComponent<FlightGame>();
        Set(game,"song",Load<AudioClip>("Assets/Aria/Resources/Audio/WithGloryIShallFall.mp3"));
        Set(game,"normalChart",Load<TextAsset>("Assets/Aria/Resources/Charts/Normal.json"));
        Set(game,"hardChart",Load<TextAsset>("Assets/Aria/Resources/Charts/Hard.json"));
        Set(game,"world",world); Set(game,"ui",ui);
        EditorSceneManager.SaveScene(scene,scenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        PlayerSettings.productName="Aria Symphony";
        PlayerSettings.defaultScreenWidth=1600;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        AssetDatabase.SaveAssets();
        return "Created "+scenePath+" with four pilots, two charts, music, saved uGUI and visual effects.";
    }

    static T Load<T>(string path) where T:UnityEngine.Object
    {
        var asset=AssetDatabase.LoadAssetAtPath<T>(path);
        if(asset==null) throw new InvalidOperationException("Missing asset: "+path);
        return asset;
    }

    static void Set(UnityEngine.Object target,string field,UnityEngine.Object value)
    {
        var serialized=new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue=value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    static Material Material(string name,string shaderName,Color color,bool additive=false)
    {
        string path="Assets/Aria/Materials/"+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material==null)
        {
            var shader=Shader.Find(shaderName);
            if(shader==null) throw new InvalidOperationException("Missing shader: "+shaderName);
            material=new Material(shader){name=name};
            AssetDatabase.CreateAsset(material,path);
        }
        material.shader=Shader.Find(shaderName);
        if(material.HasProperty("_BaseColor")) material.SetColor("_BaseColor",color);
        if(material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness",.64f);
        if(material.HasProperty("_Cull")) material.SetFloat("_Cull",0);
        if(additive)
        {
            material.SetOverrideTag("RenderType","Transparent");
            material.renderQueue=3000;
        }
        EditorUtility.SetDirty(material);
        return material;
    }
}
