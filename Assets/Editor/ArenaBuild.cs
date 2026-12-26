using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ArenaBuild
{
    [MenuItem("Tools/Arena Build/Build Windows x64")]
    public static void BuildWindows()
    {
        string outDir = "Build";
        Directory.CreateDirectory(outDir);
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/_Project/Scenes/MainMenu.unity",
                "Assets/_Project/Scenes/Arena_02.unity",
            },
            locationPathName = outDir + "/ArenaSurvival.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("ARENA_BUILD_RESULT: " + report.summary.result
            + " errors=" + report.summary.totalErrors
            + " warnings=" + report.summary.totalWarnings
            + " size=" + report.summary.totalSize);
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
