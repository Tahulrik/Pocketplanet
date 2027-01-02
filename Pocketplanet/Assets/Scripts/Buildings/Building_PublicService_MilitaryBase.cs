using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Actions;
using Military;
using UnityEngine;

/// <summary>Sends whoever it has after every monster: tanks and jets first, the rest on foot.</summary>
public class Building_PublicService_MilitaryBase : EmergencyStation
{
	readonly List<GameObject> soldiersInside = new();

	CitizenBehaviour recalled;

	/// <summary>How much harder every weapon hits, in percent.</summary>
	internal int Firepower { get; set; }

	internal override string Livery => "Military";
	private protected override float DriveRange => ArmyRules.TankRange;
	internal override Special.SpecialType Uniform => Special.SpecialType.Soldier;
	protected override List<GameObject> Resting => soldiersInside;

	internal float Strengthen(float damage) => damage * (100 + Firepower) / 100f;

	internal void Welcome(CitizenBehaviour soldier)
	{
		soldiersInside.Add(soldier.gameObject);
		if (recalled == soldier)
			recalled = null;
	}

	/// <summary>Whether this one soldier should come back, because a machine stands ready with nobody left to man it.</summary>
	internal bool Recalls(CitizenBehaviour soldier, BlockZillaBehaviour monster)
	{
		if (recalled != null)
			return recalled == soldier;
		if (HasFreeCrew || FreeMachine(monster) == null)
			return false;
		recalled = soldier;
		return true;
	}

	protected override void ResumeService()
	{
		foreach (var monster in Threats.Loose)
			if (HasFreeCrew && Threats.IsLoose(monster))
				SendOut(monster);
		AnswerOutbreak();
		if (!HasFreeCrew || AlienShip.NearestThreat(transform.position) is not { } ship)
			return;
		foreach (var vehicle in Fleet.Vehicles)
			if (vehicle is FighterJet { IsFree: true } jet)
			{
				var pilot = TakeCrewMember().GetComponent<Citizen_PublicServant_Soldier>();
				pilot.CurrentAction = new MachineDuty(pilot, this);
				jet.Scramble(pilot, ship);
				break;
			}
	}

	// One at a time, so they leave the gate in a row.
	void SendOut(BlockZillaBehaviour monster)
	{
		if (FreeMachine(monster) is { } machine)
		{
			var crew = TakeCrewMember().GetComponent<Citizen_PublicServant_Soldier>();
			crew.CurrentAction = new MachineDuty(crew, this);
			machine.Deploy(crew, monster);
		}
		else if (Reach.IsWithinWalk(this, monster, ServiceRange))
		{
			var soldier = TakeCrewMember().GetComponent<Citizen_PublicServant_Soldier>();
			soldier.CurrentAction = new SoldierDuty(soldier, this, monster);
		}
	}

	WarMachine FreeMachine(BlockZillaBehaviour monster)
	{
		foreach (var vehicle in Fleet.Vehicles)
			if (vehicle is WarMachine { IsFree: true } machine && machine.CanReach(monster))
				return machine;
		return null;
	}

	internal override ModuleOffer Offer(StationModule module) => module == StationModule.Garage
		? new ModuleOffer("Tank", "Armored support", Livery + "Tank")
		: new ModuleOffer("Fighter jet", "Air support", Livery + "Jet");

	internal override StationVehicle Equip(StationModule module, Transform deck)
	{
		var picture = Offer(module).Picture;
		if (module == StationModule.Garage)
			return WarMachine.Create<Tank>(this, picture);
		var jet = WarMachine.Create<FighterJet>(this, picture);
		jet.StandsOn(deck);
		return jet;
	}

	protected override CitizenBehaviour CreateCrewMember(GameObject person)
	{
		var soldier = person.AddComponent<Citizen_PublicServant_Soldier>();
		person.GetComponent<Citizen>().CreateWorker(Uniform);
		soldier.Rifle = Rifle.GiveTo(person);
		soldier.stats.MaxHealth = ArmyRules.SoldierHealth;
		return soldier;
	}
}
