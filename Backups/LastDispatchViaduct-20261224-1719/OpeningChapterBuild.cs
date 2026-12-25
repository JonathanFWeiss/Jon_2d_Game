#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class OpeningChapterBuild
{
    [MenuItem("Tools/Opening Chapter/Build Windows QA Copy")]
    private static void BuildWindows()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play Mode before building.");
            return;
        }
        var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
        if (scenes.Length == 0 || Path.GetFileNameWithoutExtension(scenes[0]) != "MainMenu")
        {
            Debug.LogError("Expected MainMenu as the first enabled scene.");
            return;
        }

        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds"));
        string output = Path.Combine(root, "BreakfastWar-Opening-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        if (Directory.Exists(output))
        {
            Debug.LogError("Refusing to overwrite an existing QA build.");
            return;
        }
        Directory.CreateDirectory(output);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(output, "BreakfastWar.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log($"OPENING QA BUILD PASSED: {report.summary.totalSize / 1048576f:F1} MiB at {options.locationPathName}");
        else
            Debug.LogError($"OPENING QA BUILD FAILED: {report.summary.result}, {report.summary.totalErrors} errors. Output: {output}");
    }
}
#endif