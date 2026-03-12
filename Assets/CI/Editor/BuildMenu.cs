using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class BuildMenu
{
    // Path for the Server Build
    [MenuItem("Build/Build Server")]
    public static void PerformServerBuild()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        // Add your specific scenes here
        buildPlayerOptions.scenes = BuildCommand.GetEnabledScenes(); //new[] { "Assets/Scenes/MainScene.unity" };
        buildPlayerOptions.locationPathName = "Builds/Server/ServerBuild.exe";
        buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
        
        // Enable Server Build subtarget
        buildPlayerOptions.subtarget = (int)StandaloneBuildSubtarget.Server;
        buildPlayerOptions.options = BuildOptions.None;

        ExecuteBuild(buildPlayerOptions, "Server");
    }

    // Path for the Client Build
    [MenuItem("Build/Build Client")]
    public static void PerformClientBuild()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = BuildCommand.GetEnabledScenes(); //new[] { "Assets/Scenes/MainScene.unity" };
        buildPlayerOptions.locationPathName = "Builds/Client/ClientBuild.exe";
        buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
        
        // Use Player subtarget for the client
        buildPlayerOptions.subtarget = (int)StandaloneBuildSubtarget.Player;
        buildPlayerOptions.options = BuildOptions.None;

        ExecuteBuild(buildPlayerOptions, "Client");
    }

    private static void ExecuteBuild(BuildPlayerOptions options, string type)
    {
        Debug.Log($"Starting {type} Build...");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"{type} Build Succeeded: " + (summary.totalSize / 1024 / 1024) + " MB");
        }

        if (summary.result == BuildResult.Failed)
        {
            Debug.LogError($"{type} Build Failed!");
        }
    }
}