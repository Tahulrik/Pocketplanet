using System.Linq;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

internal static class BudgetEffects
{
	/// <summary>Everything one day does, at once.</summary>
	public static string Apply(GameHandler game, BankReplay replay)
	{
		game.Mood.FeelBudget(replay.MoraleChange);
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
				return CrimeEvents.Start(game.Finances);
			case BudgetEvent.Meteor:
				if (planet == null || game.MeteorHandler == null || game.MeteorHandler.meteor == null)
					return "Meteor unavailable";
				game.MeteorHandler.SpawnMeteor(PlaceToHit(planet.Planet.Frame));
				return "Meteor incoming";
			default:
				return null;
		}
	}

	/// <summary>A building, or anywhere in a city that has none.</summary>
	static Vector2 PlaceToHit(PlanetFrame frame) => Prey.PickAnother(null) is { } building
		? building.transform.position
		: frame.ToWorld(new PlanetCoord(Random.value * frame.Circumference, 0));
}
