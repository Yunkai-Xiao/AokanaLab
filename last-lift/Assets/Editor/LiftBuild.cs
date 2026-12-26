using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
public class LiftBuild {
    [MenuItem("Last Lift/Build Windows")]
    public static void Windows(){
        var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/InputManager.asset")[0]);
        var axes=so.FindProperty("m_Axes");
        for(int j=1;j<=8;j++)for(int i=0;i<2;i++){
            string name=(i==0?"LiftX":"LiftZ")+j;
            bool found=false;
            for(int a=0;a<axes.arraySize;a++)if(axes.GetArrayElementAtIndex(a).FindPropertyRelative("m_Name").stringValue==name)found=true;
            if(found)continue;
            int idx=axes.arraySize++;
            var axis=axes.GetArrayElementAtIndex(idx);
            axis.FindPropertyRelative("m_Name").stringValue=name;
            axis.FindPropertyRelative("type").intValue=2;
            axis.FindPropertyRelative("axis").intValue=i;
            axis.FindPropertyRelative("joyNum").intValue=j;
            axis.FindPropertyRelative("sensitivity").floatValue=1;
            axis.FindPropertyRelative("dead").floatValue=.15f;
            axis.FindPropertyRelative("invert").boolValue=false;
        }
        so.ApplyModifiedProperties();
        const string scenePath="Assets/Lobby.unity";
        if(!File.Exists(scenePath)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var obj=new GameObject("Last lift",typeof(Camera),typeof(AudioListener),typeof(LastLiftGame));
            obj.tag="MainCamera";
            EditorSceneManager.SaveScene(scene,scenePath);
        }
        PlayerSettings.companyName="Afterimage";PlayerSettings.productName="最后一班电梯";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenHeight=810;PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11});
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        AssetDatabase.SaveAssets();Directory.CreateDirectory("Builds/SeatLift");
        var result=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"Builds/SeatLift/LastLift.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception(result.summary.result.ToString());
        Debug.Log("LAST LIFT BUILD OK");
    }
}
