using Buildings;

namespace Citizens.Jobs
{
	/// <summary>What the info texts say about work.</summary>
	internal static class StaffReport
	{
		public static string Of(Building building)
		{
			if (!LabourMarket.StaffNeeded || building.Staff is not { } staff || staff.Posts.Count == 0)
				return "";
			string state = staff.AnyoneAtWork ? $"Staff {staff.Present} / {staff.Posts.Count}" : staff.AnyoneHired ? "Waiting for staff" : "No employees";
			return $"\n{state}\nWorkers reach wealth level {WorkLevel.Of(building)}{RunsOn(building)}";
		}

		public static string Of(Citizen_Civilian person)
		{
			if (person.Job is not { Place: not null } job)
				return "\nNo job";
			string overtime = job.Penalty > 0 ? " · Overworked" : "";
			return $"\n{(job.AtWork ? "At work" : "Works")}: {SelectionNameplate.BuildingName(job.Place)}{overtime}";
		}

		/// <summary>A line about the next level of a workplace, or nothing where nobody will work then.</summary>
		public static string Promise(Building workplace, int level) =>
			workplace.Posts == 0 || workplace is UtilityPlant && float.IsInfinity(LevelRules.At(LevelRules.PlantReserve, level))
				? "" : $"Workers reach wealth level {level}\n";

		static string RunsOn(Building building) =>
			building is UtilityPlant { RunsOnFor: > 0f and var seconds } ? $"\nRuns on for {seconds:0} s" : "";
	}
}
