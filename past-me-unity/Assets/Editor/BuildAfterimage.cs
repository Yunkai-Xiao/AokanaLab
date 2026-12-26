using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using System.IO;

public static class BuildAfterimage {
    [MenuItem("Afterimage/Build Windows")]
    public static void Windows(){
        const string path="Assets/Vault.unity";
        if(!File.Exists(path)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var station=new GameObject("Vault",typeof(Camera),typeof(AudioListener),typeof(VaultTable));
            station.tag="MainCamera";
            if(!EditorSceneManager.SaveScene(scene,path))throw new IOException(path);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        PlayerSettings.companyName="Afterimage";
        PlayerSettings.productName="上一局的我";
        PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=810;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Builds/Unity");
        var result=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/Unity/Afterimage.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception(result.summary.result.ToString());
        Debug.Log("AFTERIMAGE BUILD OK");
    }
}
