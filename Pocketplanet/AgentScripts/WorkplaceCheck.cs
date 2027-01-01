using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class WorkplaceCheck
{
    static void Complete(Building_PublicService_MissileSilo silo)
    {
        const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
        var work = silo.GetType().GetProperty("Work", any).GetValue(silo);
        work.GetType().GetMethod("Resume", any).Invoke(work, new object[] { 1f });
    }

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		var home = Object.Instantiate(GameHandler.Instance.SmallHouses[0]).GetComponent<Building_Normal_Residence>();
		await Awaitable.WaitForSecondsAsync(.6f);
		var customer = home.Inhabitants.First().GetComponent<Citizen_Civilian>();
		GameHandler.Instance.AddGamePoints(80);
		var prefabs = Resources.LoadAll<GameObject>("Buildings/Special")
			.Concat(Resources.LoadAll<GameObject>("Buildings/Utilities")).ToList();
		foreach (var prefab in prefabs.OrderByDescending(p => p.GetComponent<Building_PublicService_MissileSilo>() != null))
		{
			var building = Object.Instantiate(prefab).GetComponent<Building>();
			await Awaitable.WaitForSecondsAsync(.3f);
			Check(building.IsOperational, "Operational " + prefab.name);
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			var service = building as Building_Normal_Service;
			if (service != null)
			{
				customer.CurrentAction?.StopAction();
				customer.transform.position = building.transform.position;
				customer.CurrentAction = new BuyFromStore(customer, service);
				await Awaitable.NextFrameAsync();
				await Awaitable.NextFrameAsync();
				Check(building.PeopleInside.Contains(customer.gameObject), "Customer enters " + prefab.name);
			}
			if (building is Building_PublicService_MissileSilo empty)
				{
				Check(empty.TryInstall(SiloPart.Missiles, GameHandler.Instance), "Launcher installed");
				Complete(empty);
				await Awaitable.NextFrameAsync();
				await Awaitable.NextFrameAsync();
			}
			await Inspect(building, prefab.name, customer);
			if (service != null)
				customer.CurrentAction?.StopAction();
			building.Kill();
			await Awaitable.WaitForSecondsAsync(.2f);
		}
		return $"Checked {prefabs.Count} workplace prefabs";
	}

	public static async Task<string> CheckHospitalReturn()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		var prefab = Resources.LoadAll<GameObject>("Buildings/Special")
			.Single(p => p.GetComponent<Building_PublicService_Hospital>() != null);
		var hospital = Object.Instantiate(prefab).GetComponent<Building_PublicService_Hospital>();
		var home = Object.Instantiate(GameHandler.Instance.SmallHouses[0]).GetComponent<Building_Normal_Residence>();
		await Awaitable.WaitForSecondsAsync(.6f);
		Check(hospital.IsOperational, "Hospital operational");
		var patient = home.Inhabitants.First().GetComponent<Citizen_Civilian>();
		patient.CurrentAction?.StopAction();
		patient.enabled = false;
		patient.transform.position = hospital.transform.position;
		patient.stats.TakeDamage(patient.stats.MaxHealth);
		await Awaitable.WaitForSecondsAsync(5f);
		Check(hospital.InactiveParamedics.Count == 1, "Admitted patient is not retargeted");
		Check(hospital.PeopleInside.Count == 2 && hospital.PeopleInside.Contains(patient.gameObject), "Patient and paramedic are inside");
		await Awaitable.WaitForSecondsAsync(15f);
		Check(patient.stats.CurrentStatus == Status.Alive && !patient.inBuilding, "Patient leaves healthy");
		Check(hospital.PeopleInside.SequenceEqual(hospital.InactiveParamedics), "Only the returning paramedic is inside");
		return "Hospital return checks passed";
	}

	static async Task Inspect(Building building, string name, Citizen_Civilian customer)
	{
		var actions = new BuildingActionProvider().ActionsFor(building.gameObject);
		string entry = building is Building_Normal_Service_Bank ? "Rooms" : "Inside";
		var point = building.transform.position;
		var scale = building.transform.lossyScale;
		actions.First(a => a.Label == entry).Execute(new TestMenu());
		await Awaitable.WaitForSecondsAsync(.65f);
		Check(HouseInterior.IsOpen && building.transform.position == point && building.transform.lossyScale == scale,
			"Cutaway stays on plot " + name);
		var rooms = GameObject.Find("Rooms").transform;
		var tiles = rooms.GetComponentsInChildren<Button>().Where(b => b.transform.parent == rooms).ToList();
		Check(tiles.Count > 0 && !GameObject.Find("Room details"), "Unselected " + name);
		await Capture(name);
		if (building is Building_Normal_Service)
		{
			await Tap(rooms.GetComponentsInChildren<Button>().First(b => b.name == customer.name));
			Check(GameObject.Find("Person actions"), "Customer popup");
			await Tap(GameObject.Find("Close details").GetComponent<Button>());
		}
		int money = GameHandler.Instance.gamePoints;
		float health = building.MaxHealth;
		foreach (var tile in tiles)
		{
			await Tap(tile);
			Check(GameObject.Find("Room details") != null, "Room " + tile.name);
			if (building is Building_PublicService_MissileSilo silo)
			{
				Check(tile.transform.position.y < Camera.main.WorldToScreenPoint(point).y, "Underground " + tile.name);
				if (tile.name == "Launch bay")
				{
					int capacity = silo.Missiles.Capacity;
					await Capture("launch");
					await Upgrade(building);
					Check(silo.Missiles.Capacity == capacity + 1, "Launch bay capacity");
					await Tap(GameObject.Find("Close details").GetComponent<Button>());
					continue;
				}
			}
			await Upgrade(building);
			await Tap(GameObject.Find("Close details").GetComponent<Button>());
		}
		Check(GameHandler.Instance.gamePoints == money - tiles.Count, "One point per room");
		if (building is Building_Normal_Service shop && shop is not Building_Normal_Service_Bank)
			CheckSale(shop, customer);
		if (building is UtilityPlant || building is Building_PublicService)
		{
			Check(building.MaxHealth == health + 25, "Reinforcement adds health");
			float before = building.Health;
			building.TakeDamage(10);
			Check(Mathf.Approximately(before - building.Health, 9), "Protection reduces damage");
		}
		await Tap(GameObject.Find("City").GetComponent<Button>());
		await Awaitable.WaitForSecondsAsync(.6f);
		Check(!HouseInterior.IsOpen, "Return from " + name);
	}

	static void CheckSale(Building_Normal_Service shop, Citizen_Civilian customer)
	{
		customer.stats.MoneyAmount = 100;
		float till = shop.moneyAmount;
		var before = UnityEngine.Random.state;
		float expected = UnityEngine.Random.Range(1f, 15f) * 1.1f;
		UnityEngine.Random.state = before;
		shop.BuyItem(customer);
		Check(Mathf.Abs(shop.moneyAmount - till - expected) < .001f &&
			Mathf.Abs(100 - customer.stats.MoneyAmount - expected) < .001f, "Upgraded sale balances");
	}

	static async Task Upgrade(Building building)
	{
		await Tap(GameObject.Find("Room action").GetComponent<Button>());
		await Tap(GameObject.Find("Room action").GetComponent<Button>());
		building.InteriorRooms.First(room => room.IsUnderConstruction).FinishWork();
		await Awaitable.NextFrameAsync();
	}

	static async Task Tap(Button button)
	{
		var data = new PointerEventData(EventSystem.current) { position = button.transform.position };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(data, hits);
		Check(hits.Count > 0 && hits[0].gameObject == button.gameObject, "Hit " + button.name);
		ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
	}

	static async Task Capture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/{name}.png");
		await Awaitable.WaitForSecondsAsync(.16f);
	}

	static void Check(bool success, string message)
	{
		if (!success)
			throw new Exception(message);
		Debug.Log("WORK PASS " + message);
	}

	sealed class TestMenu : IContextMenu
	{
		public void Close() { }
		public void ShowInfo(string text) => throw new Exception(text);
	}
}
