using UnityEngine;

namespace Citizens.Actions
{
	public class ExtortPersonAction : MafiaAction
	{
		public static event MafiaCrime ExtortingPerson;

		readonly Citizen_Criminal_Mafia mobster;
		readonly Citizen_Civilian victim;
		bool threatening;
		bool leaving;

		public ExtortPersonAction(CitizenBehaviour self, CitizenBehaviour target)
		{
			Self = self;
			mobster = (Citizen_Criminal_Mafia)self;
			victim = target as Citizen_Civilian;
			animator = self.anim;
			if (victim == null)
				return;
			CurrentActionTarget = victim.gameObject;
			targetPosition = victim.transform.GetChild(0).GetChild(0);
			Gunparticle = self.GetComponentInChildren<ParticleSystem>(true);
		}

		public override void ExecuteAction()
		{
			if (actionPaused)
				return;
			if (!leaving && !RobPersonAction.CanRob(victim))
				Leave();
			else if (targetPosition == null)
				mobster.LayLow();
			else if (!ReachedTarget(Self.gameObject, targetPosition.position))
				MoveToTarget(Self.CurrentMoveSpeed);
			else if (leaving)
				mobster.LayLow();
			else
				Threaten();
		}

		void Threaten()
		{
			if (!threatening)
			{
				if (!mobster.BeginOffence())
					return;
				threatening = true;
				Self.CurrentSubState = SubState.ExecutingAction;
				ExtortingPerson?.Invoke(Self.gameObject);
				timer = mobster.ExtortionSpeed / 2;
			}
			mobster.Hold(victim);
			timer += Time.deltaTime;
			if (timer < mobster.ExtortionSpeed)
				return;
			timer = 0;
			if (Random.value < mobster.PayingChance)
			{
				victim.mood.SufferRobbery();
				Leave();
				return;
			}
			if (Gunparticle != null)
				Gunparticle.Play();
			victim.stats.TakeDamageFrom(Self.transform.position, mobster.GunDamage);
			Leave();
		}

		void Leave()
		{
			if (Self.HomeBuilding == null)
			{
				mobster.LayLow();
				return;
			}
			leaving = true;
			CurrentActionTarget = Self.HomeBuilding.gameObject;
			targetPosition = CurrentActionTarget.transform;
		}
	}
}
