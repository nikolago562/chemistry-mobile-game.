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

    /// <summary>Release APK for phone testing (IL2CPP, ARM64; Player Settings decide the rest).</summary>
    public static void RunAndroid()
    {
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/MainLab.unity" },
            "Builds/Android/ChemistryLab.apk", BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.totalErrors + " errors.");
        Debug.Log("LAB_ANDROID_BUILD_PASSED " + (report.summary.totalSize / 1048576f).ToString("0.0") + " MB in " + report.summary.totalTime);
    }
}
