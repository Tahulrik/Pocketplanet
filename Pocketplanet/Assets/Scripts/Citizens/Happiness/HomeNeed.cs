using Buildings;
using Saving;
using UnityEngine;

namespace Citizens
{
	internal enum HomeTrouble { None, JobTooLow, HadBetterHome }

	/// <summary>Whether somebody is content with their home: one of its residents needs work of its level, and it has to be as good as one they lost.</summary>
	internal sealed class HomeNeed
	{
		const string Lost = "lostHomeLevel";

		readonly Citizen_Civilian person;
		int lostLevel;

		internal HomeNeed(Citizen_Civilian person) => this.person = person;

		internal void NoteLoss(Building_Normal_Residence home) => lostLevel = Mathf.Max(lostLevel, home.Rooms.HighestLevel);

		internal HomeTrouble Notice()
		{
			if (person.HomeBuilding is not Building_Normal_Residence home || home == null)
				return HomeTrouble.None;
			if (home.Rooms.HighestLevel >= lostLevel)
				lostLevel = 0;
			return TroubleIn(home);
		}

		internal HomeTrouble TroubleIn(Building_Normal_Residence home)
		{
			int level = home.Rooms.HighestLevel;
			int earned = person.Wealth.Level;
			// A home that was never upgraded needs no job.
			if (level > 1 && level > Mathf.Max(earned, WealthStanding.HomeLimit(home) ?? 0))
				return HomeTrouble.JobTooLow;
			return level < Mathf.Min(lostLevel, earned) ? HomeTrouble.HadBetterHome : HomeTrouble.None;
		}

		internal static string Describe(HomeTrouble trouble) => trouble == HomeTrouble.JobTooLow ? "Job level too low for home" : "Had a better home before";

		internal void Save(SavedValues to) => to.Set(Lost, lostLevel);

		internal void Load(SavedValues from) => lostLevel = from.Whole(Lost);
	}
}
