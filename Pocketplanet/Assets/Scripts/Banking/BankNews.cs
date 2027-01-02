using System.Collections.Generic;
using System.Linq;
using Saving;

/// <summary>What the bank days since the last game still have to do to the city: points and the daily award first, then one event at a time.</summary>
internal sealed class BankNews
{
	const int MostAttacks = 1;

	readonly Queue<BudgetEvent> events = new();
	int points;
	DailyAward award;

	public bool IsEmpty => !HasPoints && events.Count == 0;
	/// <summary>Losses come before the award, so they can't eat it, and gains after it, so they can't fill the vaults first.</summary>
	public bool IsAwardNext => HasAward && points >= 0;
	public bool HasAward => award.Total > 0;
	public bool HasPoints => points != 0 || HasAward;

	/// <summary>Every day counts, but only the newest attack happens, so nobody returns to a ruined city.
	/// The last day is today, and its award takes the place of its points.</summary>
	public void Add(IReadOnlyList<(int Points, BudgetEvent Event)> days, DailyAward today)
	{
		points += days.SkipLast(1).Sum(day => day.Points);
		award += today;
		var all = events.Concat(days.Select(day => day.Event)).ToArray();
		events.Clear();
		foreach (var happening in Bearable(all))
			events.Enqueue(happening);
	}

	public int TakePoints()
	{
		int taken = points;
		points = 0;
		return taken;
	}

	public DailyAward TakeAward()
	{
		var taken = award;
		award = default;
		return taken;
	}

	public BudgetEvent TakeEvent() => events.Count > 0 ? events.Dequeue() : BudgetEvent.None;

	public void Clear()
	{
		points = 0;
		award = default;
		events.Clear();
	}

	public void Save(SavedValues to)
	{
		to.Set("newsPoints", points);
		award.Save(to);
		to.Set("newsEvents", events.Select(happening => (int)happening));
	}

	public void Load(SavedValues from)
	{
		points = from.Whole("newsPoints");
		award = DailyAward.Load(from);
		events.Clear();
		foreach (int happening in from.Wholes("newsEvents"))
			events.Enqueue((BudgetEvent)happening);
	}

	internal static IReadOnlyList<BudgetEvent> Bearable(IReadOnlyList<BudgetEvent> all)
	{
		var chosen = new List<BudgetEvent>();
		int attacks = 0;
		foreach (var happening in all.Reverse())
			if (happening != BudgetEvent.None && (!IsAttack(happening) || ++attacks <= MostAttacks))
				chosen.Add(happening);
		chosen.Reverse();
		return chosen;
	}

	internal static bool IsAttack(BudgetEvent happening) => happening is BudgetEvent.Robber or BudgetEvent.Extortion or BudgetEvent.Meteor;
}
