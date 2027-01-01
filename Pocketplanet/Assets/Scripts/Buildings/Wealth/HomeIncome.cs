using Citizens;
using Citizens.Jobs;

namespace Buildings
{
	/// <summary>Who in a home earns money. That is what makes a home wealthier, wherever the work is.</summary>
	internal static class HomeIncome
	{
		/// <summary>They earn from being hired until someone else takes over, so breaks and the way to work count too.</summary>
		public static int Earners(Building home)
		{
			int earners = 0;
			foreach (var person in home.Inhabitants)
				if (person != null && person.TryGetComponent<Citizen_Civilian>(out var resident) && Earns(resident))
					earners++;
			return earners;
		}

		static bool Earns(Citizen_Civilian resident) =>
			!LabourMarket.StaffNeeded || resident.Job is { } job && job.Place != null && job.Place.DoesBusiness;
	}
}
