using System.Collections.Generic;
using UnityEngine;
using Buildings;
using Citizens.Actions;
using Citizens;
using PocketPlanet.Planet;

public partial class Building_PublicService_MissileSilo : Building_PublicService, IDeepFoundation {

	internal const int PartCost = 3;
	internal const int RocketCost = 3;
	internal const int SpaceplaneCost = 6;

	public GameObject missilePrefab;

	internal SiloSlots Slots { get; } = new SiloSlots();
	internal MissileStock Missiles => missiles ??= new MissileStock(Slots);
	internal bool CanFire => IsOperational && Missiles.Count > 0;
	internal bool CanRefill => CanBuild && Missiles.Missing > 0;
	internal bool HasLauncher => Slots.Has(SiloPart.Missiles);
	internal bool HasPad => Slots.Has(SiloPart.RocketPad);
	internal RocketYard Rockets => Pads.Yard;
	internal bool CanBuildRocket => CanBuild && !IsRebuildingPad && Rockets.HasFreePad;
	internal bool CanLaunch => IsOperational && CanBuild && Rockets.HasFinished;
	RocketPads Pads => pads ??= new RocketPads(this, Slots);
	bool CanBuild => Ready && !IsOnFire && !IsUnderRepair;

	MissileStock missiles;
	RocketPads pads;
	readonly SiloDoors[] doors = new SiloDoors[SiloSlots.Capacity];
	readonly Spaceport[] ports = new Spaceport[SiloSlots.Capacity];
	readonly List<GameObject> occupants = new();
	int lastLauncher = -1;

	/// <summary>Null until there is a spaceplane.</summary>
	internal SpaceLounge Lounge { get; private set; }
	internal override WaitingRoom WaitingRoom => Lounge?.Room;

	// Whoever sits in a plane is seen there, not in the building.
	internal override IReadOnlyList<GameObject> Occupants
	{
		get
		{
			if (Lounge == null)
				return PeopleInside;
			occupants.Clear();
			foreach (var person in PeopleInside)
				if (person != null && !IsOnPlane(person))
					occupants.Add(person);
			return occupants;
		}
	}

	bool IsOnPlane(GameObject person) => person.TryGetComponent<CitizenBehaviour>(out var citizen)
		&& citizen.CurrentAction is BoardPlane booking && !Lounge.Seats(booking);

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
			AdvancePlanes(Time.deltaTime);
		else
			ClosePorts();
	}

	void AdvancePlanes(float seconds)
	{
		Lounge?.Refresh();
		foreach (var port in ports)
			port?.Tick(seconds);
	}

	void ClosePorts()
	{
		Lounge?.Close();
		foreach (var port in ports)
			port?.Close();
		LoseCrew();
	}

	internal bool TryHitPlane(MeteorPath meteor)
	{
		foreach (var port in ports)
			if (port != null && port.TryHit(meteor))
				return true;
		return false;
	}

	internal string DescribePlanes()
	{
		string planes = Lounge == null ? "" : $"\nWaiting room {Lounge.Room.Taken} / {Lounge.Room.Places}";
		foreach (var port in ports)
			if (port != null)
				planes += $"\n{port.Describe()}";
		return planes;
	}

	void FitSpaceplane(int slot)
	{
		Slots.TryReplace(slot, SiloPart.SpaceplanePad);
		SiloParts.FitSpaceplane(this, slot);
		var districts = PlanetDistricts.Current;
		if (Lounge == null)
			OpenLounge(districts.Orbit);
		ports[slot] = new Spaceport(this, Lounge, districts.Orbit, districts.Planet.Frame, slot);
		Lounge.Add(ports[slot]);
	}

	void OpenLounge(OrbitFleet orbit)
	{
		Lounge = new SpaceLounge(this, orbit);
		Workplace ??= new WorkplaceRooms(this);
		Workplace.AddWaitingRoom();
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

	void OpenNextBay()
	{
		Slots.TryExpand();
		if (Slots.Bays == LevelRules.Highest)
			StationFront.Show(this, TallFront);
		SiloParts.OpenBay(this, Slots.Bays - 1);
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
