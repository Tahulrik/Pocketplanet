using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Saving;

/// <summary>The bank day the city has reached, and the real date it was reached on.</summary>
internal readonly struct PlayedDay
{
	readonly int index;
	readonly int date;

	PlayedDay(int index, int date)
	{
		this.index = index;
		this.date = date;
	}

	/// <summary>False in a new city, which has not played any day.</summary>
	public bool HasStarted => date > 0;

	public int Number => index + 1;

	public bool Covers(DateTime today) => Stamp(today) <= date;

	/// <summary>The bank days that have passed since, one for each real day. A new city begins with the first.</summary>
	public IEnumerable<int> NumbersUntil(DateTime today, int count)
	{
		if (!IsWithin(index, date, count))
			return new[] { 1 };
		int reached = index;
		int passed = Math.Max(0, DaysBetween(date, Stamp(today)));
		int read = Math.Min(passed, count);
		return Enumerable.Range(passed - read + 1, read).Select(day => (reached + day) % count + 1);
	}

	public PlayedDay Next(DateTime today, int count)
	{
		int stamp = Stamp(today);
		return new PlayedDay(Resolve(index, date, stamp, count), stamp);
	}

	/// <summary>One bank day further on the same real date, so the next real day brings the one after it.</summary>
	public PlayedDay Skip(int count) => new((index + 1) % count, date);

	/// <summary>A date further ahead than any time zone comes from a wrong clock, and would keep the next day away.</summary>
	public PlayedDay Believable(DateTime today) =>
		date > Stamp(today.AddDays(1)) ? new PlayedDay(index, Stamp(today)) : this;

	public void Save(SavedValues to)
	{
		to.Set("day", index);
		to.Set("date", date);
	}

	public static PlayedDay Load(SavedValues from) => new(from.Whole("day"), from.Whole("date"));

	internal static int Resolve(int index, int previous, int today, int count) =>
		IsWithin(index, previous, count) ? (index + Math.Max(0, DaysBetween(previous, today))) % count : 0;

	static bool IsWithin(int index, int date, int count) => date > 0 && index >= 0 && index < count;

	static int DaysBetween(int from, int to) => (DateOf(to) - DateOf(from)).Days;

	static DateTime DateOf(int stamp) => DateTime.TryParseExact(stamp.ToString(CultureInfo.InvariantCulture), "yyyyMMdd",
		CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : DateTime.MaxValue.Date;

	static int Stamp(DateTime day) => day.Year * 10000 + day.Month * 100 + day.Day;
}
