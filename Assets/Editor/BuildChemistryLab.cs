using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildChemistryLab
{
    public static void Run()
    {
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/MainLab.unity" },
            "Builds/ChemistryLab/ChemistryLab.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Windows build failed.");
        Debug.Log("LAB_WINDOWS_BUILD_PASSED");
    }

    /// <summary>Release APK (IL2CPP, ARM64; Player Settings decide the rest). No developer tools.</summary>
    public static void RunAndroid() => Android("Builds/Android/ChemistryLab.apk");

    /// <summary>Release APK with the developer restart button (CHEMLAB_DEV). Never publish this one.</summary>
    public static void RunAndroidDev() => Android("Builds/Android/ChemistryLab-dev.apk", "CHEMLAB_DEV");

    private static void Android(string path, params string[] defines)
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/MainLab.unity" }, locationPathName = path, target = BuildTarget.Android,
            options = BuildOptions.None, extraScriptingDefines = defines,
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.totalErrors + " errors.");
        Debug.Log("LAB_ANDROID_BUILD_PASSED " + (report.summary.totalSize / 1048576f).ToString("0.0") + " MB in " + report.summary.totalTime);
    }
}
