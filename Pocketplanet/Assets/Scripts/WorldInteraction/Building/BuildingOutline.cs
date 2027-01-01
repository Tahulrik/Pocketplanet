using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>A bright edge around a building that stands. It lies behind the building's layer and follows its picture.</summary>
internal sealed class BuildingOutline
{
	const int Sides = 8;
	const float EdgeInViewHeights = .007f;

	readonly SpriteRenderer[] edges = new SpriteRenderer[Sides];
	readonly Transform root;
	readonly SortingGroup group;
	readonly Building building;

	public BuildingOutline(Transform owner, Building building, Material flat)
	{
		this.building = building;
		root = new GameObject("Outline").transform;
		root.SetParent(owner, false);
		group = root.gameObject.AddComponent<SortingGroup>();
		for (int i = 0; i < Sides; i++)
		{
			edges[i] = new GameObject("Edge").AddComponent<SpriteRenderer>();
			edges[i].transform.SetParent(root, false);
			edges[i].sharedMaterial = flat;
		}
	}

	public void Follow(Color color, float viewHeight)
	{
		var facade = building.Facade;
		root.gameObject.SetActive(facade != null && facade.enabled);
		if (!root.gameObject.activeSelf)
			return;
		if (building.TryGetComponent<SortingGroup>(out var row))
			group.sortingOrder = row.sortingOrder - 1;
		var place = facade.transform;
		root.SetPositionAndRotation(place.position, place.rotation);
		root.localScale = place.lossyScale;
		float edge = viewHeight * EdgeInViewHeights;
		for (int i = 0; i < Sides; i++)
		{
			edges[i].sprite = facade.sprite;
			edges[i].flipX = facade.flipX;
			edges[i].color = color;
			edges[i].transform.position = place.position + Quaternion.Euler(0f, 0f, 360f * i / Sides) * Vector3.up * edge;
		}
	}

	public void Destroy() => Object.Destroy(root.gameObject);
}
