using Citizens;
using Citizens.Jobs;

/// <summary>Lets the player choose where a citizen works.</summary>
internal static class JobActions
{
	/// <summary>The resident whose job it is. Crews on a call stand in for somebody on duty at their station.</summary>
	public static Citizen_Civilian ResidentBehind(CitizenBehaviour citizen)
	{
		if (!LabourMarket.StaffNeeded)
			return null;
		if (citizen is Citizen_Civilian resident)
			return resident;
		foreach (var station in EmergencyStation.All)
			if (station != null && station.ResidentBehind(citizen.gameObject) is { } worker && worker != null)
				return worker;
		return null;
	}

	public static ContextAction For(Citizen_Civilian resident) =>
		new ContextAction("Job", menu =>
		{
			if (CityJobMenu.Open(resident))
				menu.Close();
			else
				menu.ShowInfo("Not possible right now");
		}, closesMenu: false, icon: ActionIcons.Job);
}
