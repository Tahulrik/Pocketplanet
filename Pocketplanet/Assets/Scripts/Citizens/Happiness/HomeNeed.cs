using Buildings;
using Saving;
using UnityEngine;

namespace Citizens
{
	internal enum HomeTrouble { None, CantPayRent, HadBetterHome }

	/// <summary>Whether somebody can live in their home: the work of its residents has to pay for it, and it has to be as good as one they lost.</summary>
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
			// Everybody can afford a home that was never upgraded.
			if (level > 1 && level > Mathf.Max(earned, WealthStanding.HomeLimit(home) ?? 0))
				return HomeTrouble.CantPayRent;
			return level < Mathf.Min(lostLevel, earned) ? HomeTrouble.HadBetterHome : HomeTrouble.None;
		}

		internal static string Describe(HomeTrouble trouble) => trouble == HomeTrouble.CantPayRent ? "Can't pay the rent" : "Had a better home before";

		internal void Save(SavedValues to) => to.Set(Lost, lostLevel);

		internal void Load(SavedValues from) => lostLevel = from.Whole(Lost);
	}
}
