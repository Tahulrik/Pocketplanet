using System.Collections.Generic;
using UnityEngine;
using Citizens;
using Citizens.Actions;

public class Building_PublicService_FireDepartment : CallStation {

	[HideInInspector]
	public List<GameObject> InactiveFireFighters = new List<GameObject>();

	/// <summary>How much faster fires go out, in percent.</summary>
	internal int ExtraWater { get; set; }

	internal override string Livery => "Fire";
	private protected override string Cover => "Fire safety";
	private protected override bool LooksAfter(Buildings.Building building) => building.Burns;
	internal override Special.SpecialType Uniform => Special.SpecialType.Firefighter;
	protected override List<GameObject> Resting => InactiveFireFighters;

	protected override void OnEnable()
	{
		base.OnEnable ();
		FireStarted += Answer;
	}

	protected override void OnDisable()
	{
		base.OnDisable ();
		FireStarted -= Answer;
	}

	protected override void ResumeService()
	{
		var fires = WorldObjects.BuildingsOnFire;
		for (int i = fires.Count - 1; i >= 0; i--)
			Answer(fires[i]);
	}

	protected override bool IsAnswered(GameObject target) => WorldObjects.People.Exists(person =>
		person is Citizen_PublicServant_FireFighter && person.Errand is FireFightAction fight && fight.CurrentActionTarget == target);

	protected override void Dispatch(GameObject target) => DispatchFireFighter(gameObject, target);

	public void DispatchFireFighter(GameObject department, GameObject target)
	{
		if (department != gameObject || target == null || !HasFreeCrew)
			return;
		var fireFighter = TakeCrewMember().GetComponent<Citizen_PublicServant_FireFighter>();
		fireFighter.CurrentState = ActionState.FightFire;
		fireFighter.CurrentAction = new FireFightAction(fireFighter, target);
	}

	protected override CitizenBehaviour CreateCrewMember(GameObject person)
	{
		var fireFighter = person.AddComponent<Citizen_PublicServant_FireFighter>();
		person.GetComponent<Citizen>().CreateWorker(Uniform);
		fireFighter.waterParticle = person.GetComponentInChildren<ParticleSystem>();
		fireFighter.stats.MaxHealth = 25;
		fireFighter.stats.MoneyAmount = 50;
		return fireFighter;
	}
}
