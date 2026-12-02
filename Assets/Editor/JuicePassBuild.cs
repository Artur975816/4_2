using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class JuicePassBuild
{
    [MenuItem("Tools/Moon Garden/Build Juice Pass APK")]
    public static void BuildApk() => Build(BuildOptions.None, "MossAndMoon-JuicePass.apk");

    [MenuItem("Tools/Moon Garden/Build Juice Pass Profiler APK")]
    public static void BuildProfilerApk() =>
        Build(BuildOptions.Development | BuildOptions.ConnectWithProfiler, "MossAndMoon-JuicePass-Profiler.apk");

    static void Build(BuildOptions flags, string fileName)
    {
        var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/JuiceHitFlash.shadergraph");
        if (shader == null || ShaderUtil.ShaderHasError(shader))
            throw new BuildFailedException("Juice Hit Flash Shader Graph is missing or has a compile error.");

        Directory.CreateDirectory("Builds");
        bool oldBundle = EditorUserBuildSettings.buildAppBundle;
        bool oldExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = Path.Combine("Builds", fileName),
                target = BuildTarget.Android,
                options = flags
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Android build {report.summary.result}: {report.summary.totalErrors} errors.");
            Debug.Log($"Juice Pass APK built: {report.summary.outputPath}");
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = oldBundle;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = oldExport;
        }
    }
}
