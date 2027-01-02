using System.Linq;
using System.Threading.Tasks;
using Buildings;
using UnityEngine;

// Measures in Play Mode how much an occupied building moves before, while and after it is selected.
public static class StillSelectionCheck
{
	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "skipped: not playing";
		var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
		await Awaitable.WaitForSecondsAsync(3f);
		var building = Object.FindObjectsByType<Building>().First(one => one.GetComponent("BuildingLife") != null && WorldPicker.IsPickable(one.gameObject));
		var guest = new GameObject("Guest");
		building.PeopleInside.Add(guest);
		await Awaitable.WaitForSecondsAsync(2f);
		float before = await Movement(building);
		selection.Select(building.gameObject);
		await Awaitable.WaitForSecondsAsync(.5f);
		float during = await Movement(building);
		ScreenCapture.CaptureScreenshot("Temp/still-selected.png");
		await Awaitable.WaitForSecondsAsync(.3f);
		selection.Clear();
		await Awaitable.WaitForSecondsAsync(2f);
		float after = await Movement(building);
		building.PeopleInside.Remove(guest);
		Object.Destroy(guest);
		return $"{building.name}: before {before:0.0000}, selected {during:0.0000}, after {after:0.0000}";
	}

	static async Task<float> Movement(Building building)
	{
		var graphics = building.transform.Find("Graphics");
		float low = float.MaxValue, high = float.MinValue;
		for (float end = Time.time + 3f; Time.time < end;)
		{
			await Awaitable.NextFrameAsync();
			low = Mathf.Min(low, graphics.localScale.y);
			high = Mathf.Max(high, graphics.localScale.y);
		}
		return high - low;
	}
}
