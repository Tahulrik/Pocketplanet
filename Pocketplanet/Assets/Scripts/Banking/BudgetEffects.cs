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
		return Join(replay.Event == BudgetEvent.None ? StatusOf(replay) : Start(replay.Event, game, true), points);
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
		return Join(full ? "Vaults full" : null, change == 0 ? null : PointSign.Change(change));
	}

	public static string Start(BudgetEvent happening, GameHandler game, bool simulation = false) =>
		Join(Trigger(happening, game, PlanetHost.Active, simulation), ChangeWealth(happening)) ?? "No eligible target";

	internal static string TryStart(BudgetEvent happening, GameHandler game)
	{
		string result = Trigger(happening, game, PlanetHost.Active, false);
		return result == null ? null : Join(result, ChangeWealth(happening));
	}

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

	static string Trigger(BudgetEvent effect, GameHandler game, PlanetHost planet, bool simulation)
	{
		switch (effect)
		{
			case BudgetEvent.Grant:
				return game.HasRoomForPoints && !game.UnlimitedFunds
					? EventJingles.OnSuccess(Jingle.Grant, $"City grant  {GivePoints(game, 1)}") : null;
			case BudgetEvent.Fee:
				return game.gamePoints > 0 && !game.UnlimitedFunds
					? EventJingles.OnSuccess(Jingle.Fee, $"City fee  {GivePoints(game, -1)}") : null;
			case BudgetEvent.WealthGain:
				return EventJingles.OnSuccess(Jingle.WealthGain, WealthEvents.RaiseOne());
			case BudgetEvent.WealthLoss:
				return EventJingles.OnSuccess(Jingle.WealthLoss, WealthEvents.LowerShare(0));
			case BudgetEvent.Festival:
				return game.GetComponent<FireworkNights>().TryCelebrate() ? "City festival" : null;
			case BudgetEvent.CleanPlant:
				return BuildingArrival.TryArrive(ArrivalGroup.CleanPlants) ? "Clean utility grant" : null;
			case BudgetEvent.ShopUpgrade:
			case BudgetEvent.NeededShop:
				bool needed = effect == BudgetEvent.NeededShop;
				return EventJingles.OnSuccess(needed ? Jingle.NeededShop : Jingle.ShopUpgrade,
					BuildingEvents.Promote(game.Finances.Services, needed));
			case BudgetEvent.Demotion:
				return EventJingles.OnSuccess(Jingle.Demotion, BuildingEvents.Demote(game));
			case BudgetEvent.Abandonment:
				return EventJingles.OnSuccess(Jingle.Abandonment, BuildingEvents.Abandon());
			case BudgetEvent.Home:
				if (planet == null || game.ConstructionHandler == null || game.SmallHouses.Length == 0)
					return null;
				var prefab = game.SmallHouses[Random.Range(0, game.SmallHouses.Length)];
				return game.ConstructionHandler.TryBuildAtRandom(prefab)
					? EventJingles.OnSuccess(Jingle.Home, "New home started") : null;
			case BudgetEvent.CriminalDen:
			case BudgetEvent.FamilyHideout:
				return CriminalHideout.Appear(effect == BudgetEvent.FamilyHideout);
			case BudgetEvent.HideoutCleared:
				return CriminalHideout.LuckyBreak();
			case BudgetEvent.Robber:
			case BudgetEvent.Extortion:
				var crime = effect == BudgetEvent.Robber ? CrimeEvents.PlanRobbery(game.Finances) : CrimeEvents.PlanExtortion();
				if (crime == null)
					return null;
				return Foiled() ? "Attack called off" : crime();
			case BudgetEvent.Meteor:
				if (planet == null || game.MeteorHandler == null || game.MeteorHandler.meteor == null)
					return null;
				if (Foiled())
					return "Attack called off";
				game.MeteorHandler.SpawnMeteor(PlaceToHit(planet.Planet.Frame));
				return "Meteor incoming";
			default:
				return null;
		}

		bool Foiled() => !simulation && CityGuests.Current != null && CityGuests.Current.FoilAttack();
	}

	/// <summary>A building, or anywhere in a city that has none.</summary>
	static Vector2 PlaceToHit(PlanetFrame frame) => Prey.PickAnother(null) is { } building
		? building.transform.position
		: frame.ToWorld(new PlanetCoord(Random.value * frame.Circumference, 0));
}
