using Saving;

namespace Buildings
{
	public sealed partial class UtilityPlant
	{
		const string Unattended = "unattended";

		private protected override void SaveUpgrades(SavedValues to)
		{
			if (!float.IsInfinity(reserve))
				to.Set(Unattended, reserve);
		}

		// Plants in older saves never needed anybody, so they run until their first worker arrives.
		private protected override void LoadUpgrades(SavedValues from) => reserve = from.Number(Unattended, float.PositiveInfinity);
	}
}
