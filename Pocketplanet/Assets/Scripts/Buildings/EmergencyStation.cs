using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Jobs;
using UnityEngine;

// A station that sends its own crew. Every station hears a call; only the nearest one with someone free answers.
public abstract partial class EmergencyStation : Building_PublicService
{
	const float ResponseSpeed = 2f;
	const float RecheckInterval = 1f;

	static readonly List<EmergencyStation> stations = new();

	readonly StationCore core = new();
	readonly StationFleet fleet = new();
	UpgradeWork work;
	StationModule? pendingModule;
	Vehicle outbound;
	CrewRoster roster;
	int crewSize;
	float recheck;

	protected abstract List<GameObject> Resting { get; }
	protected abstract bool IsAnswered(GameObject target);
	protected abstract void Dispatch(GameObject target);
	protected abstract CitizenBehaviour CreateCrewMember(GameObject person);

	/// <summary>Those who stay inside for a while. Null for a station that takes nobody in.</summary>
	internal virtual StationGuests Guests => null;

	internal static IReadOnlyList<EmergencyStation> All => stations;
	internal abstract Special.SpecialType Uniform { get; }
	internal override int Posts => MaxWorkers;
	internal override bool StaffStaysOnDuty => true;
	internal override int UpgradeSteps => base.UpgradeSteps + (IsUpgraded ? 1 : 0);
	internal override bool CanRelease(Citizen_Civilian worker) => !Roster.IsOut(worker);
	CrewRoster Roster => roster ??= new CrewRoster(this);

	internal float ServiceRange => core.Range;
	internal bool IsUpgraded => core.IsUpgraded;
	internal override bool IsUnderWork => base.IsUnderWork || work != null;
	internal float? WorkProgress => work != null ? work.Progress : null;
	internal StationFleet Fleet => fleet;
	internal bool CanAddModule => core.IsUpgraded && fleet.HasRoom && Ready && !IsOnFire && !IsUnderWork;

	/// <summary>Whose colours its vehicles wear.</summary>
	internal abstract string Livery { get; }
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
		work = UpgradeWork.Begin(this, StationCore.UpgradeSeconds, EndCoreUpgrade);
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
		work = UpgradeWork.Begin(this, StationFleet.ModuleSeconds, completed => EndModule(module, completed));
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

	void EnlargeCore()
	{
		core.Upgrade();
		MaxHealth += StationCore.UpgradeHealth;
		Health += StationCore.UpgradeHealth;
		DamageReduction = StationCore.UpgradeProtection;
		StationFront.Enlarge(this);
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

	protected void Answer(GameObject target)
	{
		if (target == null || !HasFreeCrew || !HasRoomFor(target.transform))
			return;
		var route = CrewRoute.Find(this, fleet, target.transform);
		if (!route.Exists || IsAnswered(target) || QuickestStation(target) != this)
			return;
		outbound = route.Vehicle;
		Dispatch(target);
		outbound = null;
	}

	EmergencyStation QuickestStation(GameObject target)
	{
		EmergencyStation quickest = null;
		float seconds = float.PositiveInfinity;
		foreach (var station in stations)
		{
			if (station.GetType() != GetType() || !station.HasFreeCrew || !station.HasRoomFor(target.transform))
				continue;
			float needed = CrewRoute.Find(station, station.fleet, target.transform).Seconds;
			if (needed >= seconds)
				continue;
			quickest = station;
			seconds = needed;
		}
		return quickest;
	}

	protected GameObject TakeCrewMember()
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
		if (outbound != null)
			outbound.GiveTo(member.GetComponent<CitizenBehaviour>());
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
