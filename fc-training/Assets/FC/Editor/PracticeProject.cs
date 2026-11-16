using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FC.UnityClient.Editor
{
    // Materialize the renderer with the defaults of the pinned URP package on first import.
    [InitializeOnLoad]
    internal static class PracticeProject
    {
        private const string Folder = "Assets/FC/Rendering";
        private const string PipelinePath = Folder + "/CoastalURP.asset";
        private const string RendererPath = Folder + "/CoastalRenderer.asset";

        static PracticeProject() { EditorApplication.delayCall += ConfigureRendering; }

        [MenuItem("FC/Build Windows playtest")]
        public static void BuildWindows()
        {
            ConfigureRendering();
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Builds/Windows-Unity/Player"));
            Directory.CreateDirectory(directory);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/FC/Scenes/CoastalPractice.unity" },
                locationPathName = Path.Combine(directory, "CoastalFlight.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.StrictMode
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"CoastalFlight Windows build {report.summary.result} ({report.summary.totalErrors} errors).");
            Debug.Log($"Built Windows playtest at {report.summary.outputPath}");
        }

        [MenuItem("FC/Configure practice renderer")]
        private static void ConfigureRendering()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (!pipeline)
            {
                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/FC", "Rendering");
                var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
                if (!renderer)
                {
                    renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(renderer, RendererPath);
                    ResourceReloader.ReloadAllNullIn(renderer, UniversalRenderPipelineAsset.packagePath);
                    EditorUtility.SetDirty(renderer);
                }
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.msaaSampleCount = 4;
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }
            if (GraphicsSettings.defaultRenderPipeline != pipeline) GraphicsSettings.defaultRenderPipeline = pipeline;
            AssetDatabase.SaveAssets();
        }
    }
}
