using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Citizens.Actions;
using Buildings;

namespace Citizens{

	public class Citizen_Criminal_Robber : Citizen_Criminal {

		public float RobbingSpeed = 1f;

		public float viewRange = 2.5f;


		void OnEnable()
		{
			//Building.OnDestroyed += CheckIfHomeWasDestroyed;
		}

		void Disable()
		{
			//Building.OnDestroyed -= CheckIfHomeWasDestroyed;

		}
			
		protected override void Start ()
		{
			base.Start();
			if (CurrentAction == null)
				PlanCrime();
		}

		internal void PlanCrime()
		{
			if (Random.Range(1, 3) == 1 && WorldObjects.GetBuildingTarget(this) is Building_Normal_Service shop)
			{
				CurrentState = ActionState.RobStore;
				CurrentAction = new RobStoreAction(this, shop);
				return;
			}
			CurrentState = ActionState.RobPerson;
			CurrentAction = new RobPersonAction(this, WorldObjects.GetPersonTarget(this));
		}

		void CheckIfHomeWasDestroyed(GameObject GO)
		{
			print(GO.name);
			try
			{
				print("Inside try");
				try
				{
					if (GO == null)
					{
						print("No GO");
						return;
					}
					if (GO != HomeBuilding.gameObject)
					{
						print("GO is not homebuilding");
						return;
					}
				}
				catch (System.NullReferenceException e)
				{
					Destroy(gameObject);
					return;
				}
				//print ("building destroyed was " + GO.name);
				print("Coroutine started");
				StartCoroutine(GetNewHome ());

			}
			catch(System.NullReferenceException e) {
				print("Catch: " + e);
				Destroy (gameObject);
			}
		}

		IEnumerator GetNewHome()
		{
			yield return new WaitForEndOfFrame ();
			var newHome = FindObjectOfType<Building_PublicService_FireDepartment> ();
			//print ("getting new home");
			if (newHome != null) {
				//print ("new home found");
				HomeBuilding = newHome;
			} 
		}

		protected override void OnDestroy()
		{
			var target = CurrentAction?.CurrentActionTarget;
			if (inBuilding && target != null && target.TryGetComponent<Building>(out var shop))
				shop.PeopleInside.Remove(gameObject);
			base.OnDestroy();
		}

		protected override void Update ()
		{
			if (HomeBuilding == null || HomeBuilding.IsAbandoned)
			{
				Destroy(gameObject);
				return;
			}
			base.Update ();
		}


	}
}
