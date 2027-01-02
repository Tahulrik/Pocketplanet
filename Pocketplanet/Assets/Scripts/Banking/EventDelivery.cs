using System;
using System.Collections.Generic;
using Saving;

internal sealed class EventDelivery
{
	const float FirstSeconds = 20f;
	const float BetweenSeconds = 45f;
	readonly List<EventRule> candidates = new(EventRule.All.Length);
	readonly Random random = new();
	float wait;

	internal static bool IsOn { get; set; } = true;
	internal DailyEvents Today { get; } = new();

	internal void Begin(decimal savings)
	{
		Today.Begin(savings, random);
		wait = FirstSeconds;
	}

	internal bool Due(float seconds)
	{
		if (!IsOn || Today.Finished)
			return false;
		wait -= seconds;
		return wait <= 0;
	}

	internal string Deliver(GameHandler game, decimal savings)
	{
		wait = BetweenSeconds;
		candidates.Clear();
		bool preview = game.Mood.Fixed.HasValue || game.GetComponent<Buildings.WealthGrowth>().Fixed.HasValue;
		float happiness = preview ? CityScale.Start : game.Mood.Average;
		float wealth = preview ? CityScale.Start : game.CityWealth;
		foreach (var rule in EventRule.All)
			if (Today.Allows(rule, savings) && rule.MeetsCity(happiness, wealth, game.Finances.Population))
				candidates.Add(rule);

		while (candidates.Count > 0)
		{
			if (TryDeliver(Draw(), game) is { } effect)
				return effect;
		}
		return null;
	}

	string TryDeliver(EventRule rule, GameHandler game)
	{
		string effect = BudgetEffects.TryStart(rule.Kind, game);
		if (effect == null)
			return null;
		Today.Spend(rule);
		string title = $"{Today.Mood} day  •  Severity {rule.Score:+0;-0}";
		AwardToast.ShowEvent(game.transform, title, effect);
		return effect;
	}

	// Weight by severity so a single large event can compete with several small ones.
	EventRule Draw()
	{
		int selected = 0;
		int weight = 0;
		for (int i = 0; i < candidates.Count; i++)
		{
			int score = Math.Abs(candidates[i].Score);
			weight += score;
			if (random.Next(weight) < score)
				selected = i;
		}
		var rule = candidates[selected];
		candidates.RemoveAt(selected);
		return rule;
	}

	internal void Save(SavedValues to)
	{
		Today.Save(to);
		to.Set("eventWait", wait);
	}

	internal void Load(SavedValues from)
	{
		Today.Load(from);
		wait = from.Number("eventWait", FirstSeconds);
	}
}
