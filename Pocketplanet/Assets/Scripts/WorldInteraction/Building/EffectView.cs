using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Lights up the buildings that something would change, and shows the effect above each.</summary>
internal sealed class EffectView : MonoBehaviour
{
	const int SortingOrder = 56;
	const float AboveRoof = 8f;
	const float BelowStreet = 1.1f;
	const float FullSizeOrtho = 9f;
	const float SmallestScale = .72f;

	sealed class Mark
	{
		public BuildingOutline Outline;
		public EffectLabel Label;
		public Color Color;
	}

	readonly Dictionary<Building, Mark> marks = new();
	readonly List<Building> gone = new();
	readonly List<KeyValuePair<Building, Mark>> lowestFirst = new();
	readonly LabelStack stack = new();
	Canvas canvas;
	EffectLabel own;
	Sprite giver;
	Material flat;
	bool hasOwn;

	/// <summary>Where the building itself would stand.</summary>
	public float OwnArc { get; set; }

	/// <summary>The giver is the icon of the building that causes the effects.</summary>
	public static EffectView Create(Sprite giver)
	{
		var view = new GameObject("Building effects").AddComponent<EffectView>();
		view.giver = giver;
		view.canvas = OverlayFactory.CreateOverlay(view.transform, "Effects", SortingOrder);
		// The font shader fills a picture with one colour, and every build has it.
		view.flat = new Material(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.shader);
		view.own = new EffectLabel(view.canvas.transform);
		view.own.Show(false);
		return view;
	}

	public void Show(EffectSurvey survey)
	{
		hasOwn = survey.Itself.Count > 0;
		own.Write(survey.Itself, giver);
		gone.Clear();
		gone.AddRange(marks.Keys);
		foreach (var effects in survey.Others.GroupBy(effect => effect.Target))
		{
			gone.Remove(effects.Key);
			var mark = MarkOf(effects.Key);
			mark.Color = effects.All(effect => effect.IsGood) ? EffectLabel.Good : EffectLabel.Bad;
			mark.Label.Write(effects.ToList(), giver);
		}
		foreach (var building in gone)
			Remove(building);
	}

	Mark MarkOf(Building building)
	{
		if (!marks.TryGetValue(building, out var mark))
			marks[building] = mark = new Mark { Outline = new BuildingOutline(transform, building, flat), Label = new EffectLabel(canvas.transform) };
		return mark;
	}

	void Remove(Building building)
	{
		marks[building].Outline.Destroy();
		marks[building].Label.Destroy();
		marks.Remove(building);
	}

	void LateUpdate()
	{
		var camera = Camera.main;
		if (camera == null)
			return;
		RemoveLostBuildings();
		// From far away the buildings are small, and full labels would pile up high above them.
		float scale = Mathf.Clamp(FullSizeOrtho / camera.orthographicSize, SmallestScale, 1f);
		stack.Clear();
		PlaceOwn(camera, scale);
		foreach (var mark in marks.Values)
			mark.Label.Scale = scale;
		SortLabels();
		foreach (var (building, mark) in lowestFirst)
		{
			mark.Outline.Follow(mark.Color, camera.orthographicSize * 2f);
			mark.Label.Place(stack.Add(OnCanvas(camera, TopOf(building)) + Vector2.up * AboveRoof, mark.Label.Size));
		}
	}

	// A short label lifted over a tall one would float far above its building.
	void SortLabels()
	{
		lowestFirst.Clear();
		lowestFirst.AddRange(marks);
		lowestFirst.Sort((a, b) => a.Value.Label.Size.y.CompareTo(b.Value.Label.Size.y));
	}

	void RemoveLostBuildings()
	{
		gone.Clear();
		foreach (var building in marks.Keys)
			if (building == null)
				gone.Add(building);
		foreach (var building in gone)
			Remove(building);
	}

	// Below the street, where neither the finger nor the held picture covers it.
	void PlaceOwn(Camera camera, float scale)
	{
		own.Scale = scale;
		own.Show(hasOwn);
		if (!hasOwn)
			return;
		var point = OnCanvas(camera, Reach.Frame.ToWorld(new PlanetCoord(OwnArc, -BelowStreet))) + Vector2.down * own.Size.y;
		own.Place(stack.Add(point, own.Size));
	}

	static Vector2 TopOf(Building building)
	{
		var facade = building.Facade;
		return facade == null || facade.sprite == null ? building.transform.position
			: facade.transform.TransformPoint(new Vector3(facade.sprite.bounds.center.x, facade.sprite.bounds.max.y));
	}

	Vector2 OnCanvas(Camera camera, Vector2 world) => (Vector2)camera.WorldToScreenPoint(world) / canvas.scaleFactor;

	void OnDestroy() => Destroy(flat);
}
