using System;
using System.Collections;
using Buildings;
using Unity.Profiling;
using UnityEngine;

namespace Saving
{
	/// <summary>Continues the saved city when the game starts, and saves it often enough that closing the game loses nothing.</summary>
	internal sealed class CitySaver : MonoBehaviour
	{
		const float Interval = 30f;
		const float Soon = 2f;
		static readonly ProfilerMarker Collecting = new("Collect the city to save");
		static CitySaver current;

		CityFile file;
		CityWriter writer;
		CityArchive archive;
		SavedCity city;
		BankEventHandler bank;
		float untilSave = Interval;
		bool ready;

		/// <summary>True until the saved city stands. Nothing may change the city before.</summary>
		public static bool IsLoading { get; private set; }

		void Awake()
		{
			current = this;
			IsLoading = false;
			file = SaveLocation.File;
			if (file == null || !TryRead())
			{
				enabled = false;
				return;
			}
			writer = new CityWriter(file);
			if (city == null)
				return;
			IsLoading = true;
			ClearStartingTown();
		}

		bool TryRead()
		{
			try
			{
				city = file.Read();
				if (city == null)
					file.KeepFailed();
				return true;
			}
			catch (Exception problem)
			{
				// It may still be a good city, so this game must not replace it.
				Debug.LogException(problem);
				return false;
			}
		}

		static void ClearStartingTown()
		{
			foreach (var building in FindObjectsByType<Building>())
			{
				building.gameObject.SetActive(false);
				Destroy(building.gameObject);
			}
		}

		IEnumerator Start()
		{
			archive = new CityArchive(GameHandler.Instance);
			if (city != null)
				yield return Load();
			Listen();
			ready = true;
		}

		IEnumerator Load()
		{
			var load = new CityLoad();
			yield return archive.Restore(city, load);
			if (load.Failed)
				load.Attempt(file.KeepFailed);
			city = null;
			IsLoading = false;
		}

		void Listen()
		{
			GameHandler.PointsSpent += SaveSoon;
			GameHandler.PointsRecieved += SaveSoon;
			Building.OnDestroyed += SaveSoon;
			Building_ConstructionSite.Finished += SaveSoon;
			bank = FindAnyObjectByType<BankEventHandler>();
			if (bank != null)
				bank.DayChanged += SaveSoon;
		}

		void OnDestroy()
		{
			GameHandler.PointsSpent -= SaveSoon;
			GameHandler.PointsRecieved -= SaveSoon;
			Building.OnDestroyed -= SaveSoon;
			Building_ConstructionSite.Finished -= SaveSoon;
			if (bank != null)
				bank.DayChanged -= SaveSoon;
			if (current != this)
				return;
			current = null;
			IsLoading = false;
		}

		void SaveSoon(int points) => SaveSoon();
		void SaveSoon(GameObject building) => SaveSoon();
		void SaveSoon(Building building) => SaveSoon();
		void SaveSoon() => untilSave = Mathf.Min(untilSave, Soon);

		/// <summary>For trying things out that must not end up in the city, until the game starts again.</summary>
		public static void Stop(string reason)
		{
			if (current == null || !current.enabled)
				return;
			current.enabled = false;
			Debug.Log($"The city is no longer saved in this game: {reason}.");
		}

		void Update()
		{
			untilSave -= Time.unscaledDeltaTime;
			if (untilSave > 0f || !ready || writer.IsBusy)
				return;
			untilSave = Interval;
			if (TryCollect() is { } now)
				writer.Begin(now);
		}

		void OnApplicationPause(bool paused)
		{
			if (paused)
				SaveNow();
		}

		void OnApplicationQuit() => SaveNow();

		internal void SaveNow()
		{
			if (enabled && ready && TryCollect() is { } now)
				writer.WriteNow(now);
		}

		// A city that is missing something must not replace the one in the file.
		SavedCity TryCollect()
		{
			using var measured = Collecting.Auto();
			try
			{
				return archive.Collect();
			}
			catch (Exception problem)
			{
				Debug.LogException(problem);
				return null;
			}
		}
	}
}
