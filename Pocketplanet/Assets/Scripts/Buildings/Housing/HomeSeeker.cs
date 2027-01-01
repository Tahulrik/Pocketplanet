using Citizens;
using Citizens.Actions;
using UnityEngine;

namespace Buildings
{
	// Someone without a home. The promised place is kept for them until they set off.
	internal sealed class HomeSeeker
	{
		public readonly Citizen_Civilian Person;
		public Building_ConstructionSite Site;
		public Building_Normal_Residence Promised;

		public HomeSeeker(Citizen_Civilian person) => Person = person;

		public bool HasPromise => Promised != null && !Promised.IsAbandoned;

		public bool IsFree => !Person.inBuilding && !Person.isStunned && Person.CurrentState == ActionState.Idle &&
			(Person.stats.CurrentStatus is Status.Alive or Status.Injured) && (Person.CurrentAction is null or FreeTime);

		public bool IsVisible(Camera camera) => Sight.IsVisible(Person.transform.position, camera);

		public void MoveIn(bool walking)
		{
			Person.HomeBuilding = Promised;
			Promised.Inhabitants.Add(Person.gameObject);
			Person.mood.Feel(HappinessRules.NewHome, HappinessRules.EverydayLimit);
			Person.CurrentAction = new HomeVisit(Person, Promised);
			if (walking)
				return;
			Person.transform.position = Promised.transform.position;
			Person.CurrentAction.ExecuteAction();
		}
	}
}
