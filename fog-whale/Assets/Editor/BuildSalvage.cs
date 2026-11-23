using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildSalvage
{
    [MenuItem("Fog Whale/Build One More Haul for Windows")]
    public static void Windows()
    {
        SalvageChecks.Run();
        PortJobChecks.Run();
        WreckDiveChecks.Run();
        ReefTowChecks.Run();
        const string scenePath="Assets/Scenes/SalvageHarbor.unity";
        if (!File.Exists(scenePath))
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var station=new GameObject("Salvage skipper",typeof(Camera),typeof(AudioListener),typeof(SalvageTable));
            station.tag="MainCamera";
            var cam=station.GetComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.06f,.14f,.17f);
            EditorSceneManager.SaveScene(scene,scenePath);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        PlayerSettings.companyName="Sounding House";PlayerSettings.productName="再捞一件";
        PlayerSettings.defaultScreenHeight=720;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.resizableWindow=true;
        PlayerSettings.bundleVersion="1.1";PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11});
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Salvage/OneMoreHaul.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception(report.summary.result.ToString());
        Debug.Log("SALVAGE BUILD OK");
    }
}
