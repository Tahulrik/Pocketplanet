using Citizens.Actions;
using Buildings;
using UnityEngine;

namespace Citizens
{
	public class Citizen_Criminal_Robber : Citizen_Criminal
	{
		internal static Citizen_Criminal_Robber SpawnAt(Building home)
		{
			var person = Instantiate(home.personPrefab, home.transform.position, Quaternion.identity);
			var robber = person.AddComponent<Citizen_Criminal_Robber>();
			person.GetComponent<Citizen>().CreateSpecial(Special.SpecialType.Robber);
			robber.HomeBuilding = home;
			WorldObjects.People.Add(robber);
			return robber;
		}

		bool IsSomebodyWorthIt => WorldObjects.People.Exists(person => person is Citizen_Civilian && person != null && Reach.SameLand(this, person));

		protected override void FindTarget()
		{
			if (!IsSomebodyWorthIt && WorldObjects.GetBuildingTarget(this) is Building_Normal_Service shop)
			{
				CurrentState = ActionState.RobStore;
				CurrentAction = new RobStoreAction(this, shop);
				return;
			}
			CurrentState = ActionState.RobPerson;
			CurrentAction = new RobPersonAction(this, null);
		}
	}
}
