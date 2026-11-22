using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
namespace FirstCheque.Editor
{
    public static class BuildGame
    {
        [MenuItem("First Cheque/Build Old Street for Windows")]
        public static void Windows()
        {
            OwnerEconomyChecks.Run();
            // Every model is built at runtime. A serialized reference keeps the player shader in the build.
            const string enamelPath="Assets/Resources/Enamel.mat";
            if(!File.Exists(enamelPath))
                AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")),enamelPath);
            const string scenePath="Assets/Scenes/OldStreet.unity";
            if(!File.Exists(scenePath)){
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var rig=new GameObject("Old Street",typeof(Camera),typeof(AudioListener),typeof(FloorGame));
                rig.tag="MainCamera";
                EditorSceneManager.SaveScene(scene,scenePath);
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
            PlayerSettings.companyName="AokanaLab"; PlayerSettings.productName="第一张支票";
            PlayerSettings.bundleVersion="0.4.0";PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=810;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11});
            const string player="Builds/Windows/FirstCheque.exe"; Directory.CreateDirectory(Path.GetDirectoryName(player));
            AssetDatabase.SaveAssets();
            var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,player,BuildTarget.StandaloneWindows64,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
            Debug.Log("OLD STREET BUILD OK "+ report.summary.totalSize);
        }
    }
}

