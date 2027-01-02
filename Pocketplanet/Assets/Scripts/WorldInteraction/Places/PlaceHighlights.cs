using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>A bright edge around every building the player can pick, in all layers.</summary>
internal sealed class PlaceHighlights
{
	readonly Dictionary<Building, BuildingOutline> outlines = new();
	readonly List<Building> gone = new();
	readonly Transform root;
	readonly Material flat;

	public PlaceHighlights(Transform owner)
	{
		root = new GameObject("Places to pick").transform;
		root.SetParent(owner, false);
		// The font shader fills a picture with one colour, and every build has it.
		flat = new Material(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.shader);
	}

	public int Count => outlines.Count;

	public void Show(IEnumerable<Building> places)
	{
		gone.Clear();
		gone.AddRange(outlines.Keys);
		foreach (var place in places)
			if (!gone.Remove(place))
				outlines[place] = new BuildingOutline(root, place, flat);
		foreach (var place in gone)
			Remove(place);
	}

	public void Follow(float viewHeight)
	{
		gone.Clear();
		foreach (var (place, outline) in outlines)
			if (place == null)
				gone.Add(place);
			else
				outline.Follow(HudFrame.Gold, viewHeight);
		foreach (var place in gone)
			Remove(place);
	}

	/// <summary>The one under the finger. The layer in use comes first, then whatever stands in front.</summary>
	public Building At(Vector2 point, float margin)
	{
		Building best = null;
		int bestRank = int.MinValue;
		foreach (var place in outlines.Keys)
		{
			if (place == null || place.Facade == null || !WorldPicker.Covers(place.Facade, point, margin))
				continue;
			int rank = RankOf(place);
			if (rank <= bestRank)
				continue;
			best = place;
			bestRank = rank;
		}
		return best;
	}

	static int RankOf(Building place) => (RowDepthStyle.IsInteractiveObject(place.gameObject) ? 1 << 20 : 0)
		+ (place.TryGetComponent<SortingGroup>(out var row) ? row.sortingOrder : 0);

	void Remove(Building place)
	{
		outlines[place].Destroy();
		outlines.Remove(place);
	}

	public void Destroy()
	{
		Object.Destroy(root.gameObject);
		Object.Destroy(flat);
	}
}
