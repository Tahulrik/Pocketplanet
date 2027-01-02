using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class BankEventHandler : MonoBehaviour
{
	const float FirstNewsSeconds = 3f;
	const float NewsSeconds = 4f;

	[SerializeField] int pointsPerDay = 3;
	[SerializeField] float weeklyUsableAmount = 6000;

	readonly BankNews news = new();
	readonly EventDelivery delivery = new();
	BankReplay replay;
	DateTime loadedDate;
	PlayedDay played;
	string pointsNote;
	float nextNews;
	bool processing;

	internal BankReplay Current => replay != null && replay.Started ? replay : null;
	internal DailyEvents Events => delivery.Today;
	public int DayCount => replay?.DayCount ?? 0;
	public int DayNumber => replay?.DayNumber ?? 0;
	public string Outcome { get; private set; }
	public bool Simulating { get; private set; }
	public event Action DayChanged;

	/// <summary>A new day settles its points before anything else may fill the vaults.</summary>
	internal bool OwesPoints => isActiveAndEnabled && !Simulating && DayCount > 0
		&& (loadedDate < DateTime.Today || news.HasPoints);

	bool IsCityInView => isActiveAndEnabled && GameHandler.Instance != null && !CityInterior.IsOpen;

	IEnumerator Start()
	{
		if (!TryGetComponent(out CPRAccountData account))
			yield break;
		replay = new BankReplay(new AccountLedger(account), (decimal)weeklyUsableAmount, pointsPerDay);
		if (DayCount == 0)
			yield break;

		// Shops, houses and the meteor siren register in their Start methods.
		yield return null;
		while (Saving.CitySaver.IsLoading)
			yield return null;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
		if (GameHandler.Instance != null && TryCommandLineDay())
			yield break;
#endif
		var interval = new WaitForSecondsRealtime(.5f);
		float last = Time.time;
		while (true)
		{
			float elapsed = Time.time - last;
			last = Time.time;
			if (loadedDate == default ? IsCityInView || BankDialog.IsOpen : IsCityInView && Application.isFocused)
				LoadToday(DateTime.Today);
			if (IsCityInView && !news.IsEmpty && Time.time >= nextNews)
				TellNext();
			else if (CanPlayEvents && delivery.Due(elapsed))
				DeliverEvent();
			yield return interval;
		}
	}

	bool CanPlayEvents => IsCityInView && news.IsEmpty && !Simulating && Application.isFocused
		&& Time.timeScale > 0f && !GodMode.Enabled && !GodMode.ProtectCity;

	void DeliverEvent()
	{
		string effect = delivery.Deliver(GameHandler.Instance, replay.SavingsShare);
		if (effect == null)
			return;
		Outcome = effect;
		DayChanged?.Invoke();
	}

	internal void SetLogin(bool login)
	{
		if (Current == null || Simulating || login == Events.LoggedIn)
			return;
		Events.SetLogin(login, replay.SavingsShare);
		DayChanged?.Invoke();
	}

	void LoadToday(DateTime date)
	{
		if (date <= loadedDate)
			return;
		loadedDate = date;
		nextNews = Time.time + FirstNewsSeconds;
		if (played.HasStarted && played.Covers(date))
		{
			replay.Seek(played.Number);
			if (Events.Positive == 0)
				delivery.Begin(replay.SavingsShare);
		}
		else
			CatchUp(played.NumbersUntil(date, DayCount), played.Next(date, DayCount));
		ShowDay();
	}

	/// <summary>Plays the next bank day right away, like a new real day would. False before the first day has been played.</summary>
	internal bool SkipDay()
	{
		if (Current == null || !played.HasStarted)
			return false;
		var next = played.Skip(DayCount);
		CatchUp(new[] { next.Number }, next);
		nextNews = Time.time;
		ShowDay();
		return true;
	}

	void ShowDay()
	{
		if (Current == null)
			return;
		Simulating = false;
		DayChanged?.Invoke();
	}

	/// <summary>Missed transactions still affect the economy. Only days played get an event allocation.</summary>
	void CatchUp(IEnumerable<int> numbers, PlayedDay reached)
	{
		var days = new List<(int, BudgetEvent)>();
		var game = GameHandler.Instance;
		foreach (int day in numbers)
			if (replay.Seek(day))
			{
				days.Add((replay.Points, BudgetEvent.None));
				game.Mood.FeelBudget(replay.MoraleChange);
			}
		news.Add(days, AwardFor(game, replay.Morale, game.MeasureWealth()));
		delivery.Begin(replay.SavingsShare);
		played = reached;
		pointsNote = null;
		Outcome = BudgetEffects.StatusOf(replay);
	}

	static DailyAward AwardFor(GameHandler game, int morale, float wealth) => DailyAward.For(morale, wealth)
		+ DailyAward.OfInterest(Interest.On(game.gamePoints, game.Treasury.Bank))
		+ DailyAward.OfScience(PlanetDistricts.Current?.Orbit.Stations.Laboratories ?? 0);

	/// <summary>What a new day would bring if nothing changed. Null before the first day.</summary>
	internal int? NextAward => Current == null || GameHandler.Instance == null ? null
		: AwardFor(GameHandler.Instance, Current.Morale, GameHandler.Instance.CityWealth).Total;

	void TellNext()
	{
		nextNews = Time.time + NewsSeconds;
		var game = GameHandler.Instance;
		if (news.IsAwardNext)
			GiveAward(game);
		else if (news.TakePoints() is var points && points != 0)
			NotePoints(BudgetEffects.GivePoints(game, points));
		else
			Outcome = BudgetEffects.Join(Play(news.TakeEvent(), game), pointsNote);
		DayChanged?.Invoke();
	}

	static string Play(BudgetEvent happening, GameHandler game) => BudgetEffects.Start(happening, game);

	void GiveAward(GameHandler game)
	{
		var award = news.TakeAward();
		int before = game.gamePoints;
		string received = BudgetEffects.GivePoints(game, award.Total);
		if (game.gamePoints > before)
			CityAudio.Current?.Feedback(CityCue.Coins);
		NotePoints($"Daily award {received}");
		AwardToast.Show(transform, award, received);
	}

	void NotePoints(string note)
	{
		pointsNote = BudgetEffects.Join(pointsNote, note);
		Outcome = BudgetEffects.Join(Outcome, note);
	}

	/// <summary>The morale on the day that was played last.</summary>
	internal int LastMorale() => replay != null && played.HasStarted && replay.Seek(played.Number) ? replay.Morale : 0;

	internal void Save(Saving.SavedValues to)
	{
		if (!played.HasStarted)
			return;
		played.Save(to);
		news.Save(to);
		delivery.Save(to);
		to.Set("outcome", Outcome);
		to.Set("pointsNote", pointsNote);
	}

	internal void Load(Saving.SavedValues from)
	{
		played = PlayedDay.Load(from).Believable(DateTime.Today);
		news.Load(from);
		delivery.Load(from);
		Outcome = from.Text("outcome");
		pointsNote = from.Text("pointsNote");
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	bool TryCommandLineDay()
	{
		var args = Environment.GetCommandLineArgs();
		int index = Array.IndexOf(args, "-simulateDay");
		if (index < 0)
			return false;
		if (index + 1 < args.Length && int.TryParse(args[index + 1], out int day) && Simulate(day))
			return true;
		Debug.LogWarning($"-simulateDay expects a day from 1 to {DayCount}.");
		return false;
	}

	public bool SimulateDay(int day)
	{
		if (!Application.isPlaying || !isActiveAndEnabled || Current == null || GameHandler.Instance == null ||
			(CityInterior.IsOpen && !BankDialog.IsOpen))
			return false;
		if (!Simulate(day))
			return false;
		loadedDate = DateTime.Today;
		return true;
	}

	/// <summary>Everything one day does, at once.</summary>
	bool Simulate(int day)
	{
		if (processing || !replay.Seek(day))
			return false;
		processing = true;
		try
		{
			Simulating = true;
			Saving.CitySaver.Stop("a bank day was simulated");
			news.Clear();
			Outcome = BudgetEffects.Apply(GameHandler.Instance, replay);
			DayChanged?.Invoke();
			return true;
		}
		finally
		{
			processing = false;
		}
	}
#endif
}
