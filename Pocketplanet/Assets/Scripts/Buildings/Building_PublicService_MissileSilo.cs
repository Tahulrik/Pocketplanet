using UnityEngine;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

public partial class Building_PublicService_MissileSilo : Building_PublicService, IDeepFoundation {

	internal const int PartCost = 3;
	internal const int CoreUpgradeCost = UpgradePrice.SecondLevel;
	internal const int RocketCost = 3;
	internal const int SpaceplaneCost = 6;

	public GameObject missilePrefab;

	internal SiloSlots Slots { get; } = new SiloSlots();
	internal MissileStock Missiles => missiles ??= new MissileStock(Slots);
	internal bool CanFire => IsOperational && Missiles.Count > 0;
	internal bool CanRefill => CanBuild && Missiles.Missing > 0;
	internal bool HasLauncher => Slots.Has(SiloPart.Missiles);
	internal bool HasPad => Slots.Has(SiloPart.RocketPad);
	internal bool CanInstall => CanBuild && Slots.HasRoom;
	internal bool CanUpgradeCore => CanBuild && !Slots.IsExpanded;
	internal RocketYard Rockets => Pads.Yard;
	internal bool CanBuildRocket => CanBuild && Rockets.HasFreePad;
	internal bool CanFitSpaceplane => CanBuild && Rockets.HasFreePad && PlanetDistricts.Current != null;
	internal bool CanLaunch => IsOperational && CanBuild && Rockets.HasFinished;
	RocketPads Pads => pads ??= new RocketPads(this, Slots);
	bool CanBuild => Ready && !IsOnFire && !IsUnderRepair;

	MissileStock missiles;
	RocketPads pads;
	readonly SiloDoors[] doors = new SiloDoors[SiloSlots.Capacity];
	readonly Spaceport[] ports = new Spaceport[SiloSlots.Capacity];
	int lastLauncher = -1;

	/// <summary>A plane finds its way back to the pad it left from.</summary>
	internal override bool CanLeaveNow
	{
		get
		{
			foreach (var port in ports)
				if (port is { InTheAir: true })
					return false;
			return true;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable ();

		MeteorHandler.MeteorFired += AnswerMeteor;
		PlanetDistricts.Current?.Orbit.Register(this);
	}

	protected override void OnDisable()
	{
		base.OnDisable ();

		MeteorHandler.MeteorFired -= AnswerMeteor;
		PlanetDistricts.Current?.Orbit.Remove(this);
		if (gameObject.scene.isLoaded)
			ClosePorts();
	}

	protected override void Update()
	{
		base.Update();
		if (CanBuild && Pads.Advance(Time.deltaTime))
			RefreshCondition();
		if (Ready)
			foreach (var port in ports)
				port?.Tick(Time.deltaTime);
		else
			ClosePorts();
	}

	void ClosePorts()
	{
		foreach (var port in ports)
			port?.Close();
	}

	internal Spaceport PortFor(CitizenBehaviour person)
	{
		foreach (var port in ports)
			if (port != null && port.Accepts(person))
				return port;
		return null;
	}

	internal string DescribePlanes()
	{
		string planes = "";
		foreach (var port in ports)
			if (port != null)
				planes += $"\n{port.Describe()}";
		return planes;
	}

	internal bool TryFitSpaceplane(GameHandler payer)
	{
		if (!CanFitSpaceplane || payer == null || payer.gamePoints < SpaceplaneCost)
			return false;
		int slot = Rockets.FreePad;
		payer.SpendGamePoint(SpaceplaneCost);
		FitSpaceplane(slot);
		RefreshActions();
		return true;
	}

	void FitSpaceplane(int slot)
	{
		Slots.TryReplace(slot, SiloPart.SpaceplanePad);
		SiloParts.FitSpaceplane(this, slot);
		var districts = PlanetDistricts.Current;
		ports[slot] = new Spaceport(this, districts.Orbit, districts.Planet.Frame, slot);
	}

	internal bool TryBuildRocket(GameHandler payer)
	{
		if (!CanBuildRocket || payer == null || payer.gamePoints < RocketCost || !Pads.TryStart())
			return false;
		payer.SpendGamePoint(RocketCost);
		RefreshActions();
		return true;
	}

	internal void RefreshLoads()
	{
		if (Rockets.HasFinished)
			RefreshActions();
	}

	internal bool TryReleaseRocket(out RocketModel rocket)
	{
		rocket = null;
		if (!CanLaunch || !Pads.TryTake(out rocket))
			return false;
		RefreshActions();
		return true;
	}

	internal bool TryUpgradeCore(GameHandler payer)
	{
		if (!CanUpgradeCore || payer == null || payer.gamePoints < CoreUpgradeCost)
			return false;
		payer.SpendGamePoint(CoreUpgradeCost);
		OpenSecondBay();
		RefreshActions();
		return true;
	}

	void OpenSecondBay()
	{
		Slots.TryExpand();
		SiloParts.OpenBay(this, SiloSlots.Capacity - 1);
	}

	internal bool TryInstall(SiloPart part, GameHandler payer)
	{
		if (!CanInstall || payer == null || payer.gamePoints < PartCost)
			return false;
		payer.SpendGamePoint(PartCost);
		Install(part);
		if (part == SiloPart.Missiles)
			ResumeService();
		RefreshActions();
		return true;
	}

	void Install(SiloPart part)
	{
		int slot = Slots.Parts.Count;
		Slots.TryAdd(part);
		if (part == SiloPart.RocketPad)
			SiloParts.MountPad(this, slot);
		else
		{
			var hatch = SiloParts.MountHatch(this, slot);
			doors[slot] = SiloDoors.Create(hatch, GetComponent<RowDepthStyle>());
			SiloRack.Mount(this, hatch, Slots.Count(SiloPart.Missiles) - 1);
			Missiles.AddLauncher();
		}
	}

	internal bool TryRefill(GameHandler payer)
	{
		if (!CanRefill || payer == null || payer.gamePoints < Missiles.RefillPrice)
			return false;
		payer.SpendGamePoint(Missiles.RefillPrice);
		Missiles.Refill();
		ResumeService();
		RefreshActions();
		return true;
	}

	protected override void ResumeService()
	{
		foreach (var meteor in FindObjectsByType<MeteorImpact>())
			if (!meteor.isDestroyed)
				MissileDefence.Answer(meteor);
	}

	void AnswerMeteor(GameObject meteor) => MissileDefence.Answer(meteor.GetComponent<MeteorImpact>());

	internal void Fire(MeteorImpact target)
	{
		if (!CanFire || !Missiles.TryTake())
			return;
		lastLauncher = NextLauncher;
		doors[lastLauncher].OpenFor(Time.time + MissileCourse.Countdown);
		Instantiate (missilePrefab, ShaftPoint(lastLauncher), transform.rotation).GetComponent<MissileBehaviour> ()
			.Prepare(this, target, lastLauncher);
		RefreshCondition();
	}

	int NextLauncher => Slots.Next(SiloPart.Missiles, lastLauncher);

	internal Vector2 NextShaft => ShaftPoint(NextLauncher);

	internal Vector2 ShaftPoint(int slot) => SiloParts.ShaftPoint(Facade, slot);
}
