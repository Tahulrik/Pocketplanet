using System.Threading.Tasks;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

public static class InteriorDamageCheck
{
	public static async Task<string> Visitors()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		var home = Object.Instantiate(GameHandler.Instance.SmallHouses[0]).GetComponent<Building_Normal_Residence>();
		var shop = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_Barber")).GetComponent<Building_Normal_Service>();
		await Awaitable.WaitForSecondsAsync(1f);
		var person = home.Inhabitants[0].GetComponent<Citizen_Civilian>();
		person.CurrentAction?.StopAction();
		int before = person.mood.Happiness;
		shop.TakeDamage(shop.MaxHealth * .8f);
		int outside = person.mood.Happiness;
		person.transform.position = shop.transform.position;
		person.CurrentAction = new BuyFromStore(person, shop);
		for (int i = 0; i < 60 && !person.inBuilding; i++)
			await Awaitable.NextFrameAsync();
		int inside = person.mood.Happiness;
		home.TakeDamage(home.MaxHealth * .5f);
		int both = person.mood.Happiness;
		person.CurrentAction.StopAction();
		int after = person.mood.Happiness;
		bool passed = outside == before && inside == before - 10 && both == inside && after == before - 5;
		return $"{(passed ? "PASS" : "FAIL")} before {before}, outside {outside}, inside {inside}, both {both}, left {after}";
	}

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		foreach (var path in new[] { "SmallHouses/Building_Small_001", "Special/Building_Normal_Store_Donut", "Special/Special_Building_Missile_Silo" })
		{
			var building = Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path)).GetComponent<Building>();
			await Awaitable.WaitForSecondsAsync(.6f);
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			string name = path.Substring(path.IndexOf('/') + 1);
			foreach (float left in new[] { .6f, .2f })
			{
				while (building.Health > building.MaxHealth * left)
					building.TakeDamage(3);
				if (!HouseInterior.Open(building))
					return "Could not open " + name;
				await Awaitable.WaitForSecondsAsync(1f);
				ScreenCapture.CaptureScreenshot($"Temp/damage-{name}-{left * 100:0}.png");
				await Awaitable.WaitForSecondsAsync(.3f);
				Object.Destroy(Object.FindAnyObjectByType<HouseInterior>().gameObject);
				await Awaitable.WaitForSecondsAsync(.3f);
			}
			building.Kill();
			await Awaitable.WaitForSecondsAsync(.3f);
		}
		return "Captured";
	}
}
