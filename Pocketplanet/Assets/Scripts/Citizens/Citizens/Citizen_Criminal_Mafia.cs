using Buildings;
using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	public class Citizen_Criminal_Mafia : Citizen_Criminal
	{
		public float ExtortionSpeed = 10f;
		public float PayingChance = .5f;
		public float GunDamage = 40;

		internal static Citizen_Criminal_Mafia SpawnAt(Building hideout)
		{
			var person = Instantiate(hideout.personPrefab, hideout.transform.position, Quaternion.identity);
			var mobster = person.AddComponent<Citizen_Criminal_Mafia>();
			mobster.HomeBuilding = hideout;
			person.GetComponent<Citizen>().CreateSpecial(Special.SpecialType.Mafia);
			WorldObjects.People.Add(mobster);
			return mobster;
		}

		protected override void FindTarget()
		{
			if (PickBuilding() is { } building)
			{
				CurrentState = ActionState.ExtortStore;
				CurrentAction = new ExtortBuildingAction(this, building);
				return;
			}
			if (WorldObjects.GetPersonTarget(this) is Citizen_Civilian victim)
			{
				CurrentState = ActionState.ExtortPerson;
				CurrentAction = new ExtortPersonAction(this, victim);
				return;
			}
			LayLow();
		}

		Building PickBuilding()
		{
			Building chosen = null;
			int count = 0;
			foreach (var service in GameHandler.Instance.Finances.Services)
				Consider(service);
			foreach (var home in Building_Normal_Residence.All)
				Consider(home);
			return chosen;

			void Consider(Building_Normal building)
			{
				if (building != null && building != HomeBuilding && ExtortBuildingAction.IsWorthIt(building) && Reach.CanReach(this, building)
					&& Random.Range(0, ++count) == 0)
					chosen = building;
			}
		}
	}
}
