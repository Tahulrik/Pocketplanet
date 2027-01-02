using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

// Opens the Build drawer in Play Mode and goes through its filters. Pictures go to Temp/build-icons-*.png.
public static class BuildIconsCheck
{
	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "skipped: not playing";
		await Awaitable.WaitForSecondsAsync(2f);
		var trigger = System.Linq.Enumerable.First(Object.FindObjectsByType<TriggerButtonSetup>(), one => one.name == "BuildingMenu");
		if (!trigger.Panel.GetComponent<Animator>().GetBool("Trigger"))
			trigger.GetComponent<Button>().onClick.Invoke();
		await Awaitable.WaitForSecondsAsync(1.5f);
		foreach (Transform filter in GameObject.Find("Filters").transform)
		{
			if (!filter.gameObject.activeSelf || !filter.TryGetComponent<Button>(out var button))
				continue;
			button.onClick.Invoke();
			await Awaitable.WaitForSecondsAsync(.6f);
			await Picture(filter.name);
			var tray = trigger.Panel.GetComponentInChildren<ScrollRect>();
			if (tray.content.rect.width <= tray.viewport.rect.width + 1f)
				continue;
			tray.horizontalNormalizedPosition = 1f;
			await Awaitable.WaitForSecondsAsync(.4f);
			await Picture(filter.name + "-end");
		}
		return "done";
	}

	static async Task Picture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/build-icons-{name}.png");
		await Awaitable.WaitForSecondsAsync(.2f);
	}
}
