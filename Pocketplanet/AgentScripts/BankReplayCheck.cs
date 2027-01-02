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

public static class BankReplayCheck
{
	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";

		var game = GameHandler.Instance;
		var days = game.CPRData.GetComponent<BankEventHandler>();
		int saved = PlayerPrefs.GetInt("Planet.MockDay.Index", -1);
		int meteors = 0;
		void Fired(GameObject meteor) => meteors++;
		MeteorHandler.MeteorFired += Fired;
		try
		{
			Check(days.DayCount == 411 && days.DayNumber > 0, "Automatic day load");
			Check(!days.SimulateDay(0) && !days.SimulateDay(412), "Invalid day rejected");
			int points = game.gamePoints;
			Check(days.SimulateDay(1) && game.gamePoints == points + 3, "In budget");
			Check(days.SimulateDay(5) && game.gamePoints == points + 3 && meteors == 0, "Quiet day without intervening effects");
			await CheckBank(days);
			int sites = Object.FindObjectsByType<Building_ConstructionSite>().Length;
			Check(days.SimulateDay(17) &&
				Object.FindObjectsByType<Building_ConstructionSite>().Length == sites + 1, "Surplus starts a home");
			await CheckRobbery(days);
			points = game.gamePoints;
			Check(days.SimulateDay(3) && game.gamePoints == points - 1 && meteors == 1,
				"Severe deficit launches one meteor");
			Check(days.SimulateDay(411) && days.DayNumber == 411 && meteors == 1, "Final day without catch-up");
			Check(PlayerPrefs.GetInt("Planet.MockDay.Index", -1) == saved, "Saved index unchanged");
			Check(game.CPRData.currentBalance == 36000 && game.CPRData.transactions.Length == 1736, "Source unchanged");
			return "Automatic day and simulation passed";
		}
		finally
		{
			MeteorHandler.MeteorFired -= Fired;
		}
	}

	static async Task CheckRobbery(BankEventHandler days)
	{
		var prefab = Resources.Load<GameObject>("Buildings/Special/Special_Building_Politi");
		var station = Object.Instantiate(prefab, Vector3.up, Quaternion.identity)
			.GetComponent<Building_PublicService_PoliceStation>();
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(station.IsOperational, "Police station ready");
		int criminals = Object.FindObjectsByType<Citizen_Criminal>().Length;
		Check(days.SimulateDay(63), "Moderate deficit");
		Check(Object.FindObjectsByType<Citizen_Criminal>().Length == criminals + 1, "A robber or a mobster came");
		var previous = Object.FindObjectsByType<Citizen_Criminal_Robber>();
		typeof(Building).Assembly.GetType("CrimeEvents").GetMethod("StartShopRobbery", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
			.Invoke(null, new[] { typeof(GameHandler).GetProperty("Finances", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(GameHandler.Instance) });
		var robber = Object.FindObjectsByType<Citizen_Criminal_Robber>().Except(previous).Single();
		var home = robber.HomeBuilding;
		Check(!home.Inhabitants.Contains(robber.gameObject), "Robber does not occupy a home");
		await Awaitable.NextFrameAsync();
		Check(robber.CurrentAction is RobStoreAction, "Robber has a business to target");
		await CheckInterruptedTheft(robber, station);
	}

	static async Task CheckInterruptedTheft(Citizen_Criminal_Robber robber, Building_PublicService_PoliceStation station)
	{
		var shop = robber.CurrentAction.CurrentActionTarget.GetComponent<Building_Normal_Service>();
		var guest = robber.gameObject;
		robber.transform.position = shop.transform.position;
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(shop.PeopleInside.Contains(guest) && robber.committedCrime, "Shop theft started");
		var officer = station.Inhabitants.Single().GetComponent<Citizen_PublicServant_PoliceOfficer>();
		Check(officer.CurrentAction is CatchCriminal, "Police dispatched");
		robber.HomeBuilding = null;
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(robber != null, "Losing a base does not remove a robber");
		Object.Destroy(guest);
		await Awaitable.NextFrameAsync();
		Check(!shop.PeopleInside.Contains(guest), "Gone robber leaves shop");
		officer.transform.position = station.transform.position;
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(officer.CurrentAction == null && station.InactiveOfficers.Contains(officer.gameObject), "Officer returned");
	}

	static async Task CheckBank(BankEventHandler days)
	{
		var bank = Object.FindAnyObjectByType<Building_Normal_Service_Bank>();
		var inside = new BuildingActionProvider().ActionsFor(bank.gameObject).Single(a => a.Label == "Inside");
		inside.Execute(Object.FindAnyObjectByType<ArcMenuView>());
		await Awaitable.NextFrameAsync();
		await Press(GameObject.Find("Account tab").GetComponent<Button>());
		var labels = Object.FindAnyObjectByType<BankDialog>().GetComponentsInChildren<Text>().Select(t => t.text).ToArray();
		Check(labels.Contains("Day 5") && labels.Contains("Simulation  •  Day 5 of 411"), "Statement cutoff");
		var field = GameObject.Find("Day number").GetComponent<InputField>();
		field.text = "1";
		await Press(GameObject.Find("Previous day").GetComponent<Button>());
		Check(field.text == "411", "Picker wraps");
		await Press(GameObject.Find("Next day").GetComponent<Button>());
		await Press(GameObject.Find("Simulate day").GetComponent<Button>());
		Check(days.DayNumber == 1 && !BankDialog.IsOpen, "Simulation opens the planet");
	}

	static async Task Press(Button button)
	{
		var data = new PointerEventData(EventSystem.current) { position = button.transform.position };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(data, hits);
		Check(hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Button>() == button, button.name + " reachable");
		ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
	}

	static void Check(bool success, string message)
	{
		if (!success)
			throw new Exception(message);
	}
}
