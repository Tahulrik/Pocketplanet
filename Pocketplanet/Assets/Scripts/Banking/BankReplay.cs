using System;
using System.Collections.Generic;

internal enum BudgetEvent
{
	None, Home, Robber, Meteor, ShopUpgrade, NeededShop, Demotion, Abandonment,
	WealthGain, WealthLoss, Grant, Fee, Festival, CleanPlant, Extortion, CriminalDen, FamilyHideout, HideoutCleared
}

internal sealed class BankReplay
{
	const int MoraleStep = 5;
	internal const int MoraleLimit = 50;

	readonly AccountLedger ledger;
	readonly decimal allowance;
	readonly int reward;
	bool builtThisWeek;
	bool troubleThisWeek;
	bool promotionThisWeek;
	bool declineThisWeek;

	public DateTime Date { get; private set; }
	public AccountLedger.Day Today { get; private set; }
	public decimal Balance { get; private set; }
	public decimal Remaining { get; private set; }
	public decimal SavingsShare => Remaining / allowance;
	public int Points { get; private set; }
	public BudgetEvent Event { get; private set; }
	public int Morale { get; private set; }
	/// <summary>How much better or worse this day makes everybody feel.</summary>
	public int MoraleChange => Remaining < 0 ? -MoraleStep : MoraleStep;
	public bool Started { get; private set; }
	public int DayCount => allowance > 0 && ledger.First <= ledger.Last ? (ledger.Last - ledger.First).Days + 1 : 0;
	public int DayNumber => Started ? NumberFor(Date) : 0;
	public int NumberFor(DateTime date) => (date - ledger.First).Days + 1;

	public BankReplay(AccountLedger ledger, decimal allowance, int reward)
	{
		this.ledger = ledger;
		this.allowance = allowance;
		this.reward = Math.Max(0, reward);
		Balance = ledger.Opening;
		Date = ledger.First;
	}

	public List<AccountMonth> Statements() => ledger.Statements(Date, Balance);

	public bool Seek(int day)
	{
		if (day < 1 || day > DayCount)
			return false;
		if (day <= DayNumber)
		{
			Started = false;
			Morale = 0;
			Date = ledger.First;
			Balance = ledger.Opening;
		}
		while (DayNumber < day)
			Advance();
		return true;
	}

	void Advance()
	{
		if (Started)
			Date = Date.AddDays(1);
		if (!Started || Date.DayOfWeek == DayOfWeek.Monday)
		{
			Remaining = allowance;
			builtThisWeek = troubleThisWeek = false;
			promotionThisWeek = declineThisWeek = false;
		}
		Started = true;
		Today = ledger.On(Date);
		Balance += Today.Net;
		Remaining += Today.Net;
		Morale = Math.Clamp(Morale + MoraleChange, -MoraleLimit, MoraleLimit);
		Points = DailyPoints();
		Event = SelectEvent();
	}

	int DailyPoints()
	{
		if (Today.Count == 0)
			return 0;
		if (Remaining >= 0)
			return reward;
		return Today.Net < 0 ? -1 : 0;
	}

	BudgetEvent SelectEvent()
	{
		if (Remaining < 0 && !troubleThisWeek)
		{
			troubleThisWeek = true;
			return Remaining <= -allowance / 2 ? BudgetEvent.Meteor : BudgetEvent.Robber;
		}
		if (Remaining >= 0 && Today.Net > 0 && !builtThisWeek)
		{
			builtThisWeek = true;
			return BudgetEvent.Home;
		}
		if (Remaining < 0 && Today.Net < 0 && !declineThisWeek)
		{
			declineThisWeek = true;
			return Remaining <= -3 * allowance ? BudgetEvent.Abandonment : BudgetEvent.Demotion;
		}
		if (Remaining >= 0 && Today.Count > 0 && Date > ledger.First && !promotionThisWeek &&
			Date.DayOfWeek is DayOfWeek.Thursday or DayOfWeek.Friday or DayOfWeek.Saturday or DayOfWeek.Sunday)
		{
			promotionThisWeek = true;
			return Remaining >= allowance ? BudgetEvent.NeededShop : BudgetEvent.ShopUpgrade;
		}
		return BudgetEvent.None;
	}
}
