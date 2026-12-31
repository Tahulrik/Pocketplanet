using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

internal static class BudgetEffects
{
	public static string Apply(GameHandler game, BankReplay replay)
	{
		var planet = PlanetHost.Active;
		game.Mood.BudgetMorale = replay.Morale;

		int before = game.gamePoints;
		bool full = false;
		if (replay.Points > 0)
			full = game.EarnGamePoints(replay.Points) < replay.Points;
		else if (replay.Points < 0 && before > 0)
			game.SpendGamePoint(-replay.Points);

		int change = game.gamePoints - before;
		string effect = Trigger(replay.Event, game, planet);
		if (effect == null)
			effect = replay.Today.Count == 0 ? "No transactions" : replay.Remaining < 0 ? "Over budget" : "On budget";
		if (ChangeWealth(replay.Event) is { } wealth)
			effect += "  •  " + wealth;
		if (full)
			effect += "  •  Vaults full";
		return change == 0 ? effect : $"{effect}  •  {change:+0;-0} pt";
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
