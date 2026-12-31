using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Citizens.Actions
{
	public class RobPersonAction : RobberAction {

		public static event RobberCrime RobbingPerson;
		CitizenBehaviour targetScript;

		bool startedRobbing = false;
		bool robbedPerson = false;
		const int MaxVictims = 3;
		int victims = 1;

		public override void ExecuteAction ()
		{
			if (!robbedPerson && !CanRob(targetScript) && !FindAnotherVictim())
			{
				FinishedRobbing();
				return;
			}
            if (actionPaused)
            {
                return;
            }
            //If a police officer is in near, start running in the opposite direction

            //Only check on "officer layermask"
            //var Hits = Physics2D.OverlapCircleAll(Self.transform.position, Self.viewRange);


			if (ReachedTarget(Self.gameObject, targetPosition.transform.position)) {
               // Debug.Log("Moving to target");

                if (!robbedPerson) {
                 //   Debug.Log("Have not robbed yet");

                    if (RobbedMoney <= RobAmount) {
                  //      Debug.Log("Have not reached rob money target yet");

                        if (targetScript.stats.MoneyAmount > 0) {
                    //        Debug.Log("Starting robbing");

                            RobTarget();
						} 
						else
						{
                  //          Debug.Log("Finished robbing, target has no money");

                            FinishedRobbing();
						}
					} 
					else 
					{
                    //    Debug.Log("Finished robbing, target money amount reached");

                        FinishedRobbing();
					}
				}
				else
				{
                    MonoBehaviour.Destroy(Self.gameObject);
                    //EnterBuilding(Self.HomeBuilding);
					//StopAction ();
				}
			}
			else
			{
            //    Debug.Log("moving to target");

                MoveToTarget(Self.CurrentMoveSpeed);
			}
		}

		public override void StopAction()
		{
			ActionCompleted = true;
			Self.CurrentAction = null;
		}

		static bool CanRob(CitizenBehaviour person) => person != null && !person.inBuilding
			&& person.stats.CurrentStatus is Status.Alive or Status.Injured;

		bool FindAnotherVictim()
		{
			if (startedRobbing || victims++ >= MaxVictims)
				return false;
			var nearest = NearestVictim();
			if (nearest == null)
				return false;
			Follow(nearest);
			return true;
		}

		CitizenBehaviour NearestVictim()
		{
			CitizenBehaviour nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var person in WorldObjects.People)
			{
				if (!(person is Citizen_Civilian) || !CanRob(person) || person.stats.MoneyAmount <= 0)
					continue;
				float squared = (person.transform.position - Self.transform.position).sqrMagnitude;
				if (squared >= distance || !Reach.SameLand(Self, person))
					continue;
				nearest = person;
				distance = squared;
			}
			return nearest;
		}

		void Follow(CitizenBehaviour victim)
		{
			targetScript = victim;
			CurrentActionTarget = victim.gameObject;
			targetPosition = victim.transform.GetChild (0).GetChild(0);
			StartRunning();
		}

		void RobTarget()
		{
			var robber = Self as Citizen_Criminal_Robber;

			if (!startedRobbing) {

				if (RobbingPerson != null) {
					RobbingPerson (Self.gameObject);
				}
				Self.committedCrime = true;
				Self.CurrentState = ActionState.RobPerson;
				startedRobbing = true;
				AudioManager.Active?.Speak(Speech.Victim, targetScript);
				targetScript.mood.SufferRobbery();
			}

			//Debug.Log ("Robbing target");
			StealMoney (robber.RobbingSpeed);
		}

		void FinishedRobbing()
		{
			startedRobbing = false;
			robbedPerson = true;
			StopRunning();
			CurrentActionTarget = Self.HomeBuilding.gameObject;
			targetPosition = CurrentActionTarget.transform;
		}

		void StealMoney(float speed)
		{
			float amount = Mathf.Min(targetScript.stats.MoneyAmount, speed * Time.deltaTime);
			targetScript.stats.MoneyAmount -= amount;
			Self.stats.MoneyAmount += amount;
			RobbedMoney += amount;
            //Debug.Log ("stealing money");

            //targetBuildingScript.Hit ((speed * 0.25f) * Time.deltaTime);
        }
			

		public RobPersonAction(Citizen_Criminal_Robber self, CitizenBehaviour target)
		{

			Self = self;
			ActionCompleted = false;
			animator = Self.anim;
			ObjectiveRange = 0.15f;

			//Make sure all citizens spawn inside houses, and then moves out
			Self.SetPersonActive (true);

			if (target != null)
				Follow(target);
		}
	}
}
