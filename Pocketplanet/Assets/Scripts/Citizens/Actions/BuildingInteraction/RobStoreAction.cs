using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;

namespace Citizens.Actions
{
	public class RobStoreAction : RobberAction {

		public static event RobberCrime RobbingStore;


		Building_Normal_Service targetScript;
		HostileCitizenTarget targetingScript;
		bool robbedStore = false;
		bool startedRobbing = false;


        public override void ExecuteAction()
        {
            if (actionPaused)
            {
                return;
            }

			if (targetPosition == null || (!robbedStore && (targetScript == null || !targetScript.IsEstablished))) {
				MonoBehaviour.Destroy (Self.gameObject);
				return;
			}

			if (robbedStore) {
				//Make this better;
				if (CurrentActionTarget != Self.HomeBuilding.gameObject) {
					//Debug.Log ("going home");
					CurrentActionTarget = Self.HomeBuilding.gameObject;
				}
			}

			//Debug.Log (robbedStore);
			if (ReachedTarget(Self.gameObject, targetPosition.position)) {
				if (!robbedStore) {
					//Debug.Log ("reached store");
					if (timer < RobSeconds) {
						//Debug.Log ("st ill robbing");
						RobTarget ();
					} else {
						FinishedRobbing ();
					}
				} else
				{
					//Debug.Log ("entering home");
                    MonoBehaviour.Destroy(Self.gameObject);
                    //EnterBuilding (targetScript);
					//StopAction ();
				}
			}
			else
			{
				MoveToTarget(Self.CurrentMoveSpeed);
			}
		}
			

		void RobTarget()
		{
			if (!startedRobbing) {
				Self.CurrentSubState = SubState.ExecutingAction;
				EnterBuilding (targetScript);

				if (RobbingStore != null) {
					RobbingStore (Self.gameObject);
				}
				Self.committedCrime = true;
				targetScript = CurrentActionTarget.GetComponent<Building_Normal_Service> ();

				startedRobbing = true;
				ScareEverybody();
			}

			timer += Time.deltaTime;
		}

		void ScareEverybody()
		{
			foreach (var person in targetScript.PeopleInside)
				if (person != null && person.TryGetComponent<Citizen_Civilian>(out var victim))
					victim.mood.SufferRobbery();
		}

		void FinishedRobbing()
		{
			robbedStore = true;
			Self.CurrentMoveSpeed = Self.WalkingSpeed;
			ObjectiveRange = 0.15f;
			CurrentActionTarget = Self.HomeBuilding.gameObject;
			targetPosition = CurrentActionTarget.transform;

			ExitBuilding (targetScript);
		}


		public override bool GetNewTarget(List<GameObject> targets)
		{
			if (targets == null) {
				targets = new List<GameObject> ();
			}
			if (targets.Count == 0)
			{
				return false;
			}

			List<GameObject> buildingTargets = new List<GameObject>();

			for (int i = 0; i < targets.Count; i++) {
				if (targets [i].GetComponent<Building_Normal_Service> ()) {
					buildingTargets.Add(targets [i]);
				}
			
			}

			CurrentActionTarget = buildingTargets [Random.Range (0, buildingTargets.Count)];
			targetScript = CurrentActionTarget.GetComponent<Building_Normal_Service> ();
			targetPosition = CurrentActionTarget.transform;

			ObjectiveRange = 1.5f;
			return true;
		}



		public RobStoreAction(Citizen_Criminal_Robber self, Building target)
		{
			Self = self;
			ActionCompleted = false;

			try{
				try{
					CurrentActionTarget = target.gameObject;

				}
				catch(System.Exception) {
					MonoBehaviour.Destroy (self.gameObject);
				}
				CurrentActionTarget = target.gameObject;
				ObjectiveRange = 0.15f;

				Self.SetPersonActive (true);

				targetScript = target as Building_Normal_Service;

				targetPosition = target.transform;

				animator = Self.anim;

			}
			catch(MissingReferenceException)
			{
				MonoBehaviour.Destroy (Self.gameObject);
			}
			
			
		}


	}
}
