using Saving;
using UnityEngine;

public partial class Building_Normal_Service
{
	private protected override void SaveUpgrades(SavedValues to)
	{
		to.Set("money", moneyAmount);
		Stock.Save(to, Time.time);
	}

	private protected override void LoadUpgrades(SavedValues from)
	{
		moneyAmount = from.Number("money", moneyAmount);
		Stock.Load(from, Time.time);
		// Its worker is still on the way.
		StayInService();
	}
}
