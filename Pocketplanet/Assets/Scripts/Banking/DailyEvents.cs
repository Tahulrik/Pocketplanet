using System;
using System.Collections.Generic;
using Saving;

internal sealed class DailyEvents
{
	const int DailyScore = 4;
	readonly List<int> week = new();
	WeeklyEvent used;
	int randomPositive;
	int basePositive;

	internal bool LoggedIn { get; private set; }
	internal int Positive { get; private set; }
	internal int Negative { get; private set; }
	internal int PositiveLeft { get; private set; }
	internal int NegativeLeft { get; private set; }
	internal bool Finished => PositiveLeft == 0 && NegativeLeft == 0;
	internal string Mood => Positive == Negative ? "Neutral" : Positive > Negative ? "Good" : "Bad";

	internal void Begin(decimal savings, Random random)
	{
		if (week.Count == 0)
		{
			week.AddRange(new[] { 1, 1, 2, 2, 2, 3, 3 });
			used = WeeklyEvent.None;
		}
		int pick = random.Next(week.Count);
		randomPositive = week[pick];
		week.RemoveAt(pick);
		basePositive = Allocation(savings);
		Assign(PositiveLeft + basePositive, NegativeLeft + DailyScore - basePositive);
	}

	void Assign(int positive, int negative)
	{
		Positive = PositiveLeft = positive;
		Negative = NegativeLeft = negative;
	}

	int Allocation(decimal savings) => !LoggedIn ? randomPositive
		: savings >= .5m ? 3 : savings <= -.5m ? 1 : 2;

	internal void SetLogin(bool login, decimal savings)
	{
		LoggedIn = login;
		// Once an event lands, changing source can only change eligibility.
		if (basePositive == 0 || PositiveLeft != Positive || NegativeLeft != Negative)
			return;
		int next = Allocation(savings);
		int change = next - basePositive;
		basePositive = next;
		Assign(PositiveLeft + change, NegativeLeft - change);
	}

	internal bool Allows(EventRule rule, decimal savings)
	{
		bool fits = rule.Score > 0 ? rule.Score <= PositiveLeft : -rule.Score <= NegativeLeft;
		return fits && (rule.Limit & used) == 0 && (!LoggedIn || rule.MeetsSavings(savings));
	}

	internal void Spend(EventRule rule)
	{
		if (rule.Score > 0)
			PositiveLeft -= rule.Score;
		else
			NegativeLeft += rule.Score;
		used |= rule.Limit;
	}

	internal void Save(SavedValues to)
	{
		to.Set("mockLogin", LoggedIn);
		to.Set("eventWeek", week);
		to.Set("weeklyEvents", (int)used);
		to.Set("randomPositive", randomPositive);
		to.Set("basePositive", basePositive);
		to.Set("positive", Positive);
		to.Set("negative", Negative);
		to.Set("positiveLeft", PositiveLeft);
		to.Set("negativeLeft", NegativeLeft);
	}

	internal void Load(SavedValues from)
	{
		LoggedIn = from.Flag("mockLogin");
		week.Clear();
		week.AddRange(from.Wholes("eventWeek"));
		used = (WeeklyEvent)from.Whole("weeklyEvents");
		randomPositive = from.Whole("randomPositive");
		basePositive = from.Whole("basePositive");
		Positive = from.Whole("positive");
		Negative = from.Whole("negative");
		PositiveLeft = from.Whole("positiveLeft");
		NegativeLeft = from.Whole("negativeLeft");
	}
}
