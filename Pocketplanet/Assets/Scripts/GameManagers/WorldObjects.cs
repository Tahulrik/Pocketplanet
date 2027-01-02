using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;
using Citizens;
using System.Linq;


public static class WorldObjects {

    public static int maxPeople = 100;

	/// <summary>Guests of the city take nobody's place.</summary>
	internal static bool IsCityFull => People.Count >= maxPeople
		&& People.Count - (CityGuests.Current != null ? CityGuests.Current.All.Count : 0)
			- People.Count(person => person is Citizen_Criminal) >= maxPeople;

	public static Transform Planet;

	public static List<GameObject> Targets = new List<GameObject>(0);

	public static List<CitizenBehaviour> People = new List<CitizenBehaviour>(0);
	public static List<GameObject> ActivePeople = new List<GameObject>(0);

	public static List<GameObject> Buildings = new List<GameObject> (0);
	public static List<GameObject> ValidTargets = new List<GameObject>(0);


	//Remove active buildings at some point
	public static List<GameObject> ActiveBuildings = new List<GameObject>(0);
	public static List<GameObject> BuildingsOnFire = new List<GameObject>(0);

	public static CitizenBehaviour GetPersonTarget(CitizenBehaviour invoker)
	{
		CitizenBehaviour chosen = null;
		int count = 0;
		foreach (var target in ValidTargets)
		{
			if (target == null || target == invoker.gameObject || !target.TryGetComponent<CitizenBehaviour>(out var person) || !Reach.SameLand(invoker, person))
				continue;
			if (Random.Range(0, ++count) == 0)
				chosen = person;
		}
		return chosen;
	}

	public static Building GetBuildingTarget(CitizenBehaviour invoker)
	{
		

		try
		{
			var buildingTargets = new List<GameObject> (0);

			for (int i = 0; i < ValidTargets.Count; i++) {
				if (ValidTargets [i] != null && ValidTargets [i].GetComponent<Building> () && Reach.CanReach(invoker, ValidTargets [i].transform)) {
					buildingTargets.Add (ValidTargets [i]);
				}
			}

			if(buildingTargets.Count > 0)
			{
				var rand = Random.Range (0, buildingTargets.Count);
				return buildingTargets [rand].GetComponent<Building>();
			}
		}
		catch(System.Exception ex) {
			if (ex is MissingReferenceException || ex is System.ArgumentOutOfRangeException) {
				return null;
			
			}
		}
		return null;
	}

	public static GameObject GetClosestTarget(GameObject Self, List<GameObject> targets)
	{
		GameObject tMin = null;
		float minDist = Mathf.Infinity;
		Vector3 currentPos = Self.transform.position;
		for (int i = 0; i < targets.Count; i++) {
			float dist = Vector3.Distance(targets[i].transform.position, currentPos);
			if (dist < minDist)
			{
				tMin = targets[i];
				minDist = dist;
			}
		}

		return tMin;
	}
}
