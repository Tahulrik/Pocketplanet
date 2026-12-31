using System.Linq;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

internal static class BudgetEffects
{
	/// <summary>Everything one day does, at once.</summary>
	public static string Apply(GameHandler game, BankReplay replay)
	{
		game.Mood.BudgetMorale = replay.Morale;
		string points = GivePoints(game, replay.Points);
		return Join(replay.Event == BudgetEvent.None ? StatusOf(replay) : Start(replay.Event, game), points);
	}

	public static string StatusOf(BankReplay replay) =>
		replay.Today.Count == 0 ? "No transactions" : replay.Remaining < 0 ? "Over budget" : "On budget";

	/// <summary>Adds or takes points, and tells what came of it. Null when nothing changed.</summary>
	public static string GivePoints(GameHandler game, int points)
	{
		int before = game.gamePoints;
		bool full = false;
		if (points > 0)
			full = game.EarnGamePoints(points) < points;
		else if (points < 0 && before > 0)
			game.SpendGamePoint(-points);
		int change = game.gamePoints - before;
		return Join(full ? "Vaults full" : null, change == 0 ? null : $"{change:+0;-0} pt");
	}

	public static string Start(BudgetEvent happening, GameHandler game) =>
		Join(Trigger(happening, game, PlanetHost.Active), ChangeWealth(happening));

	/// <summary>Puts the parts that say something behind each other.</summary>
	public static string Join(params string[] parts)
	{
		string text = string.Join("  •  ", parts.Where(part => !string.IsNullOrEmpty(part)));
		return text == "" ? null : text;
	}

	static string ChangeWealth(BudgetEvent effect) => effect switch
	{
		BudgetEvent.ShopUpgrade or BudgetEvent.NeededShop => WealthEvents.RaiseOne(),
		BudgetEvent.Demotion => WealthEvents.LowerShare(.25f),
		BudgetEvent.Abandonment => WealthEvents.LowerShare(.5f),
		_ => null
	};

	static string Trigger(BudgetEvent effect, GameHandler game, PlanetHost planet)
	{
		switch (effect)
		{
			case BudgetEvent.ShopUpgrade:
			case BudgetEvent.NeededShop:
				return BuildingEvents.Promote(game.Finances.Services, effect == BudgetEvent.NeededShop);
			case BudgetEvent.Demotion:
				return BuildingEvents.Demote(game);
			case BudgetEvent.Abandonment:
				return BuildingEvents.Abandon();
			case BudgetEvent.Home:
				if (planet == null || game.ConstructionHandler == null || game.SmallHouses.Length == 0)
					return "Housing unavailable";
				var prefab = game.SmallHouses[Random.Range(0, game.SmallHouses.Length)];
				return game.ConstructionHandler.TryBuildAtRandom(prefab) ? "New home started" : "No room for a home";
			case BudgetEvent.Robber:
				return StartRobbery(game.Finances);
			case BudgetEvent.Meteor:
				if (planet == null || game.MeteorHandler == null || game.MeteorHandler.meteor == null)
					return "Meteor unavailable";
				var frame = planet.Planet.Frame;
				var point = frame.ToWorld(new PlanetCoord(Random.value * frame.Circumference, 0));
				game.MeteorHandler.SpawnMeteor(point);
				return "Meteor incoming";
			default:
				return null;
		}
	}

	static string StartRobbery(CityFinances city)
	{
		if (WorldObjects.People.Count >= WorldObjects.maxPeople)
			return "Population limit";

		string refusal = "No shops with cash";
		foreach (var shop in city.Services)
		{
			if (shop == null || !shop.IsOperational || shop.IsOnFire || shop.moneyAmount <= 0)
				continue;
			foreach (var home in Object.FindObjectsByType<Building_Normal_Residence>())
			{
				if (!home.IsOperational || home.IsOnFire || !Reach.Connected(home, shop))
					continue;
				var robber = home.SpawnRobber();
				robber.CurrentState = ActionState.RobStore;
				robber.CurrentAction = new RobStoreAction(robber, shop);
				return "Robber arrived";
			}
			refusal = "No active homes";
		}
		return refusal;
	}
}
