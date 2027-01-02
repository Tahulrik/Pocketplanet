using Buildings;

namespace Citizens.Actions
{
	public class RobStoreAction : RobberAction
	{
		public static event RobberCrime RobbingStore;

		readonly Citizen_Criminal_Robber robber;
		readonly Building_Normal_Service shop;
		bool robbing;
		bool leaving;

		public RobStoreAction(Citizen_Criminal_Robber self, Building target)
		{
			Self = robber = self;
			shop = target as Building_Normal_Service;
			animator = self.anim;
			self.SetPersonActive(true);
			if (shop == null)
				return;
			CurrentActionTarget = shop.gameObject;
			targetPosition = shop.transform;
		}

		public override void ExecuteAction()
		{
			if (actionPaused)
				return;
			if (robbing)
			{
				timer += UnityEngine.Time.deltaTime;
				if (shop == null || !shop.IsEstablished || !Self.inBuilding || timer >= RobSeconds)
					Leave();
				return;
			}
			if (targetPosition == null || !leaving && (shop == null || !shop.IsEstablished))
				robber.LayLow();
			else if (!ReachedTarget(Self.gameObject, targetPosition.position))
				MoveToTarget(Self.CurrentMoveSpeed);
			else if (leaving)
				robber.LayLow();
			else
				Begin();
		}

		void Begin()
		{
			if (!robber.BeginOffence())
				return;
			robbing = true;
			EnterBuilding(shop);
			Self.CurrentSubState = SubState.ExecutingAction;
			RobbingStore?.Invoke(Self.gameObject);
			foreach (var person in shop.PeopleInside)
				if (person != null && person.TryGetComponent<Citizen_Civilian>(out var victim))
					victim.mood.SufferRobbery();
		}

		void Leave()
		{
			robbing = false;
			leaving = true;
			if (Self.inBuilding)
				ExitBuilding(shop);
			if (Self.HomeBuilding == null)
			{
				robber.LayLow();
				return;
			}
			CurrentActionTarget = Self.HomeBuilding.gameObject;
			targetPosition = CurrentActionTarget.transform;
		}
	}
}
