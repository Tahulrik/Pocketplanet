using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;

// The open editor keeps the project settings it started with and would write an old version back over a new one.
// Takes over the version that tools/release wrote into the file.
public static class SyncVersion
{
    const string Settings = "ProjectSettings/ProjectSettings.asset";

    public static string Run()
    {
        string text = File.ReadAllText(Settings);
        PlayerSettings.bundleVersion = Read(text, "bundleVersion");
        PlayerSettings.Android.bundleVersionCode = int.Parse(Read(text, "AndroidBundleVersionCode"));
        return $"{PlayerSettings.bundleVersion} ({PlayerSettings.Android.bundleVersionCode})";
    }

    static string Read(string text, string field) => Regex.Match(text, $@"^  {field}: (\S+)", RegexOptions.Multiline).Groups[1].Value;
}
