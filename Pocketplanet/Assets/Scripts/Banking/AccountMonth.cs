using System;
using System.Collections.Generic;

internal sealed class AccountMonth
{
	readonly decimal[] changes = new decimal[32];

	public DateTime FirstDay { get; private set; }
	public DateTime LastDay { get; private set; }
	public int Count { get; private set; }
	public decimal Incoming { get; private set; }
	public decimal Outgoing { get; private set; }
	public decimal Net => Incoming - Outgoing;
	public decimal[] Balances { get; private set; }
	public decimal Closing => Balances[^1];

	internal AccountMonth(DateTime first) => FirstDay = LastDay = first;

	public static List<AccountMonth> Read(CPRAccountData account)
	{
		var ledger = new AccountLedger(account);
		return ledger.Statements(ledger.Last, ledger.Closing);
	}

	internal void Add(DateTime date, AccountLedger.Day day)
	{
		Count += day.Count;
		Incoming += day.Incoming;
		Outgoing += day.Outgoing;
		changes[date.Day] = day.Net;
	}

	internal void CloseOn(DateTime date) => LastDay = date;

	internal decimal BuildHistory(decimal closing, bool oldest, bool newest)
	{
		if (!oldest)
			FirstDay = FirstDay.AddDays(1 - FirstDay.Day);
		if (!newest)
			LastDay = new DateTime(FirstDay.Year, FirstDay.Month, DateTime.DaysInMonth(FirstDay.Year, FirstDay.Month));
		Balances = new decimal[LastDay.Day - FirstDay.Day + 2];
		Balances[^1] = closing;
		for (int day = LastDay.Day; day >= FirstDay.Day; --day)
		{
			closing -= changes[day];
			Balances[day - FirstDay.Day] = closing;
		}
		return closing;
	}
}
