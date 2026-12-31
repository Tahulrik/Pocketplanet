using System;
using System.Collections.Generic;

internal sealed class AccountLedger
{
	internal struct Day
	{
		public int Count;
		public decimal Incoming;
		public decimal Outgoing;
		public decimal Net => Incoming - Outgoing;
	}

	readonly SortedDictionary<DateTime, Day> days = new();

	public DateTime First { get; private set; } = DateTime.MaxValue;
	public DateTime Last { get; private set; } = DateTime.MinValue;
	public decimal Opening { get; private set; }
	public decimal Closing { get; }

	public AccountLedger(CPRAccountData account)
	{
		if (account == null || account.transactions == null)
			return;

		Opening = Closing = Kroner(account.currentBalance);
		foreach (var entry in account.transactions)
		{
			if (entry == null || !long.TryParse(entry.TransactionDateTimestamp, out long milliseconds)
				|| milliseconds < -62135596800000L || milliseconds > 253402300799999L)
				continue;
			var date = DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).UtcDateTime.Date;
			var day = On(date);
			var amount = Kroner(entry.Amount);
			day.Count++;
			if (amount > 0)
				day.Incoming += amount;
			else
				day.Outgoing -= amount;
			days[date] = day;
			Opening -= amount;
			if (date < First)
				First = date;
			if (date > Last)
				Last = date;
		}
	}

	public Day On(DateTime date) => days.TryGetValue(date, out var day) ? day : default;

	public List<AccountMonth> Statements(DateTime through, decimal balance)
	{
		var months = new List<AccountMonth>();
		foreach (var pair in days)
		{
			if (pair.Key > through)
				break;
			MonthFor(pair.Key).Add(pair.Key, pair.Value);
		}
		if (months.Count > 0)
			MonthFor(through).CloseOn(through);
		for (int i = months.Count - 1; i >= 0; --i)
			balance = months[i].BuildHistory(balance, i == 0, i == months.Count - 1);
		return months;

		AccountMonth MonthFor(DateTime date)
		{
			if (months.Count == 0 || months[^1].FirstDay.Month != date.Month || months[^1].FirstDay.Year != date.Year)
				months.Add(new AccountMonth(date));
			return months[^1];
		}
	}

	// A direct float-to-decimal cast keeps only seven significant digits, losing øre on large entries.
	static decimal Kroner(float value) => (decimal)Math.Round((double)value, 2);
}
