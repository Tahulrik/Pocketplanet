using Buildings;
using PocketPlanet.Planet;

public partial class Building_PublicService_MissileSilo
{
	UpgradeWork work;
	SiloUpgrade underway;
	int bayUnderWork;

	internal override IWorkInProgress Work => work != null ? work : base.Work;
	internal bool CanInstall => CanUpgrade && Slots.HasRoom;
	internal bool CanUpgradeCore => CanUpgrade && !Slots.IsExpanded;
	internal bool CanFitSpaceplane => CanUpgrade && Rockets.HasFreePad && PlanetDistricts.Current != null;
	bool CanUpgrade => CanBuild && !IsUnderWork;
	bool IsRebuildingPad => work != null && underway == SiloUpgrade.Spaceplane;

	internal static float SecondsFor(SiloUpgrade upgrade) => upgrade switch
	{
		SiloUpgrade.SecondBay => WorkTimes.SiloBay,
		SiloUpgrade.Spaceplane => WorkTimes.Spaceplane,
		_ => WorkTimes.SiloPart
	};

	internal static SiloUpgrade ToInstall(SiloPart part) =>
		part == SiloPart.Missiles ? SiloUpgrade.Missiles : SiloUpgrade.RocketPad;

	internal bool TryUpgradeCore(GameHandler payer) =>
		CanUpgradeCore && TryBegin(SiloUpgrade.SecondBay, SiloSlots.Capacity - 1, CoreUpgradeCost, payer);

	internal bool TryInstall(SiloPart part, GameHandler payer) =>
		CanInstall && TryBegin(ToInstall(part), Slots.Parts.Count, PartCost, payer);

	internal bool TryFitSpaceplane(GameHandler payer) =>
		CanFitSpaceplane && TryBegin(SiloUpgrade.Spaceplane, Rockets.FreePad, SpaceplaneCost, payer);

	bool TryBegin(SiloUpgrade upgrade, int bay, int cost, GameHandler payer)
	{
		if (payer == null || payer.gamePoints < cost)
			return false;
		payer.SpendGamePoint(cost);
		Begin(upgrade, bay);
		return true;
	}

	void Begin(SiloUpgrade upgrade, int bay)
	{
		underway = upgrade;
		bayUnderWork = bay;
		work = UpgradeWork.Begin(this, SecondsFor(upgrade), End);
		RefreshActions();
		RefreshCondition();
	}

	void End(bool completed)
	{
		work = null;
		if (!completed)
			return;
		Complete();
		RefreshActions();
		RefreshCondition();
	}

	void Complete()
	{
		switch (underway)
		{
			case SiloUpgrade.SecondBay:
				OpenSecondBay();
				break;
			case SiloUpgrade.Spaceplane:
				FitSpaceplane(bayUnderWork);
				break;
			case SiloUpgrade.RocketPad:
				Install(SiloPart.RocketPad);
				break;
			default:
				Install(SiloPart.Missiles);
				ResumeService();
				break;
		}
	}

	/// <summary>Only hides the bay it changes, so the other one is seen firing.</summary>
	internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) =>
		purpose == ScaffoldPurpose.Upgrade
			? SiloParts.RaiseBayCover(this, bayUnderWork, purpose)
			: base.RaiseCover(purpose);
}
