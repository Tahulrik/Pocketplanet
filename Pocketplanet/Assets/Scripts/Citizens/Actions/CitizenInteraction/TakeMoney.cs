using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A guest walks up to somebody and helps himself to their money. It leaves the city with him.</summary>
	internal sealed class TakeMoney : CitizenAction
	{
		const float MostPerPerson = 25f;
		const float MoneyPerSecond = 8f;
		const float PatienceSeconds = 20f;

		readonly Citizen_Guest thief;
		readonly CitizenBehaviour victim;
		float taken;

		internal TakeMoney(Citizen_Guest thief, CitizenBehaviour victim)
		{
			Self = this.thief = thief;
			this.victim = victim;
			animator = thief.anim;
			CurrentActionTarget = victim.gameObject;
			targetPosition = victim.transform.GetChild(0).GetChild(0);
			thief.CurrentState = ActionState.RobPerson;
		}

		internal static CitizenBehaviour FindVictim(CitizenBehaviour thief)
		{
			CitizenBehaviour nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var person in WorldObjects.People)
			{
				if (!RobPersonAction.CanRob(person) || !Reach.SameLand(thief, person))
					continue;
				float squared = (person.transform.position - thief.transform.position).sqrMagnitude;
				if (squared >= distance)
					continue;
				nearest = person;
				distance = squared;
			}
			return nearest;
		}

		public override void ExecuteAction()
		{
			base.ExecuteAction();
			if (actionPaused)
				return;
			if (!RobPersonAction.CanRob(victim) || taken >= MostPerPerson || timer > PatienceSeconds)
				StopAction();
			else if (ReachedTarget(Self.gameObject, targetPosition.position))
				Take();
			else
				Approach();
		}

		void Approach()
		{
			timer += Time.deltaTime;
			MoveToTarget(Self.CurrentMoveSpeed);
		}

		void Take()
		{
			WaitOutside();
			thief.Hold(victim);
			thief.Meet(victim);
			float amount = Mathf.Min(victim.stats.MoneyAmount, MostPerPerson - taken, MoneyPerSecond * Time.deltaTime);
			victim.stats.MoneyAmount -= amount;
			thief.stats.MoneyAmount += amount;
			taken += amount;
		}
	}
}
