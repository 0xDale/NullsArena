using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Сборка игры одной кнопкой (лаба 17).
// В Unity: меню Build -> Windows.
// Из командной строки:
//   Unity.exe -batchmode -quit -projectPath <папка проекта> -executeMethod BuildScript.BuildWindows
public static class BuildScript
{
    private const string OutputPath = "../Build/NullsArena.exe"; // папка Build рядом с проектом

    [MenuItem("Build/Windows")]
    public static void BuildWindows()
    {
        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = new[]
        {
            "Assets/_Project/Scenes/MainMenu.unity", // первая сцена — главное меню
            "Assets/_Project/Scenes/Arena.unity",
        };
        options.locationPathName = OutputPath;
        options.target = BuildTarget.StandaloneWindows64;
        options.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        // Итог сборки: успех, размер, время, предупреждения.
        Debug.Log("BUILD " + summary.result +
                  " | size: " + (summary.totalSize / (1024 * 1024)) + " MB" +
                  " | time: " + summary.totalTime.TotalSeconds.ToString("0") + " s" +
                  " | warnings: " + summary.totalWarnings + " | errors: " + summary.totalErrors);
    }
}
