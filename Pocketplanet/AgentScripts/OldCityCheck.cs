using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using Buildings;
using Saving;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Opens a copy of a saved city, Temp/plotsave/original.json or a changed one, hard.json, and writes what stands there to a report next to it.
public static class OldCityCheck
{
	sealed class Host : MonoBehaviour { }

	public static string Changed() => Run("hard");
	public static string Untouched() => Run("original");
	public static string Stations() => Run("stations");
	public static string LandmarksA() => Run("landmarks-a");
	public static string LandmarksB() => Run("landmarks-b");

	/// <summary>Always run this last. Until scripts compile again, everything played in the editor would use the copied city.</summary>
	public static string Forget()
	{
		SaveLocation.Trial = null;
		return "back to the usual file";
	}

	static string Run(string city)
	{
		var log = new StringBuilder();
		void Say(string text) { log.AppendLine(text); File.WriteAllText($"Temp/plotsave/report-{city}.txt", log.ToString()); }
		File.Delete("Temp/plotsave/city.json.old");
		File.Copy($"Temp/plotsave/{city}.json", "Temp/plotsave/city.json", true);
		SaveLocation.Trial = new CityFile("Temp/plotsave/city.json");
		Application.logMessageReceived += (text, trace, kind) =>
		{
			if (kind is LogType.Error or LogType.Exception)
				Say($"{kind}: {text} {string.Join(" | ", trace.Split('\n').Take(3))}");
		};
		var host = new GameObject("Old city").AddComponent<Host>();
		Object.DontDestroyOnLoad(host.gameObject);
		host.StartCoroutine(Open(Say, city));
		return "started";
	}

	static IEnumerator Open(Action<string> say, string city)
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		yield return new WaitForSecondsRealtime(6f);
		say("scenes " + SceneManager.sceneCount + " time " + Time.timeSinceLevelLoad + " points " + GameHandler.Instance.gamePoints);
		foreach (var building in Object.FindObjectsByType<Building>().OrderBy(b => b.name))
		{
			string rooms = string.Join(" ", ((IEnumerable)Hidden(building, "InteriorRooms")).Cast<InteriorRoom>().Select(room => room.Level));
			string extra = building is Building_Normal_Service_Store ? " type " + Hidden(building, "DisplayName") : "";
			say($"{building.name}{extra} rooms {rooms} health {building.Health}/{building.MaxHealth} people {building.Inhabitants.Count}/{building.MaxInhabitants} work {Hidden(building, "IsUnderWork")} front {building.GetComponentInChildren<SpriteRenderer>().sprite.name}");
		}
		say("done");
		yield return new WaitForEndOfFrame();
		ScreenCapture.CaptureScreenshot($"Temp/plots-oldcity-{city}.png");
	}

	static object Hidden(object on, string name) => on.GetType().GetProperty(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).GetValue(on);
}
