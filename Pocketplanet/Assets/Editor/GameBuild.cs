using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

/// <summary>The game's builds. tools/build runs them in a copy of the project, so the open editor stays free.</summary>
public static class GameBuild
{
	const string Bash = "C:/Program Files/Git/bin/bash.exe";

	[MenuItem("Pocket Planet/Build/Android")]
	static void StartAndroid() => StartScript("");

	[MenuItem("Pocket Planet/Build/Android Dev")]
	static void StartAndroidDev() => StartScript("dev");

	static void StartScript(string kind) => Process.Start(new ProcessStartInfo(Bash,
		$"-lc \"tools/build {kind}; read -p 'Press Enter to close'\"")
	{
		WorkingDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "../..")),
		UseShellExecute = true
	});

	/// <summary>For -executeMethod: exits with 1 if the build failed.</summary>
	public static void BuildAndroid() => Finish(Build("Android", BuildOptions.None));

	/// <summary>For -executeMethod: with the profiler, the debug menu and the error console.</summary>
	public static void BuildAndroidDev() => Finish(Build("Android Dev", BuildOptions.Development));

	static void Finish(bool succeeded) => EditorApplication.Exit(succeeded ? 0 : 1);

	static bool Build(string name, BuildOptions options)
	{
		string path = $"Builds/{name}.apk";
		var summary = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
			locationPathName = path,
			target = BuildTarget.Android,
			targetGroup = BuildTargetGroup.Android,
			options = options
		}).summary;
		bool succeeded = summary.result == BuildResult.Succeeded;
		Debug.Log($"Build {name}: {summary.result}, v{Application.version}, {(succeeded ? new FileInfo(path).Length >> 20 : 0)} MB, " +
			$"{summary.totalTime.TotalSeconds:0} s, {summary.totalErrors} errors");
		return succeeded;
	}
}
