using UnityEngine;

namespace Citizens.Jobs
{
	/// <summary>Where somebody is who belongs to a post, in a few words.</summary>
	internal static class WorkerStatus
	{
		public static string Of(Citizen_Civilian person, JobPost post)
		{
			if (person == null || person.stats == null)
				return "";
			if (person.stats.CurrentStatus == Status.Incapacitated)
				return "Fainted";
			if (person.stats.CurrentStatus == Status.Arrested)
				return "In custody";
			if (person.CurrentAction is SpaceTrip && person.Job is not { AtWork: true })
				return "In space";
			if (!post.Employs(person))
				return Absence(person, post);
			string overtime = person.Job.Penalty > 0 ? " · Overworked" : "";
			return (person.Job.AtWork ? "On shift" : "On the way") + overtime;
		}

		static string Absence(Citizen_Civilian person, JobPost post)
		{
			if (person.stats.CurrentStatus == Status.Injured)
				return "Injured";
			if (person.Job is { Place: not null } other)
				return $"Still at: {SelectionNameplate.BuildingName(other.Place)}";
			if (Time.time < person.RestedAt)
				return "Off shift · Resting";
			return Reach.Connected(person, post.Place) ? "Off shift" : "No way to get there";
		}

		public static string WorkOf(Citizen_Civilian person) =>
			person.KeptAt is { } kept ? $"Kept at: {SelectionNameplate.BuildingName(kept.Place)}"
			: person.Job is { Place: not null } job ? $"Works at: {SelectionNameplate.BuildingName(job.Place)}" : "No job";
	}
}
