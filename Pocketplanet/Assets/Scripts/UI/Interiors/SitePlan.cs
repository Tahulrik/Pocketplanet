using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The inside of a building that is still being built. Its rooms are finished one after the other.</summary>
internal sealed class SitePlan
{
	readonly Building_ConstructionSite site;
	readonly GameObject drawer;
	readonly float seconds;

	/// <summary>A copy of the prefab that never wakes up. It only knows which rooms there will be.</summary>
	public Building Building { get; }
	public SpriteRenderer Facade { get; }
	public bool IsStanding => site != null && site.IsUnfinished && WorldPicker.IsPickable(site.gameObject);

	public static bool Exists(Building_ConstructionSite site) =>
		site.IsUnfinished && site.buildingPrefab != null && HouseInterior.Supports(site.buildingPrefab.GetComponent<Building>());

	public SitePlan(Building_ConstructionSite site)
	{
		this.site = site;
		seconds = WorkTimes.Taken(WorkTimes.ToBuild(site.buildingPrefab));
		drawer = new GameObject("Site plan");
		drawer.SetActive(false);
		Building = Object.Instantiate(site.buildingPrefab, drawer.transform).GetComponent<Building>();
		Building.Health = Building.MaxHealth;
		if (Building is Resort resort && site.GetComponent<PlanetOccupant>().Placement is { } plot)
			resort.PlanOn(plot);
		Facade = Draw();
		PlanFromTheGroundUp();
		Refresh();
	}

	// The first room is the one under the roof.
	void PlanFromTheGroundUp()
	{
		int rooms = Building.InteriorRooms.Count;
		for (int i = 0; i < rooms; i++)
			Building.InteriorRooms[i].PlanWork(seconds * (rooms - i) / rooms);
	}

	SpriteRenderer Draw()
	{
		var picture = new GameObject("Planned facade").AddComponent<SpriteRenderer>();
		picture.sprite = Building.Facade.sprite;
		picture.transform.SetPositionAndRotation(site.transform.position, site.transform.rotation);
		picture.transform.localScale = Vector3.Scale(Building.Facade.transform.lossyScale, site.transform.lossyScale);
		return picture;
	}

	public void Refresh()
	{
		foreach (var room in Building.InteriorRooms)
			room.WorkedFor(site.Progress * seconds);
	}

	public void Show(float amount) => Facade.color = new Color(1f, 1f, 1f, amount);

	public void Discard()
	{
		Object.Destroy(drawer);
		if (Facade != null)
			Object.Destroy(Facade.gameObject);
	}
}
