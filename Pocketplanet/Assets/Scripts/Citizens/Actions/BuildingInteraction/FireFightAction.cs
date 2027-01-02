using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;

namespace Citizens.Actions
{
	public class FireFightAction : PublicServantAction {

		Building targetBuildingScript;

		const int WaterPower = 10;
		const float HoseReach = 1f;

		bool startedFighting = false;

		ParticleSystem waterParticle;

		internal bool HeadingToFire => !startedFighting && targetBuildingScript != null && targetBuildingScript.IsOnFire;

		internal override float StandOff => targetBuildingScript != null && targetBuildingScript.IsOnFire ? HoseReach : 0f;

		public override void ExecuteAction ()
		{
			base.ExecuteAction();
			if (startedFighting) {
				FightFire ();
				return;
			}

			if (targetBuildingScript == null || !targetBuildingScript.IsOnFire)
				GetNewTarget (WorldObjects.BuildingsOnFire);


			//check if you have reached target location yet
			if (ReachedTarget(Self.gameObject, targetPosition.position))
			{
				//Debug.Log ("Reached target " + CurrentActionTarget.name);
				if (targetBuildingScript.IsOnFire) {
					//Debug.Log ("Fighting Fire on target " + CurrentActionTarget.name);
					StartFireFight ();
				} 
				else if(CurrentActionTarget == Self.HomeBuilding.gameObject)
				{
				    //Debug.Log ("Entering Building" + CurrentActionTarget.name);
					//is there really not a better method for this?


					var Home = Self.HomeBuilding as Building_PublicService_FireDepartment;
					Home.InactiveFireFighters.Add (Self.gameObject);
					EnterBuilding (Home);

					StopAction ();
				}
			}
			else
			{
				MoveToTarget (Self.CurrentMoveSpeed);
			}
		}

		internal bool Answers(GameObject fire, Component asker) =>
			CurrentActionTarget == fire && IsAnswering(fire.transform, asker);

		internal static bool IsAnswered(GameObject fire, Component asker) => WorldObjects.People.Exists(person =>
			person != asker && person is Citizen_PublicServant_FireFighter && person.Errand is FireFightAction fight && fight.Answers(fire, asker));

		protected override bool IsTakenOver => IsAnswered(CurrentActionTarget, Self);
		protected override void TakeNextJob() => GetNewTarget(WorldObjects.BuildingsOnFire);

		// Nobody crosses the sea for a fire that has its crew.
		bool IsLeftToOthers(GameObject fire) => !Reach.SameLand(Self, fire.transform) && IsAnswered(fire, Self);

		protected override void OnUnreachable()
		{
			if (CurrentActionTarget == Self.HomeBuilding.gameObject)
				ReturnAtOnce();
			else
				GetNewTarget(WorldObjects.BuildingsOnFire);
		}

		GameObject NearestReachable(List<GameObject> fires)
		{
			GameObject nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var fire in fires)
			{
				if (fire == null || !IsServed(fire.transform) || !Reach.CanReach(Self, fire.transform))
					continue;
				float remoteness = Reach.Remoteness(Self, fire.transform);
				if (remoteness >= distance || IsLeftToOthers(fire))
					continue;
				nearest = fire;
				distance = remoteness;
			}
			return nearest;
		}

		public override bool GetNewTarget(List<GameObject> targets)
		{
			var nearest = NearestReachable(targets);
			if (nearest == null)
			{
				//add standard range and "firing range"

				ObjectiveRange = 0.15f;
				StopRunning ();
				CurrentActionTarget = Self.HomeBuilding.gameObject;
				targetPosition = CurrentActionTarget.transform;
				targetBuildingScript = Self.HomeBuilding;
				return false;
			}

			CurrentActionTarget = nearest;
            targetPosition = CurrentActionTarget.transform;
			targetBuildingScript = CurrentActionTarget.GetComponent<Building> ();
			ObjectiveRange = 1.5f;
			StartRunning ();

			return true;
		}

		void StartFireFight()
		{
			ObjectiveRange = 1.5f;
			waterParticle.Play ();

			Self.CurrentSubState = SubState.ExecutingAction;
			startedFighting = true;
			AudioManager.Active?.Speak(Speech.Firefighting, Self);

			FindDirectionToTarget (CurrentActionTarget.transform.position);
		}

		void FightFire()
		{
			//add damage to fire variable
			targetBuildingScript.RemoveFireHealth(WaterPower * (100 + ExtraWater) / 100);

			if (!targetBuildingScript.IsOnFire) {
				StopFighting ();
			}
		}

		int ExtraWater => Self.HomeBuilding is Building_PublicService_FireDepartment station ? station.ExtraWater : 0;

		void StopFighting()
		{
			//Debug.Log ("Stopped Fighting");

			startedFighting = false;

			waterParticle.Stop ();

			GetNewTarget (WorldObjects.BuildingsOnFire);
		}

		public FireFightAction(CitizenBehaviour self, GameObject target)
		{
			try{
				Self = self;
				ActionCompleted = false;
				CurrentActionTarget = target;
				ObjectiveRange = 1.5f;

				targetPosition = target.transform;

				//make this better
				waterParticle = Self.GetComponent<Citizen_PublicServant_FireFighter> ().waterParticle;

				targetBuildingScript = CurrentActionTarget.GetComponent<Building> ();

				animator = Self.anim;


				ExitBuilding (Self.HomeBuilding);
				StartRunning ();
		}
		catch(MissingReferenceException)
		{
			MonoBehaviour.Destroy (Self.gameObject);
		}
		}
			
	}
}
