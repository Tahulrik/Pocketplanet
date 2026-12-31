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
			string state = staff.AnyoneAtWork ? $"Staff {staff.Present} / {staff.Posts.Count}" : IsHired(staff) ? "Waiting for staff" : "No employees";
			return $"\n{state} · Pays {JobRules.PayFor(building):0}";
		}

		public static string Of(Citizen_Civilian person)
		{
			if (person.Job is not { Place: not null } job)
				return "\nNo job";
			string overtime = job.Penalty > 0 ? $" · Overworked −{job.Penalty}" : "";
			return $"\n{(job.AtWork ? "At work" : "Works")}: {SelectionNameplate.BuildingName(job.Place)}{overtime}";
		}

		static bool IsHired(Staff staff)
		{
			foreach (var post in staff.Posts)
				if (!post.IsOpen)
					return true;
			return false;
		}
	}
}
