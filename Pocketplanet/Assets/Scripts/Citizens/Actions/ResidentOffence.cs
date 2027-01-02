using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Between errands, a resident holds up a pedestrian or extorts a building from its doorstep.</summary>
	internal sealed class ResidentOffence : CitizenAction
	{
		readonly Citizen_Civilian victim;
		readonly Building_Normal building;
		float recheck;

		internal static void ResumeChase(Citizen_Civilian person)
		{
			person.CurrentAction = new ResidentOffence(person, person) { recheck = 12f };
			person.CurrentState = person.Crime.LastWasMafia ? ActionState.ExtortStore : ActionState.RobPerson;
			person.committedCrime = true;
		}

		ResidentOffence(Citizen_Civilian person, Component target)
		{
			Self = person;
			victim = target as Citizen_Civilian;
			building = target as Building_Normal;
			CurrentActionTarget = target.gameObject;
			targetPosition = target.transform;
			Self.CurrentState = victim != null ? ActionState.RobPerson : ActionState.ExtortStore;
		}

		internal static ResidentOffence Find(Citizen_Civilian person, bool mafia)
		{
			Component nearest = null;
			float best = float.PositiveInfinity;
			if (mafia)
			{
				foreach (var service in GameHandler.Instance.Finances.Services)
					ConsiderBuilding(service);
				foreach (var home in Building_Normal_Residence.All)
					ConsiderBuilding(home);
			}
			else
				foreach (var actor in WorldObjects.People)
					if (actor != person && RobPersonAction.CanRob(actor))
						Consider(actor);
			return nearest == null ? null : new ResidentOffence(person, nearest);

			void ConsiderBuilding(Building_Normal place)
			{
				if (place != null && place != person.HomeBuilding && place != person.Job?.Place && ExtortBuildingAction.IsWorthIt(place))
					Consider(place);
			}

			void Consider(Component target)
			{
				float distance = (target.transform.position - person.transform.position).sqrMagnitude;
				if (distance >= best || !Reach.SameLand(person, target))
					return;
				best = distance;
				nearest = target;
			}
		}

		public override void ExecuteAction()
		{
			if (actionPaused)
				return;
			timer += Time.deltaTime;
			if (Self.committedCrime)
			{
				if (timer >= recheck)
				{
					recheck = timer + 1f;
					if (!CatchCriminal.IsPursued(Self, Self))
						StopAction();
				}
				return;
			}
			if (timer > 20f || GodMode.ProtectCity || targetPosition == null
				|| !Reach.SameLand(Self, targetPosition)
				|| !(victim != null ? RobPersonAction.CanRob(victim) : building != null && ExtortBuildingAction.IsWorthIt(building)))
			{
				StopAction();
				return;
			}
			if (!ReachedTarget(Self.gameObject, targetPosition.position))
			{
				MoveToTarget(Self.CurrentMoveSpeed);
				return;
			}
			WaitOutside();
			if (!Self.TryCommitCrime())
			{
				StopAction();
				return;
			}
			CurrentActionTarget = Self.gameObject;
			recheck = timer + 12f;
			if (victim != null)
			{
				victim.mood.SufferRobbery();
				AudioManager.Active?.Speak(Speech.Victim, victim);
			}
			else
			{
				building.Wealth.Lower();
				foreach (var body in building.PeopleInside)
					if (body != null && body.TryGetComponent<Citizen_Civilian>(out var tenant))
						tenant.mood.LoseBuffs();
			}
		}

		public override void StopAction()
		{
			Self.committedCrime = false;
			base.StopAction();
		}
	}
}
