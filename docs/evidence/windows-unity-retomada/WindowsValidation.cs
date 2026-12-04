using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPGzin.Editor
{
    public static class WindowsValidation
    {
        const string ScenePath = "Assets/Scenes/E1Laboratorio.unity";
        const string PlayerPath = "Builds/WindowsLab/RPGzinE1.exe";

        [InitializeOnLoadMethod]
        static void ObservePlayMode()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                var scene = SceneManager.GetActiveScene();
                if (scene.path == ScenePath)
                    Debug.Log($"VALIDACAO Play Mode={state} cena={scene.path}");
            };
        }

        public static void BuildLaboratory()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            if (!scene.IsValid() || scene.path != ScenePath)
                throw new InvalidOperationException("Cena de laboratório indisponível.");

            bool supported = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,
                BuildTarget.StandaloneWindows64);
            Debug.Log($"VALIDACAO Unity={Application.unityVersion} cena={scene.path} Windows64={supported}");
            if (!supported)
                throw new InvalidOperationException("Windows Build Support indisponível.");

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            Directory.CreateDirectory(Path.GetDirectoryName(PlayerPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = PlayerPath,
                target = BuildTarget.StandaloneWindows64
            });
            var summary = report.summary;
            Debug.Log($"VALIDACAO build={summary.result} plataforma={summary.platform} " +
                $"erros={summary.totalErrors} avisos={summary.totalWarnings} destino={PlayerPath}");
            if (summary.result != BuildResult.Succeeded || !File.Exists(PlayerPath))
                throw new InvalidOperationException("Build do laboratório falhou.");
        }

        public static void PlayLaboratory()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var gameView = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
            gameView.maximized = true;
            gameView.Focus();
            Debug.Log($"VALIDACAO Play Mode solicitado para {ScenePath}");
            EditorApplication.EnterPlaymode();
        }

        public static void BuildAndPlayLaboratory()
        {
            try
            {
                BuildLaboratory();
            }
            finally
            {
                EditorApplication.delayCall += PlayLaboratory;
            }
        }
    }
}
