using Buildings;
using Saving;

public partial class Building_Normal_Service_Store
{
	private protected override void SaveUpgrades(SavedValues to)
	{
		base.SaveUpgrades(to);
		to.Set("branch", Branch.Path);
		to.Set("commitment", commitment.Path);
		to.Set("reinforcement", WorkplaceOnceKnown.HiddenReinforcement);
		if (conversion == null)
			return;
		to.Set("upcoming", Upcoming.Path);
		to.Set("conversion", UpgradeProgress);
	}

	private protected override void LoadUpgrades(SavedValues from)
	{
		base.LoadUpgrades(from);
		commitment = ShopUpgrade.At(from.Text("commitment"));
		var branch = ShopUpgrade.At(from.Text("branch"));
		if (branch != Branch)
			ChangeBranch(branch);
		WorkplaceOnceKnown.HiddenReinforcement = from.Whole("reinforcement", 1);
	}

	private protected override void ResumeWork(SavedValues from)
	{
		var next = ShopUpgrade.At(from.Text("upcoming"));
		if (next.Parent != Branch)
			return;
		Upcoming = next;
		conversion = UpgradeWork.Begin(this, Upcoming.WorkSeconds, EndUpgrade);
		conversion.Resume(from.Number("conversion"));
	}

	WorkplaceRooms WorkplaceOnceKnown
	{
		get
		{
			_ = InteriorRooms;
			return Workplace;
		}
	}
}
