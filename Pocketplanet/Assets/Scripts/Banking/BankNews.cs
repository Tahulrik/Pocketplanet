using System.Collections.Generic;
using System.Linq;
using Saving;

/// <summary>What the bank days since the last game still have to do to the city: points first, then one event at a time.</summary>
internal sealed class BankNews
{
	const int MostAttacks = 1;

	readonly Queue<BudgetEvent> events = new();
	int points;

	public bool IsEmpty => points == 0 && events.Count == 0;

	/// <summary>Every day counts, but only the newest attack happens, so nobody returns to a ruined city.</summary>
	public void Add(IReadOnlyList<(int Points, BudgetEvent Event)> days)
	{
		points += days.Sum(day => day.Points);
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

	public BudgetEvent TakeEvent() => events.Count > 0 ? events.Dequeue() : BudgetEvent.None;

	public void Clear()
	{
		points = 0;
		events.Clear();
	}

	public void Save(SavedValues to)
	{
		to.Set("newsPoints", points);
		to.Set("newsEvents", events.Select(happening => (int)happening));
	}

	public void Load(SavedValues from)
	{
		points = from.Whole("newsPoints");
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

	static bool IsAttack(BudgetEvent happening) => happening is BudgetEvent.Robber or BudgetEvent.Meteor;
}
