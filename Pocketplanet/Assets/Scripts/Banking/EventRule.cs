using System;

[Flags]
internal enum WeeklyEvent
{
	None = 0, Home = 1, Upgrade = 2, Attack = 4, Decline = 8, Festival = 16, CleanPlant = 32, Hideout = 64
}

internal readonly struct EventRule
{
	internal readonly BudgetEvent Kind;
	internal readonly int Score;
	internal readonly WeeklyEvent Limit;
	readonly decimal threshold;
	readonly int cityMinimum;

	EventRule(BudgetEvent kind, int score, decimal minimum = 0, WeeklyEvent limit = WeeklyEvent.None, int cityMinimum = 0)
	{
		Kind = kind;
		Score = score;
		threshold = minimum;
		Limit = limit;
		this.cityMinimum = cityMinimum;
	}

	internal static readonly EventRule[] All =
	{
		new(BudgetEvent.WealthGain, 1),
		new(BudgetEvent.WealthLoss, -1),
		new(BudgetEvent.Grant, 1, .1m),
		new(BudgetEvent.Fee, -1, .1m),
		new(BudgetEvent.ShopUpgrade, 2, .25m, WeeklyEvent.Upgrade),
		new(BudgetEvent.NeededShop, 3, 1m, WeeklyEvent.Upgrade),
		new(BudgetEvent.Home, 3, .5m, WeeklyEvent.Home),
		new(BudgetEvent.Festival, 2, .25m, WeeklyEvent.Festival, 40),
		new(BudgetEvent.CleanPlant, 3, .5m, WeeklyEvent.CleanPlant, 60),
		new(BudgetEvent.Robber, -2, .25m, WeeklyEvent.Attack),
		new(BudgetEvent.Extortion, -2, .4m, WeeklyEvent.Attack),
		new(BudgetEvent.CriminalDen, -3, .75m, WeeklyEvent.Hideout),
		new(BudgetEvent.FamilyHideout, -3, 1m, WeeklyEvent.Hideout),
		new(BudgetEvent.HideoutCleared, 2, .25m),
		new(BudgetEvent.Meteor, -3, .5m, WeeklyEvent.Attack),
		new(BudgetEvent.Demotion, -2, .5m, WeeklyEvent.Decline),
		new(BudgetEvent.Abandonment, -3, 3m, WeeklyEvent.Decline)
	};

	internal bool MeetsSavings(decimal share) =>
		threshold == 0 || (Score > 0 ? share : -share) >= threshold;

	internal bool MeetsCity(float happiness, float wealth, int population) => Kind switch
	{
		BudgetEvent.Meteor or BudgetEvent.Abandonment or BudgetEvent.Demotion
			or BudgetEvent.CriminalDen or BudgetEvent.FamilyHideout => population >= 5,
		BudgetEvent.Fee => population > 0,
		_ => cityMinimum == 0 || (population > 0 && happiness >= cityMinimum && wealth >= cityMinimum)
	};
}
