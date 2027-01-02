using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;

/// <summary>Brings criminals into the city. Each of them says what came, or nothing when there is nobody to send or nothing to take.</summary>
internal static class CrimeEvents
{
	internal static System.Func<string> Plan(CityFinances city)
	{
		System.Func<string> Robbery() => PlanMugging() ?? PlanShopRobbery(city);
		return Random.value < .5f
			? PlanExtortion() ?? Robbery()
			: Robbery() ?? PlanExtortion();
	}

	public static string StartRobbery(CityFinances city) => StartMugging() ?? StartShopRobbery(city);

	public static string StartExtortion() => PlanExtortion()?.Invoke();
	static string StartMugging() => PlanMugging()?.Invoke();
	static string StartShopRobbery(CityFinances city) => PlanShopRobbery(city)?.Invoke();

	static System.Func<string> PlanExtortion()
	{
		var city = Object.FindObjectsByType<Building_Normal>();
		var hideout = city.Where(CanHide).OrderByDescending(house => house is Building_Normal_Service_Restaurant_ItalianRestaurant)
			.ThenByDescending(house => house.Wealth.Value)
			.FirstOrDefault(house => city.Any(target => target != house && ExtortBuildingAction.IsWorthIt(target) && Reach.Connected(house, target)));
		if (hideout == null)
			return null;
		return () =>
		{
			Citizen_Criminal_Mafia.SpawnAt(hideout);
			return "Mafia arrived";
		};
	}

	static System.Func<string> PlanMugging()
	{
		var victims = WorldObjects.People.OfType<Citizen_Civilian>().ToArray();
		var homes = Homes().Where(home => victims.Any(victim => Reach.SameLand(home, victim))).ToArray();
		if (homes.Length == 0)
			return null;
		return () =>
		{
			homes[Random.Range(0, homes.Length)].SpawnRobber();
			return "Robber arrived";
		};
	}

	static System.Func<string> PlanShopRobbery(CityFinances city)
	{
		foreach (var shop in city.Services)
		{
			if (shop == null || !shop.Open)
				continue;
			var home = Homes().FirstOrDefault(house => Reach.Connected(house, shop));
			if (home == null)
				continue;
			return () =>
			{
				var robber = home.SpawnRobber();
				robber.CurrentState = ActionState.RobStore;
				robber.CurrentAction = new RobStoreAction(robber, shop);
				return "Robber arrived";
			};
		}
		return null;
	}

	static IEnumerable<Building_Normal_Residence> Homes() => Building_Normal_Residence.All.Where(CanHide);

	static bool CanHide(Building_Normal building) => building.IsOperational && !building.IsOnFire
		&& building is Building_Normal_Residence or Building_Normal_Service_Restaurant_ItalianRestaurant;
}
