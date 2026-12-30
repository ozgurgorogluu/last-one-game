#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastOne.Editor
{
    public static class LastOneWebGLBuild
    {
        private const string ScenePath = "Assets/LastOne/Scenes/LastOneArena.unity";
        private const string OutputPath = "Build/WebGL";

        public static void Build()
        {
            LastOneArenaSceneCreator.BuildArenaScene();

            if (!File.Exists(ScenePath))
                throw new FileNotFoundException("Arena scene generation failed.", ScenePath);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(OutputPath);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("LAST ONE WebGL build failed: " + report.summary.result +
                                    " (" + report.summary.totalErrors + " errors).");

            Debug.Log("LAST ONE WebGL build completed: " + OutputPath +
                      " | size: " + report.summary.totalSize + " bytes");
        }
    }
}
#endif
