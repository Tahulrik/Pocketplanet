using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;

// A station that sends its own crew.
public abstract partial class EmergencyStation : Building_PublicService, ICoversBuildings, IStartsSmall
{
	const float ResponseSpeed = 2f;
	const float RecheckInterval = 1f;

	static readonly List<EmergencyStation> stations = new();

	[SerializeField] Sprite fullFront;

	readonly StationCore core = new();
	readonly StationFleet fleet = new();
	UpgradeWork work;
	StationModule? pendingModule;
	CrewRoster roster;
	int crewSize;
	float recheck;

	protected abstract List<GameObject> Resting { get; }
	protected abstract CitizenBehaviour CreateCrewMember(GameObject person);

	/// <summary>Those who stay inside for a while. Null for a station that takes nobody in.</summary>
	internal virtual StationGuests Guests => null;

	internal static IReadOnlyList<EmergencyStation> All => stations;
	internal abstract Special.SpecialType Uniform { get; }
	internal override int Posts => MaxWorkers;
	internal override bool StaffStaysOnDuty => true;
	internal override int UpgradeSteps => base.UpgradeSteps + (IsUpgraded ? 1 : 0);
	internal Citizen_Civilian ResidentBehind(GameObject member) => Roster.WorkerFor(member);
	internal override bool CanRelease(Citizen_Civilian worker) => !Roster.IsOut(worker);
	CrewRoster Roster => roster ??= new CrewRoster(this);

	internal float ServiceRange => core.Range;
	private protected virtual float DriveRange => StationFleet.DriveRange;

	string ICoversBuildings.Cover => Cover;
	bool ICoversBuildings.Covers(Building building) => LooksAfter(building);
	private protected abstract string Cover { get; }
	private protected virtual bool LooksAfter(Building building) => BuildingNeeds.UsesUtilities(building);

	ArcRange IHasRange.ReachedFrom(float arc) =>
		fleet.Has(StationModule.Helipad) ? ArcRange.Centered(arc, Reach.Frame.Circumference, Reach.Frame.Circumference)
		: fleet.Has(StationModule.Garage) ? Reach.Roads.Within(arc, DriveRange)
		: Reach.Land.Within(arc, ServiceRange);

	internal bool IsUpgraded => core.IsUpgraded;
	public bool IsSmall => core.StartedSmall && !core.IsUpgraded;
	internal override IWorkInProgress Work => work != null ? work : base.Work;
	internal float? WorkProgress => work != null ? work.Progress : null;
	internal StationFleet Fleet => fleet;

	/// <summary>What it looks like after its next upgrade.</summary>
	Sprite NextFront => core.StartedSmall ? fullFront : StationFront.TallerThan(fullFront);
	internal bool CanAddModule => core.IsUpgraded && fleet.HasRoom && Ready && !IsOnFire && !IsUnderWork;

	/// <summary>Whose colours its vehicles wear.</summary>
	internal abstract string Livery { get; }

	internal virtual ModuleOffer Offer(StationModule module) => module == StationModule.Garage
		? new ModuleOffer("Garage", "The crew drives, and reaches further", Livery + "Car")
		: new ModuleOffer("Helipad", "The crew flies anywhere on the planet", Livery + "Helicopter");

	/// <summary>What comes with a new garage or helipad. It is kept on the deck, or out of sight without one.</summary>
	internal virtual StationVehicle Equip(StationModule module, Transform deck)
	{
		var picture = Offer(module).Picture;
		var vehicle = Vehicle.Create(module == StationModule.Helipad ? VehicleModel.Helicopter(picture) : VehicleModel.Car(picture));
		vehicle.BelongsTo(transform, deck);
		return vehicle;
	}

	internal bool CanUpgradeCore => !core.IsUpgraded && Ready && !IsOnFire && !IsUnderWork;

	protected bool HasFreeCrew => IsOperational && (LabourMarket.StaffNeeded
		? Roster.HasFreeWorker
		: Resting.Count > 0 || crewSize < MaxWorkers);

	protected override void OnEnable()
	{
		base.OnEnable();
		stations.Add(this);
		OnDestroyed += GiveUp;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		stations.Remove(this);
		OnDestroyed -= GiveUp;
	}

	/// <summary>Whether there is a bed or cell for them, if they need one. Crew looking for a next job is not in its own way.</summary>
	internal virtual bool HasRoomFor(Component target, CitizenBehaviour asking = null) => true;

	/// <summary>Whether a crew could set out for them right now.</summary>
	internal bool Serves(Component target) => CrewRoute.Find(this, fleet, target).Exists;

	internal bool TryUpgradeCore(GameHandler payer)
	{
		if (!CanUpgradeCore || payer == null || payer.gamePoints < StationCore.UpgradeCost)
			return false;
		payer.SpendGamePoint(StationCore.UpgradeCost);
		BeginCoreUpgrade();
		return true;
	}

	void BeginCoreUpgrade()
	{
		work = UpgradeWork.Begin(this, WorkTimes.StationCore, EndCoreUpgrade);
		RefreshActions();
	}

	void EndCoreUpgrade(bool completed)
	{
		work = null;
		if (completed)
			EnlargeCore();
		RefreshActions();
		RefreshCondition();
	}

	internal bool TryAddModule(StationModule module, GameHandler payer)
	{
		if (!CanAddModule || payer == null || payer.gamePoints < StationFleet.ModuleCost)
			return false;
		payer.SpendGamePoint(StationFleet.ModuleCost);
		BeginModule(module);
		return true;
	}

	void BeginModule(StationModule module)
	{
		pendingModule = module;
		work = UpgradeWork.Begin(this, WorkTimes.StationModule, completed => EndModule(module, completed));
		RefreshActions();
	}

	void EndModule(StationModule module, bool completed)
	{
		work = null;
		pendingModule = null;
		if (completed)
			fleet.Add(module, StationModules.Build(this, module, fleet.Count));
		RefreshActions();
	}

	/// <summary>As big as what comes out from behind it.</summary>
	internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade && !core.IsUpgraded
		? WorkScaffold.Raise(this, purpose, NextFront)
		: base.RaiseCover(purpose);

	void StartFull()
	{
		core.StartFull();
		StationFront.Show(this, fullFront);
	}

	void EnlargeCore()
	{
		core.Upgrade();
		MaxHealth += StationCore.UpgradeHealth;
		Health += StationCore.UpgradeHealth;
		DamageReduction = StationCore.UpgradeProtection;
		StationFront.Show(this, NextFront);
	}

	// A call is announced once. Checking again picks up the ones nobody was free to answer.
	protected override void Update()
	{
		base.Update();
		if (Ready)
			Guests?.Tick(Time.deltaTime);
		else
			Guests?.Evacuate();
		fleet.Settle(Resting);
		recheck += Time.deltaTime;
		if (recheck < RecheckInterval)
			return;
		recheck = 0;
		Roster.Settle(Resting);
		if (HasFreeCrew)
			ResumeService();
	}

	// Guests leave before the building takes its crew along.
	void GiveUp(GameObject lost)
	{
		if (lost != gameObject)
			return;
		Guests?.Evacuate();
		fleet.Retire();
	}

	protected virtual GameObject TakeCrewMember()
	{
		Roster.Settle(Resting);
		GameObject member;
		if (Resting.Count == 0)
			member = Recruit();
		else
		{
			member = Resting[0];
			Resting.RemoveAt(0);
		}
		if (LabourMarket.StaffNeeded)
			Roster.SendOut(member);
		return member;
	}

	GameObject Recruit()
	{
		var person = Instantiate(personPrefab, transform.position, Quaternion.identity);
		var member = CreateCrewMember(person);
		member.HomeBuilding = this;
		member.RunningSpeed = ResponseSpeed;
		WorldObjects.People.Add(member);
		WorldObjects.Targets.Add(person);
		Inhabitants.Add(person);
		crewSize++;
		return person;
	}
}
