using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
namespace RPGzin.Editor
{
    // Builds internas em pasta separada, sem sobrescrever as prévias publicadas.
    public static class VisualBuild
    {
        [MenuItem("RPGzin/Gerar builds internas visuais")]
        public static void Both()
        {
            Build(BuildTarget.StandaloneOSX,"Builds/Visual-Interna/Mac/RPGzin.app");
            Build(BuildTarget.StandaloneWindows64,"Builds/Visual-Interna/Windows/RPGzin.exe");
        }
        static void Build(BuildTarget target,string path)
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target)) throw new Exception("Módulo ausente: "+target);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/SampleScene.unity"},locationPathName=path,target=target,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Build interna falhou: "+report.summary.result);
            UnityEngine.Debug.Log("Build interna visual concluída: "+path);
        }
    }
}
