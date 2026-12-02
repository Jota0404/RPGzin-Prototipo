using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

public static class E0UiProbeBuild
{
    public static void Mac()
    {
        const string scenePath = "Assets/UiProbe/Probe.unity";
        const string outputPath = "Builds/UiProbe/E0UiProbe.app";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var camera = new GameObject("Câmera", typeof(Camera)).GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.08f, 0.10f, 0.14f);
        var panel = ScriptableObject.CreateInstance<PanelSettings>();
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/UiProbe/ProbeTheme.tss");
        if (panel.themeStyleSheet == null) throw new InvalidOperationException("Tema do UI Toolkit ausente.");
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(960, 680);
        panel.match = 0.5f;
        AssetDatabase.CreateAsset(panel, "Assets/UiProbe/ProbePanel.asset");
        var probe = new GameObject("Comparativo", typeof(E0UiProbe)).GetComponent<E0UiProbe>();
        var properties = new SerializedObject(probe);
        properties.FindProperty("panelSettings").objectReferenceValue = panel;
        properties.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(scene, scenePath);

        PlayerSettings.productName = "RPGzin E0 UI";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "org.rpgzin.e0uiprobe");
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 960;
        PlayerSettings.defaultScreenHeight = 680;
        PlayerSettings.resizableWindow = true;
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = outputPath,
            target = BuildTarget.StandaloneOSX
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Build do comparativo: {report.summary.result}");
    }
}
