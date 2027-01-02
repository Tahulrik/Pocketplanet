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

	readonly StationFleet fleet = new();
	UpgradeWork work;
	StationModule? pendingModule;
	CrewRoster roster;
	StationModules parts;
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
	internal Citizen_Civilian ResidentBehind(GameObject member) => Roster.WorkerFor(member);
	internal override bool CanRelease(Citizen_Civilian worker) => !Roster.IsOut(worker);
	CrewRoster Roster => roster ??= new CrewRoster(this);

	internal float ServiceRange => LevelRules.At(LevelRules.StationRange, Level);
	private protected virtual float DriveRange => StationFleet.DriveRange;

	bool ICoversBuildings.Covers(Building building) => LooksAfter(building);
	private protected virtual bool LooksAfter(Building building) => BuildingNeeds.UsesUtilities(building);

	ArcRange IHasRange.ReachedFrom(float arc) =>
		fleet.Has(StationModule.Helipad) ? ArcRange.Centered(arc, Reach.Frame.Circumference, Reach.Frame.Circumference)
		: fleet.Has(StationModule.Garage) ? Reach.Roads.Within(arc, DriveRange)
		: Reach.Land.Within(arc, ServiceRange);

	/// <summary>How far it would reach with its next level. A vehicle takes the crew further than they ever go on foot.</summary>
	internal ArcRange? NextReach(float arc) => fleet.Count > 0 ? null
		: Reach.Land.Within(arc, LevelRules.At(LevelRules.StationRange, Level + 1));

	internal int Level { get; private set; } = 1;
	public bool IsSmall => Level == 1;
	internal bool IsUpgraded => !IsSmall;
	internal override IWorkInProgress Work => work != null ? work : base.Work;
	internal float? WorkProgress => work != null ? work.Progress : null;
	internal StationFleet Fleet => fleet;

	Sprite NextFront => StationFront.At(fullFront, Level + 1);
	StationModules Parts => parts ??= new StationModules(this);
	internal bool HasPlaceFor(StationModule module) => fleet.HasPlaceFor(module, Level);
	internal bool CanAddModule(StationModule module) => HasPlaceFor(module) && Ready && !IsOnFire && !IsUnderWork;
	internal bool HasUpgrades => Level < LevelRules.Highest || HasPlaceFor(StationModule.Garage) || HasPlaceFor(StationModule.Helipad);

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

	internal bool CanUpgradeCore => Level < LevelRules.Highest && Ready && !IsOnFire && !IsUnderWork;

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
		if (!CanUpgradeCore || !UpgradePrice.CanPay(payer, LevelRules.PriceOf(Level + 1)))
			return false;
		UpgradePrice.Pay(payer, LevelRules.PriceOf(Level + 1));
		BeginCoreUpgrade();
		return true;
	}

	void BeginCoreUpgrade()
	{
		work = UpgradeWork.Begin(this, LevelRules.SecondsFor(Level + 1), EndCoreUpgrade);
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
		if (!CanAddModule(module) || !UpgradePrice.CanPay(payer, StationFleet.ModuleCost))
			return false;
		UpgradePrice.Pay(payer, StationFleet.ModuleCost);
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
			fleet.Add(module, Parts.Build(module));
		RefreshActions();
	}

	/// <summary>As big as what comes out from behind it.</summary>
	internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade && pendingModule == null
		? WorkScaffold.Raise(this, purpose, NextFront)
		: base.RaiseCover(purpose);

	void EnlargeCore()
	{
		MaxHealth += LevelRules.HealthPerLevel;
		Health += LevelRules.HealthPerLevel;
		ShowLevel(Level + 1);
	}

	void ShowLevel(int level)
	{
		Level = level;
		DamageReduction = LevelRules.At(LevelRules.StationProtection, level);
		StationFront.Show(this, StationFront.At(fullFront, level));
		Parts.Refit();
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

	protected void AnswerOutbreak()
	{
		if (!HasFreeCrew || ZombieSickness.Nearest(transform.position, float.PositiveInfinity, this) is not { } target)
			return;
		var vehicle = this is CallStation ? CrewRoute.Find(this, Fleet, target).Vehicle : null;
		var officer = TakeCrewMember().GetComponent<CitizenBehaviour>();
		vehicle?.GiveTo(officer);
		officer.CurrentAction = new Citizens.Actions.SubdueZombie(officer, this, target);
	}

	internal void ReturnFromPatrol(CitizenBehaviour officer) => Resting.Add(officer.gameObject);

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
