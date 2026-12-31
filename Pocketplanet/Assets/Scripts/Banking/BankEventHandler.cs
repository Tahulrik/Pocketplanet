using System;
using System.Collections;
using UnityEngine;

public sealed class BankEventHandler : MonoBehaviour
{
	[SerializeField] int pointsPerDay = 3;
	[SerializeField] float weeklyUsableAmount = 6000;

	BankReplay replay;
	DateTime loadedDate;
	bool processing;

	internal BankReplay Current => replay != null && replay.Started ? replay : null;
	public int DayCount => replay?.DayCount ?? 0;
	public int DayNumber => replay?.DayNumber ?? 0;
	public string Outcome { get; private set; }
	public bool Simulating { get; private set; }
	public event Action DayChanged;

	IEnumerator Start()
	{
		if (!TryGetComponent(out CPRAccountData account))
			yield break;
		replay = new BankReplay(new AccountLedger(account), (decimal)weeklyUsableAmount, pointsPerDay);
		if (DayCount == 0)
			yield break;

		// Shops, houses and the meteor siren register in their Start methods.
		yield return null;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
		if (GameHandler.Instance != null && TryCommandLineDay())
			yield break;
#endif
		var interval = new WaitForSecondsRealtime(1);
		while (true)
		{
			if (isActiveAndEnabled && GameHandler.Instance != null && !CityInterior.IsOpen &&
				(loadedDate == default || Application.isFocused))
				LoadToday(DateTime.Today);
			yield return interval;
		}
	}

	void LoadToday(DateTime date)
	{
		if (date <= loadedDate)
			return;
		loadedDate = date;
		Apply(PlayedDay.Load(date, DayCount), false);
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	bool TryCommandLineDay()
	{
		var args = Environment.GetCommandLineArgs();
		int index = Array.IndexOf(args, "-simulateDay");
		if (index < 0)
			return false;
		if (index + 1 < args.Length && int.TryParse(args[index + 1], out int day) && Apply(day, true))
			return true;
		Debug.LogWarning($"-simulateDay expects a day from 1 to {DayCount}.");
		return false;
	}

	public bool SimulateDay(int day)
	{
		if (!Application.isPlaying || !isActiveAndEnabled || Current == null || GameHandler.Instance == null ||
			(CityInterior.IsOpen && !BankDialog.IsOpen))
			return false;
		if (!Apply(day, true))
			return false;
		loadedDate = DateTime.Today;
		return true;
	}
#endif

	bool Apply(int day, bool simulation)
	{
		if (processing || !replay.Seek(day))
			return false;
		processing = true;
		try
		{
			Simulating = simulation;
			Outcome = BudgetEffects.Apply(GameHandler.Instance, replay);
			DayChanged?.Invoke();
			return true;
		}
		finally
		{
			processing = false;
		}
	}
}
