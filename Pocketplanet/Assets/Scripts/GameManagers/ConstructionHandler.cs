using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using InteractionTypes;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

public class ConstructionHandler : MonoBehaviour {

	public delegate void ConstructionLimiter(bool value);

	public static event ConstructionLimiter AllowBuilding;

	public GameObject[] Buildings;

	public EventCategory Type;

	//TileInfo[] tiles;
	public int MaxBuilding = 40;
	const float MaxPlacementNudge = 1.5f;

	//resources.load these sites
	GameObject[] ConstructionSite;

	void OnEnable()
	{
		//LeanTouch.OnFingerDown += PlaceBuilding;
		Building.OnDestroyed += CheckBuildingAmount;
		Building.OnConstructed += CheckBuildingAmount;


		ObjectSpawner.Released += PlaceBuilding;

	}

	void OnDisable()
	{
		Building.OnDestroyed -= CheckBuildingAmount;
		Building.OnConstructed -= CheckBuildingAmount;
		ObjectSpawner.Released -= PlaceBuilding;
	}

	void Awake()
	{
		Type = EventCategory.Building;
		Buildings = System.Array.FindAll(Resources.LoadAll<GameObject>("Buildings"),
			prefab => !prefab.TryGetComponent<ILandmark>(out _));
		ConstructionSite = Resources.LoadAll<GameObject> ("ConstructionSites");
	}
	// Use this for initialization
	void Start () {
		//CreateNewBuilding ();
		//StartCoroutine (ContinousBuilding ());

	}

	void CheckBuildingAmount(GameObject GO)
	{
		if (MaxBuilding == 0) {
			AllowBuilding (false);
		}

		if (AllowBuilding != null) {
			if (WorldObjects.ActiveBuildings.Count >= MaxBuilding) {
				AllowBuilding (false);

			} else if (WorldObjects.ActiveBuildings.Count < MaxBuilding) {

                AllowBuilding(true);
				StartCoroutine (ContinousBuilding ());
			}
		}
	}
	


	IEnumerator ContinousBuilding()
	{
		for (int i = WorldObjects.ActiveBuildings.Count; i < MaxBuilding; i++) {
			if (i >= MaxBuilding) {
				StopCoroutine (ContinousBuilding());
				break;
			}
				
			yield return new WaitForSeconds (Random.Range (60, 120));

			if (!CreateNewBuilding ()) {
				i = WorldObjects.ActiveBuildings.Count;
			}

		}
	}

	// Update is called once per frame
	void Update () {


	}
		
	void PlaceBuilding(EventCategory type, Vector2 position, GameObject prefab, bool fromPlayer)
	{
		if (Type != type) {
			return;
		}
		TryPlaceConstructionSite(position, prefab, fromPlayer ? RowPointedAt(position, prefab) : null);
	}

	static SurfaceRow? RowPointedAt(Vector2 position, GameObject prefab)
	{
		if (!BuildRowSelection.ActiveRow.HasValue)
			return null;
		var planet = PlanetHost.Active.Planet;
		return planet.Placement.CheckPointedAt(PlanetFootprint.For(prefab), planet.Frame.ToCoord(position).Arc, BuildRowSelection.ActiveRow.Value).Row;
	}

	public void CreateNewBuildingAtPosition(Vector2 position, GameObject buildingType)
	{
		TryPlaceConstructionSite(position, buildingType);
	}

	public void CreateNewBuildingAtPosition(Vector2 position, GameObject buildingType, bool intersectionCheck)
	{
		TryPlaceConstructionSite(position, buildingType);
	}

	public void CreateNewBuildingsAtRandomPosition(GameObject buildingType, int amount)
	{
		for (int i = 0; i < amount; i++)
			if (!TryBuildAtRandom(buildingType))
				return;
	}

	internal bool TryBuildAtRandom(GameObject buildingType)
	{
		var placement = FindServedPlacement(buildingType) ?? FindRandomPlacement(buildingType);
		if (!placement.HasValue)
			return false;
		PlaceConstructionSite(buildingType, GetConstructionSiteSize(buildingType), placement.Value);
		return true;
	}

	public void UpgradeBuilding(BuildingSize initialSize, GameObject newBuilding, ref int localVar, int upgradeAmount)
	{
		Building_Normal_Residence[] allHouses = FindObjectsOfType<Building_Normal_Residence>();

		foreach (Building_Normal_Residence b in allHouses)
		{
			if (b.buildingSize == initialSize && TryUpgrade(b, newBuilding))
			{
				localVar++;
				if (localVar >= upgradeAmount)
					return;
			}
		}
	}

	public bool UpgradeSelectedBuilding(Building_Normal_Residence house, GameObject newBuilding) =>
		TryUpgrade(house, newBuilding);

	public void CreateNewBuildingAtPosition(Vector2 position)
	{
		var prefab = Buildings[Random.Range(0, Buildings.Length)];
		var placement = FindPlacement(position, prefab);
		if (placement.HasValue)
			PlaceBuilding(prefab, placement.Value);
	}

	public bool CreateNewBuilding()
	{
		var prefab = Buildings[Random.Range(0, Buildings.Length)];
		var placement = FindRandomPlacement(prefab);
		if (!placement.HasValue)
			return false;
		PlaceBuilding(prefab, placement.Value);
		return true;
	}

	bool TryUpgrade(Building oldBuilding, GameObject newBuilding)
	{
		if (oldBuilding == null || !oldBuilding.Ready || oldBuilding.IsOnFire || oldBuilding.IsUnderRepair)
			return false;
		var oldOccupant = oldBuilding.GetComponent<PlanetOccupant>();
		var oldPlacement = CurrentPlacement(oldOccupant);
		if (oldOccupant != null)
			oldOccupant.Release();

		var placement = FindPlacement(oldBuilding.transform.position, newBuilding, oldPlacement?.Row);
		if (!placement.HasValue)
		{
			if (oldPlacement.HasValue)
				oldOccupant.Reserve(oldPlacement.Value);
			return false;
		}

		oldBuilding.GetComponentInChildren<Collider2D>().enabled = false;
		RemoveForUpgradeBuilding(oldBuilding);
		var site = PlaceConstructionSite(newBuilding, GetConstructionSiteSize(newBuilding), placement.Value);
		site.IsUpgrade = true;
		site.InheritedWealth = oldBuilding.Wealth;
		Rehousing.Current?.WaitFor(site, oldBuilding);
		if (oldBuilding is Building_Normal_Residence house)
			site.InheritedRooms = house.Rooms;
		return true;
	}

	PlacementResult? CurrentPlacement(PlanetOccupant occupant)
	{
		if (occupant == null)
			return null;
		var surface = PlanetHost.Active.Planet.Surface;
		foreach (SurfaceRow row in System.Enum.GetValues(typeof(SurfaceRow)))
		{
			if (surface.Row(row).TryGetRange(occupant, out var range))
				return new PlacementResult(PlacementReason.None, row, range);
		}
		return null;
	}

	internal bool TryPlaceConstructionSite(Vector2 position, GameObject buildingType, SurfaceRow? row = null)
	{
		var placement = FindPlacement(position, buildingType, row);
		if (!placement.HasValue)
			return false;
		PlaceConstructionSite(buildingType, GetConstructionSiteSize(buildingType), placement.Value);
		return true;
	}

	PlacementResult? FindPlacement(Vector2 position, GameObject buildingType, SurfaceRow? row = null)
	{
		var planet = PlanetHost.Active.Planet;
		var arc = planet.Frame.ToCoord(position).Arc;
		return planet.Placement.FindNearestValid(PlanetFootprint.For(buildingType), arc, MaxPlacementNudge, row);
	}

	// New residents can't cross the sea on foot, so a home belongs where there is food and a bank already.
	PlacementResult? FindServedPlacement(GameObject buildingType)
	{
		if (!buildingType.TryGetComponent<Building_Normal_Residence>(out _))
			return null;
		var served = LandsWith(shop => (shop.Products & Goods.Food) != 0);
		served.IntersectWith(LandsWith(service => service is Building_Normal_Service_Bank));
		return served.Count == 0 ? null : FindRandomPlacement(buildingType, arc => served.Contains(Reach.Land.LandAt(arc)));
	}

	static HashSet<int> LandsWith(System.Func<Building_Normal_Service, bool> matches)
	{
		var lands = new HashSet<int>();
		foreach (var service in GameHandler.Instance.Finances.Services)
			if (service != null && service.Open && matches(service))
				lands.Add(Reach.Land.LandAt(Reach.ArcOf(service)));
		return lands;
	}

	PlacementResult? FindRandomPlacement(GameObject buildingType, System.Func<float, bool> allowed = null)
	{
		var planet = PlanetHost.Active.Planet;
		var startArc = Random.value * planet.Frame.Circumference;
		return planet.Placement.FindAnywhere(PlanetFootprint.For(buildingType), startArc, allowed);
	}

	public Building_ConstructionSite PlaceConstructionSite(GameObject buildingPrefab, GameObject constructionSize, PlacementResult placement)
	{
		var site = CreateConstructionSite(buildingPrefab, constructionSize);
		PlanetOccupant.On(site.gameObject, OccupantKind.ConstructionSite).Settle(placement);
		return site;
	}

	internal Building_ConstructionSite CreateConstructionSite(GameObject buildingPrefab) =>
		CreateConstructionSite(buildingPrefab, GetConstructionSiteSize(buildingPrefab));

	static Building_ConstructionSite CreateConstructionSite(GameObject buildingPrefab, GameObject constructionSize)
	{
		var newConstructionSite = Instantiate (constructionSize);
		var site = newConstructionSite.GetComponent<Building_ConstructionSite>();
		site.buildingPrefab = buildingPrefab;
		if (buildingPrefab.TryGetComponent<IShapesItsGround>(out _))
			newConstructionSite.AddComponent<ShapedGround>();
		if (buildingPrefab.TryGetComponent<IStandsAcrossLayers>(out _))
			newConstructionSite.AddComponent<AcrossLayers>();
		return site;
	}

	void PlaceBuilding(GameObject buildingPrefab, PlacementResult placement)
	{
		var building = Instantiate (buildingPrefab);
		PlanetOccupant.On(building, OccupantKind.Building).Settle(placement);
		WorldObjects.Targets.Add (building);
	}

	public GameObject GetConstructionSiteSize(GameObject buildingPrefab)
	{
		var size = buildingPrefab.GetComponent<Building>().buildingSize;

		return ConstructionSite [(int)size];
	}

	public void RemoveForUpgradeBuilding(Building building)
	{
		PlanetOccupant.ReleaseFrom(building.gameObject);
		Destroy (building.gameObject, 5);
		WorldObjects.ActiveBuildings.Remove (building.gameObject);
		WorldObjects.Buildings.Remove (building.gameObject);

		if (WorldObjects.BuildingsOnFire.Contains (building.gameObject)) {
			WorldObjects.BuildingsOnFire.Remove (building.gameObject);
		}

		WorldObjects.Targets.Remove (building.gameObject);

		building.RemoveCitizens ();

	}
}
