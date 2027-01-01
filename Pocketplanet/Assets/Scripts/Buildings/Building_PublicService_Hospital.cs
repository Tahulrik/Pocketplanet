using System.Collections.Generic;
using UnityEngine;
using Citizens;
using Citizens.Actions;
using Buildings;

public class Building_PublicService_Hospital : CallStation {

	[HideInInspector]
	public List<GameObject> InactiveParamedics = new List<GameObject>();

	HospitalWard ward;
	internal override StationGuests Guests => ward ??= new HospitalWard(this);

	internal override string Livery => "Medical";
	private protected override string Cover => "Medical care";
	internal override Special.SpecialType Uniform => Special.SpecialType.Doctor;
	protected override List<GameObject> Resting => InactiveParamedics;

	protected override void OnEnable()
	{
		base.OnEnable ();
		CitizenStats.Injured += Answer;
		CitizenStats.Incapacitated += Answer;
	}

	protected override void OnDisable()
	{
		base.OnDisable ();
		CitizenStats.Injured -= Answer;
		CitizenStats.Incapacitated -= Answer;
	}

	internal override bool HasRoomFor(Component target, CitizenBehaviour asking = null) =>
		!HealPerson.NeedsBed(target.GetComponent<CitizenBehaviour>()) || Guests.HasRoom(asking);

	protected override void ResumeService()
	{
		AnswerAll(Status.Incapacitated);
		AnswerAll(Status.Injured);
	}

	void AnswerAll(Status condition)
	{
		var people = WorldObjects.People;
		for (int i = people.Count - 1; i >= 0; i--)
		{
			var person = people[i];
			if (HealPerson.NeedsCare(person) && person.stats.CurrentStatus == condition)
				Answer(person.gameObject);
		}
	}

	protected override bool IsAnswered(GameObject target)
	{
		var person = target.GetComponent<CitizenBehaviour>();
		return !HealPerson.NeedsCare(person) || HealPerson.IsAttended(person);
	}

	protected override void Dispatch(GameObject target) => DispatchParamedic(gameObject, target);

	public void DispatchParamedic(GameObject department, GameObject target)
	{
		if (department != gameObject || target == null || !HasFreeCrew)
			return;
		var paramedic = TakeCrewMember().GetComponent<Citizen_PublicServant_Paramedic>();
		paramedic.CurrentState = ActionState.HealPerson;
		paramedic.CurrentAction = new HealPerson(paramedic, target);
	}

	protected override CitizenBehaviour CreateCrewMember(GameObject person)
	{
		var paramedic = person.AddComponent<Citizen_PublicServant_Paramedic>();
		person.GetComponent<Citizen>().CreateWorker(Uniform);
		return paramedic;
	}
}
