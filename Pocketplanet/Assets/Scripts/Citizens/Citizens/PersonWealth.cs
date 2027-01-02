using Buildings;
using Citizens.Jobs;
using UnityEngine;

namespace Citizens
{
	/// <summary>How wealthy one resident is: always the level of their workplace, and 0 without a job.</summary>
	internal sealed class PersonWealth
	{
		readonly Citizen_Civilian person;

		public PersonWealth(Citizen_Civilian person) => this.person = person;

		public int Level => !LabourMarket.StaffNeeded ? 1 : HasJob ? WorkLevel.Of(person.LastWorkplace) : 0;

		// The end of a shift doesn't end the job.
		bool HasJob => person.LastWorkplace is { } place && place != null && !place.IsAbandoned && place.Posts > 0
			&& (person.Job != null || person.KeptAt != null || place.Staff is not { HasRoomForReturn: false });

		/// <summary>Also while they rest between two shifts.</summary>
		public bool HasJobElsewhere(Building place) => HasJob && person.LastWorkplace != place;

		/// <summary>Nobody who has a job is sent to work below the level of their home, except to a plant without workers.</summary>
		public int LeastWork => Mathf.Min(Level, HomeLevel);

		/// <summary>The work level their home needs from them.</summary>
		int HomeLevel => person.HomeBuilding is Building_Normal_Residence home ? home.LevelNeededFrom(person) : 0;

		public bool IsBelowHome => Level < HomeLevel;

		public bool SuitsHome(Building place) => WorkLevel.Of(place) >= HomeLevel;

		public bool Accepts(Building place) => WorkLevel.Of(place) >= LeastWork;

		public string Describe() => $"Wealth level {Level}";
	}
}
