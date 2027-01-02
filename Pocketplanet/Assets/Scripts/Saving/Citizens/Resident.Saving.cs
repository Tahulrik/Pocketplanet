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
			Offences.Save(to, "crimeUses");
			Interventions.Save(to, "interventions");
			if (RetiredIdentity)
			{
				to.Set("retiredIdentity", true);
				if (stats.CurrentStatus == Status.Incapacitated)
					to.Set("faintedSeconds", stats.FaintedSeconds);
			}
			Sickness?.Save(to);
			to.Set("werewolf", Wolf != null);
			if (!RetiredIdentity && TryGetComponent<SecretIdentity>(out var hero) && hero.Valid)
			{
				to.Set(hero is VillainIdentity ? "villain" : "hero", true);
				to.Set("revealed", hero.Known);
			}
			to.Set("rest", Mathf.Max(0f, RestedAt - Time.time));
			to.Set("errands", errands);
			to.Set("atHome", inBuilding && CurrentAction is HomeVisit);
			to.Set("onDuty", Job is { AtWork: true });
			mood.Save(to);
			Needs.Save(to);
			HomeNeed.Save(to);
		}

		internal void Load(SavedValues from)
		{
			AwaitsSavedState = false;
			Offences.Load(from, "crimeUses");
			Interventions.Load(from, "interventions");
			RetiredIdentity = from.Flag("retiredIdentity");
			RestedAt = Time.time + from.Number("rest");
			errands = from.Whole("errands");
			mood.Load(from);
			Needs.Load(from);
			HomeNeed.Load(from);
			if (from.Whole("infection") > 0)
				ZombieSickness.Restore(this, from);
			else if (from.Flag("werewolf"))
				Wolf = new Werewolf(this);
			else if (from.Flag("villain"))
				VillainIdentity.Restore(this, from.Flag("revealed"));
			else if (from.Flag("hero"))
				HeroIdentity.Assign(this, from.Flag("revealed"));
			LoadHealth(from);
		}

		// An infected patient still needs a full hospital stay after loading.
		void LoadHealth(SavedValues from)
		{
			float health = from.Number("health", stats.MaxHealth);
			bool awaitingCare = RetiredIdentity && from.Has("faintedSeconds");
			stats.Health = Mathf.Min(health > 0f || Sickness != null || awaitingCare ? health : stats.MaxHealth * WakingShare, stats.MaxHealth);
			stats.CheckHealthStatus();
			if (awaitingCare)
				stats.ResumeFaint(from.Number("faintedSeconds"));
			else if (Sickness != null && from.Flag("knockedOut"))
				stats.Sedate();
			stats.CallForHelp();
		}

		/// <summary>Goes back inside, for those who were at work or at home.</summary>
		internal void Resume(SavedValues from)
		{
			if (from.Flag("onDuty") && Job is { Place: not null } job)
				job.Place.ResumeDuty(job);
			else if (from.Flag("atHome") && HomeBuilding is Building_Normal_Residence { IsOperational: true, IsOnFire: false } home)
				Visit(home);
		}
	}
}
