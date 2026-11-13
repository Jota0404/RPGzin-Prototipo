using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using UnityEngine;
namespace RPGzin.Editor
{
    public static class BuildGame
    {
        public static void Both() { Mac(); Windows(); }
        [MenuItem("RPGzin/Gerar Windows x64")]
        public static void Windows() => Build(BuildTarget.StandaloneWindows64,"Builds/Windows/RPGzin.exe");
        [MenuItem("RPGzin/Gerar Mac")]
        public static void Mac() => Build(BuildTarget.StandaloneOSX,"Builds/Mac/RPGzin.app");
        static void Build(BuildTarget target,string path)
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target)) throw new Exception("Instale o módulo "+target+" no Unity Hub para este editor.");
            PlayerSettings.bundleVersion="0.2.2";
            PlayerSettings.runInBackground=true;
            PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow=true;
            PlayerSettings.defaultScreenWidth=1080; PlayerSettings.defaultScreenHeight=700;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/SampleScene.unity"},locationPathName=path,target=target,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded || (target==BuildTarget.StandaloneWindows64 && !File.Exists(path))) throw new Exception("Build falhou: "+report.summary.result);
            Debug.Log("RPGzin build concluída: "+path);
        }
    }
}
