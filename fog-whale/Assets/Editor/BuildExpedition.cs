using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildExpedition
{
    [MenuItem("Fog Whale/Build Windows Player")]
    public static void Windows()
    {
        WhaleChecks.Run();
        Debug.Log("WHALE RULES PASSED");
        const string path="Assets/Scenes/FieldStation.unity";
        if(!File.Exists(path)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var station=new GameObject("闻潮号 · Field station",typeof(Camera),typeof(AudioListener),typeof(ExpeditionAudio),typeof(WhaleExpedition));
            var camera=station.GetComponent<Camera>(); camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.075f,.12f,.13f);camera.orthographic=true;
            EditorSceneManager.SaveScene(scene,path);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        PlayerSettings.companyName="Sounding House"; PlayerSettings.productName="雾海听鲸";
        PlayerSettings.bundleVersion="1.0";PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed; PlayerSettings.resizableWindow=true;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11});
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Windows/FogWhale.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception(report.summary.result.ToString());
        Debug.Log("WHALE BUILD OK");
    }
}
