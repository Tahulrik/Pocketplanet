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
		bool HasJob => person.LastWorkplace is { } place && place != null && !place.IsAbandoned && place.Posts > 0;

		/// <summary>Only the player sends somebody to work that would cost their home a room level.</summary>
		public int LeastWork => person.HomeBuilding is Building_Normal_Residence home ? Mathf.Min(Level, home.LevelNeededFrom(person)) : 0;

		public bool Accepts(Building place) => WorkLevel.Of(place) >= LeastWork;

		public string Describe() => $"Wealth level {Level}";
	}
}
