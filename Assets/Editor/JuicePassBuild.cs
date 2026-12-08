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

    [MenuItem("Tools/Moon Garden/Build Release Sprint packages")]
    public static void BuildReleaseSprint()
    {
        string key = System.Environment.GetEnvironmentVariable("MOON_RELEASE_KEYSTORE");
        string password = System.Environment.GetEnvironmentVariable("MOON_RELEASE_PASSWORD");
        if (!File.Exists(key) || string.IsNullOrEmpty(password))
            throw new BuildFailedException("Set MOON_RELEASE_KEYSTORE and MOON_RELEASE_PASSWORD in the editor process.");
        bool custom = PlayerSettings.Android.useCustomKeystore;
        string previousKey = PlayerSettings.Android.keystoreName;
        string previousAlias = PlayerSettings.Android.keyaliasName;
        string previousPassword = PlayerSettings.Android.keystorePass;
        string previousKeyPassword = PlayerSettings.Android.keyaliasPass;
        bool reportDependencies = PlayerSettings.Android.reportGooglePlayAppDependencies;
        try
        {
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = key;
            PlayerSettings.Android.keyaliasName = "moss-moon-release";
            PlayerSettings.Android.keystorePass = password;
            PlayerSettings.Android.keyaliasPass = password;
            PlayerSettings.Android.reportGooglePlayAppDependencies = false;
            if (System.Environment.GetCommandLineArgs().Contains("-releaseBundleOnly"))
            {
                Build(BuildOptions.None, $"MossAndMoon-ReleaseSprint-{PlayerSettings.bundleVersion}.aab", true);
                return;
            }
            Build(BuildOptions.None, "MossAndMoon-ReleaseSprint.aab", true);
            Build(BuildOptions.None, "MossAndMoon-ReleaseSprint.apk");
            Build(BuildOptions.Development | BuildOptions.ConnectWithProfiler, "MossAndMoon-ReleaseSprint-Profiler.apk");
        }
        finally
        {
            PlayerSettings.Android.useCustomKeystore = custom;
            PlayerSettings.Android.keystoreName = previousKey;
            PlayerSettings.Android.keyaliasName = previousAlias;
            PlayerSettings.Android.keystorePass = previousPassword;
            PlayerSettings.Android.keyaliasPass = previousKeyPassword;
            PlayerSettings.Android.reportGooglePlayAppDependencies = reportDependencies;
            AssetDatabase.SaveAssets();
        }
    }

    static void Build(BuildOptions flags, string fileName, bool appBundle = false)
    {
        var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/JuiceHitFlash.shadergraph");
        if (shader == null || ShaderUtil.ShaderHasError(shader))
            throw new BuildFailedException("Juice Hit Flash Shader Graph is missing or has a compile error.");

        Directory.CreateDirectory("Builds");
        bool oldBundle = EditorUserBuildSettings.buildAppBundle;
        bool oldExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        try
        {
            EditorUserBuildSettings.buildAppBundle = appBundle;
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
