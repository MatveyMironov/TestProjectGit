using UnityEditor;

public class BuildController
{
    public readonly static string ProjectName = "TestProject";

    [MenuItem("Build/Windows")]
    public static void BuildForWindows64()
    {
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, $"Builds/Windows/{ProjectName}.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
    }

    [MenuItem("Build/Linux")]
    public static void BuildForLinux64()
    {
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, $"Builds/Linux/{ProjectName}.exe", BuildTarget.StandaloneLinux64, BuildOptions.None);
    }

    [MenuItem("Build/MacOS")]
    public static void BuildForMacOS()
    {
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, $"Builds/MacOS/{ProjectName}.exe", BuildTarget.StandaloneOSX, BuildOptions.None);
    }

    [MenuItem("Build/Android")]
    public static void BuildForAndroid()
    {
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, $"Builds/Android/{ProjectName}.exe", BuildTarget.Android, BuildOptions.None);
    }

    [MenuItem("Build/WebGL")]
    public static void BuildForWebGL()
    {
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, $"Builds/WebGL/{ProjectName}.exe", BuildTarget.WebGL, BuildOptions.None);
    }

    [MenuItem("Build/Build All")]
    public static void BuildAll()
    {
        BuildForWindows64();
        //BuildForLinux64();
        //BuildForMacOS();
        //BuildForAndroid();
        BuildForWebGL();
    }
}
