using Citizens.Actions;

namespace Citizens
{
	public class Citizen_Criminal_Robber : Citizen_Criminal
	{
		public float RobbingSpeed = 1f;

		bool IsSomebodyWorthIt => WorldObjects.People.Exists(person => RobPersonAction.HasMoney(person) && Reach.SameLand(this, person));

		internal override void PlanCrime()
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
