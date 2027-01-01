using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Holds up somebody outside and takes their money, which is then lost to the city.</summary>
	public class RobPersonAction : RobberAction
	{
		enum Stage { Hunting, Robbing, Leaving }

		const int MaxVictims = 3;
		const float LurkSeconds = 60f;
		const float LookInterval = .5f;

		public static event RobberCrime RobbingPerson;

		readonly Citizen_Criminal_Robber robber;
		CitizenBehaviour victim;
		Stage stage;
		int chases;
		float lurked;
		float nextLook;

		public RobPersonAction(Citizen_Criminal_Robber self, CitizenBehaviour target)
		{
			Self = robber = self;
			animator = self.anim;
			self.SetPersonActive(true);
			if (target != null)
				Chase(target);
		}

		internal static bool HasMoney(CitizenBehaviour person) =>
			person != null && person is Citizen_Civilian && person.stats.MoneyAmount > 0;

		internal static bool CanRob(CitizenBehaviour person) => HasMoney(person) && !person.inBuilding && !person.Travel.Riding
			&& person.stats.CurrentStatus is Status.Alive or Status.Injured;

		public override void ExecuteAction()
		{
			base.ExecuteAction();
			if (actionPaused)
				return;
			switch (stage)
			{
				case Stage.Hunting: Hunt(); break;
				case Stage.Robbing: Rob(); break;
				case Stage.Leaving: GoHome(); break;
			}
		}

		void Hunt()
		{
			if (!CanRob(victim))
				Lurk();
			else if (ReachedTarget(Self.gameObject, targetPosition.position))
				Begin();
			else
				MoveToTarget(Self.CurrentMoveSpeed);
		}

		void Lurk()
		{
			victim = null;
			lurked += Time.deltaTime;
			if (chases >= MaxVictims || lurked > LurkSeconds)
			{
				Leave();
				return;
			}
			WaitOutside();
			if (Time.time < nextLook)
				return;
			nextLook = Time.time + LookInterval;
			if (NearestVictim() is { } nearest)
				Chase(nearest);
		}

		CitizenBehaviour NearestVictim()
		{
			CitizenBehaviour nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var person in WorldObjects.People)
			{
				if (!CanRob(person))
					continue;
				float squared = (person.transform.position - Self.transform.position).sqrMagnitude;
				if (squared >= distance || !Reach.SameLand(Self, person))
					continue;
				nearest = person;
				distance = squared;
			}
			return nearest;
		}

		void Chase(CitizenBehaviour person)
		{
			chases++;
			victim = person;
			CurrentActionTarget = person.gameObject;
			targetPosition = person.transform.GetChild(0).GetChild(0);
			StartRunning();
		}

		// Somebody who got away over the sea is no reason to give up.
		protected override void OnUnreachable()
		{
			if (stage == Stage.Hunting)
				victim = null;
			else
				base.OnUnreachable();
		}

		void Begin()
		{
			stage = Stage.Robbing;
			robber.Hold(victim);
			Self.CurrentState = ActionState.RobPerson;
			Self.CurrentSubState = SubState.ExecutingAction;
			Self.committedCrime = true;
			RobbingPerson?.Invoke(Self.gameObject);
			AudioManager.Active?.Speak(Speech.Victim, victim);
			victim.mood.SufferRobbery();
		}

		void Rob()
		{
			if (!CanRob(victim) || RobbedMoney >= RobAmount)
			{
				Leave();
				return;
			}
			robber.Hold(victim);
			if (ReachedTarget(Self.gameObject, targetPosition.position))
				StealMoney();
			else
				MoveToTarget(Self.CurrentMoveSpeed);
		}

		void StealMoney()
		{
			float amount = Mathf.Min(victim.stats.MoneyAmount, RobAmount - RobbedMoney, robber.RobbingSpeed * Time.deltaTime);
			victim.stats.MoneyAmount -= amount;
			RobbedMoney += amount;
		}

		void Leave()
		{
			stage = Stage.Leaving;
			StopRunning();
			CurrentActionTarget = Self.HomeBuilding.gameObject;
			targetPosition = CurrentActionTarget.transform;
		}

		void GoHome()
		{
			if (ReachedTarget(Self.gameObject, targetPosition.position))
				Object.Destroy(Self.gameObject);
			else
				MoveToTarget(Self.CurrentMoveSpeed);
		}
	}
}
