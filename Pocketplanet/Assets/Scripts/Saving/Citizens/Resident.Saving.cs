using Buildings;
using Citizens.Actions;
using Saving;
using UnityEngine;

namespace Citizens
{
	public partial class Citizen_Civilian
	{
		const float WakingShare = .4f;

		/// <summary>Set until a loaded resident has been told what they were doing.</summary>
		internal bool AwaitsSavedState { get; set; }

		internal void Save(SavedValues to)
		{
			to.Set("health", stats.Health);
			to.Set("money", stats.MoneyAmount);
			to.Set("rest", Mathf.Max(0f, RestedAt - Time.time));
			to.Set("errands", errands);
			to.Set("atHome", inBuilding && CurrentAction is HomeVisit);
			to.Set("onDuty", Job is { AtWork: true });
			mood.Save(to);
			Needs.Save(to);
		}

		internal void Load(SavedValues from)
		{
			AwaitsSavedState = false;
			stats.MoneyAmount = from.Number("money", stats.MoneyAmount);
			RestedAt = Time.time + from.Number("rest");
			errands = from.Whole("errands");
			mood.Load(from);
			Needs.Load(from);
			LoadHealth(from);
		}

		// Whoever had fainted has come round.
		void LoadHealth(SavedValues from)
		{
			float health = from.Number("health", stats.MaxHealth);
			stats.Health = Mathf.Min(health > 0f ? health : stats.MaxHealth * WakingShare, stats.MaxHealth);
			stats.CheckHealthStatus();
			stats.CallForHelp();
		}

		/// <summary>Goes back inside, for those who were at work or at home.</summary>
		internal void Resume(SavedValues from)
		{
			if (from.Flag("onDuty") && Job?.Commute() is { } work)
				CurrentAction = work;
			else if (from.Flag("atHome") && HomeBuilding is Building_Normal_Residence { IsOperational: true, IsOnFire: false } home)
				Visit(home);
		}
	}
}
