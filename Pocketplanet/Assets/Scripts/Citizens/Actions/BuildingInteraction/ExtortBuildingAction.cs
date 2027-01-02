using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Goes into a building and threatens the people there until they pay with some of its wealth.</summary>
	public class ExtortBuildingAction : MafiaAction
	{
		enum Stage { Coming, Extorting, Leaving }

		const float DamageShare = .1f;

		public static event MafiaCrime ExtortingBuilding;

		readonly Citizen_Criminal_Mafia mobster;
		readonly Building target;
		Stage stage;

		public ExtortBuildingAction(Citizen_Criminal_Mafia self, Building building)
		{
			Self = mobster = self;
			target = building;
			animator = self.anim;
			CurrentActionTarget = building.gameObject;
			targetPosition = building.transform;
		}

		internal static bool IsWorthIt(Building_Normal building) => building is not Building_Normal_Service_Restaurant_ItalianRestaurant
			&& building.IsOperational && !building.IsOnFire && building.Wealth.CanFall;

		bool CanGoOn => target != null && target.Ready && !target.IsOnFire;

		public override void ExecuteAction()
		{
			base.ExecuteAction();
			if (actionPaused)
				return;
			switch (stage)
			{
				case Stage.Coming: Come(); break;
				case Stage.Extorting: Extort(); break;
				case Stage.Leaving: GoHome(); break;
			}
		}

		void Come()
		{
			if (!CanGoOn)
				mobster.PlanCrime();
			else if (ReachedTarget(Self.gameObject, targetPosition.position))
				Begin();
			else
				MoveToTarget(Self.CurrentMoveSpeed);
		}

		void Begin()
		{
			if (!mobster.BeginOffence())
				return;
			stage = Stage.Extorting;
			timer = mobster.ExtortionSpeed / 2;
			EnterBuilding(target);
			Self.CurrentSubState = SubState.ExecutingAction;
			ExtortingBuilding?.Invoke(Self.gameObject);
			ScareEverybody();
		}

		void ScareEverybody()
		{
			foreach (var person in target.PeopleInside)
				if (person != null && person.TryGetComponent<Citizen_Civilian>(out var victim))
					victim.mood.LoseBuffs();
		}

		void Extort()
		{
			if (!CanGoOn)
			{
				Leave();
				return;
			}
			timer += Time.deltaTime;
			if (timer < mobster.ExtortionSpeed)
				return;
			timer = 0;
			if (Random.value < mobster.PayingChance)
				target.Wealth.Lower();
			else
				target.TakeDamage(mobster.GunDamage * DamageShare);
			Leave();
		}

		void Leave()
		{
			stage = Stage.Leaving;
			if (Self.inBuilding)
				ExitBuilding(target);
			if (Self.HomeBuilding == null)
			{
				mobster.LayLow();
				return;
			}
			CurrentActionTarget = Self.HomeBuilding.gameObject;
			targetPosition = CurrentActionTarget.transform;
		}

		void GoHome()
		{
			if (targetPosition == null || ReachedTarget(Self.gameObject, targetPosition.position))
				mobster.LayLow();
			else
				MoveToTarget(Self.CurrentMoveSpeed);
		}
	}
}
