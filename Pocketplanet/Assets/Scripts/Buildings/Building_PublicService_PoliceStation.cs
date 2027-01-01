using System.Collections.Generic;
using UnityEngine;
using Buildings;
using Citizens;
using Citizens.Actions;

public class Building_PublicService_PoliceStation : CallStation {

	[HideInInspector]
	public List<GameObject> InactiveOfficers = new List<GameObject>();

	CellBlock cells;
	internal override StationGuests Guests => cells ??= new CellBlock(this, SentenceServed);

	internal override bool HasRoomFor(Component target, CitizenBehaviour asking = null) => Guests.HasRoom(asking);

	/// <summary>Called once for everyone who has been in a cell long enough.</summary>
	static void SentenceServed(CitizenBehaviour prisoner) => Destroy(prisoner.gameObject);

	internal override string Livery => "Police";
	private protected override string Cover => "Police";
	internal override Special.SpecialType Uniform => Special.SpecialType.Police;
	protected override List<GameObject> Resting => InactiveOfficers;

	protected override void OnEnable()
	{
		base.OnEnable ();
		ExtortPersonAction.ExtortingPerson += Answer;
		ExtortBuildingAction.ExtortingBuilding += Answer;
		RobPersonAction.RobbingPerson += Answer;
		RobStoreAction.RobbingStore += Answer;
	}

	protected override void OnDisable()
	{
		base.OnDisable ();
		ExtortPersonAction.ExtortingPerson -= Answer;
		ExtortBuildingAction.ExtortingBuilding -= Answer;
		RobPersonAction.RobbingPerson -= Answer;
		RobStoreAction.RobbingStore -= Answer;
	}

	protected override void ResumeService()
	{
		var people = WorldObjects.People;
		for (int i = people.Count - 1; i >= 0; i--)
		{
			var person = people[i];
			if (person != null && person.committedCrime && person.stats.CurrentStatus != Status.Arrested)
				Answer(person.gameObject);
		}
	}

	protected override bool IsAnswered(GameObject target) =>
		CatchCriminal.IsPursued(target.GetComponent<CitizenBehaviour>());

	protected override void Dispatch(GameObject target) => DispatchOfficer(gameObject, target);

	public void DispatchOfficer(GameObject department, GameObject target)
	{
		if (department != gameObject || target == null || !HasFreeCrew)
			return;
		var officer = TakeCrewMember().GetComponent<Citizen_PublicServant_PoliceOfficer>();
		officer.CurrentState = ActionState.FightCrime;
		officer.CurrentAction = new CatchCriminal(officer, target.GetComponent<CitizenBehaviour>());
	}

	protected override CitizenBehaviour CreateCrewMember(GameObject person)
	{
		var officer = person.AddComponent<Citizen_PublicServant_PoliceOfficer>();
		person.GetComponent<Citizen>().CreateWorker(Uniform);
		return officer;
	}
}
