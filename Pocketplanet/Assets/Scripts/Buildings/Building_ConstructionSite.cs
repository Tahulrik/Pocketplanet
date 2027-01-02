using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PocketPlanet.Planet;

namespace Buildings{
	public partial class Building_ConstructionSite : MonoBehaviour, IWorkInProgress, IHarborSite {

		const float BuildingCompletionAmount = 100f;
		public static int ActiveCount { get; private set; }
		internal static event System.Action<Building> Finished;

		void OnEnable() => ActiveCount++;
		void OnDisable() => ActiveCount--;

		public float BuildingProgress = 0f;

		public float buildingSpeed = 10f;

		GameObject currentBuilding;

		public GameObject buildingPrefab;
		bool IHarborSite.IsHarbor => buildingPrefab != null && buildingPrefab.TryGetComponent<Harbor>(out _);
		public HomeRooms InheritedRooms { private get; set; }
		internal BuildingWealth InheritedWealth { private get; set; }
		internal bool IsUpgrade { get; set; }
		/// <summary>The look a bridge gets here, instead of a random one.</summary>
		internal BridgeKind? PlannedLook { get; set; }
		public float Progress => Mathf.Clamp01(BuildingProgress / BuildingCompletionAmount);
		public float SecondsLeft => Mathf.Max(0, BuildingCompletionAmount - BuildingProgress) / Speed;
		float Speed => buildingSpeed > 0 ? buildingSpeed * WorkTimes.Pace(BuildingCompletionAmount / buildingSpeed) : 0;
		internal void Plan(GameObject prefab)
		{
			buildingPrefab = prefab;
			buildingSpeed = BuildingCompletionAmount / WorkTimes.ToBuild(prefab);
		}

		Building building;
		bool buildingConstructed = false;
		Animator anim;
		// Use this for initialization
		void Start () {
			anim = GetComponent<Animator> ();
			if (IsUpgrade)
				UpgradeSiteLook.Dress(this);
			else
				ConstructionCrane.Raise(this);
			if (buildingPrefab.TryGetComponent<Bridge>(out _))
			{
				BridgeSite.Dress(this);
				RoadLayer.Attach(gameObject);
			}

		}

		void Update()
		{
			if (Saving.CitySaver.IsLoading || buildingConstructed)
				return;
			BuildingProgress += Time.deltaTime * Speed;
			if (BuildingProgress >= BuildingCompletionAmount)
				ConstructBuilding();
			else if (buildingSpeed > 0)
				AudioManager.Active?.ConstructionAt(transform.position);
		}

		void ConstructBuilding()
		{
			var newBuilding = Instantiate (buildingPrefab);
			newBuilding.transform.position = transform.position;
			building = newBuilding.GetComponent<Building> ();
			if (InheritedRooms != null && building is Building_Normal_Residence house)
				house.Rooms = InheritedRooms;
			if (InheritedWealth != null)
				building.Wealth = InheritedWealth;
			if (building is Bridge bridge && TryGetComponent<BridgeSite>(out var plan))
				bridge.Kind = plan.Kind;
			buildingConstructed = true;
			building.fromConstruction = true;
			Planet.RotateObjectToSurface (newBuilding);
			TransferReservation (newBuilding);
			WorldObjects.Targets.Add (newBuilding);
			RemoveScaffold ();
		}

		void TransferReservation(GameObject newBuilding)
		{
			var site = GetComponent<PlanetOccupant> ();
			if (site != null)
				site.TransferTo (PlanetOccupant.On (newBuilding, OccupantKind.Building));
		}

		void RemoveScaffold()
		{
			anim.SetTrigger ("Completed");
		}

		public void Completed()
		{
			building.BuildingConstructed ();
			Finished?.Invoke(building);
			if (IsUpgrade)
				CityAudio.Current?.At(CityCue.Celebrate, transform.position, .24f, 1.8f);
			else
				AudioManager.Active?.At(Cue.Build, transform.position, .42f);
			Destroy (gameObject);
		}
	}
}

