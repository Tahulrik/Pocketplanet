using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Lights up the buildings that something would change, and says how.</summary>
internal sealed class EffectView : MonoBehaviour
{
	const int SortingOrder = 56;
	const float AboveRoof = 44f;
	const float BelowStreet = 1.1f;
	const float RightOfLayers = 262f;
	const float Margin = 12f;
	static readonly Color Good = HudFrame.Mint;
	static readonly Color Bad = new Color32(255, 128, 112, 255);
	static readonly Vector2[] Nothing = { };

	sealed class Mark
	{
		public BuildingOutline Outline;
		public Color Color;
		public string Text;
	}

	readonly Dictionary<Building, Mark> marks = new();
	readonly List<Building> gone = new();
	readonly List<EffectLabel> labels = new();
	readonly LabelGroups groups = new();
	readonly LabelStack stack = new();
	Canvas canvas;
	Transform lineLayer;
	EffectLabel own;
	Material flat;
	bool hasOwn;

	/// <summary>Where the building itself would stand.</summary>
	public float OwnArc { get; set; }

	public static EffectView Create()
	{
		var view = new GameObject("Building effects").AddComponent<EffectView>();
		view.canvas = OverlayFactory.CreateOverlay(view.transform, "Effects", SortingOrder);
		view.lineLayer = view.AddLineLayer();
		// The font shader fills a picture with one colour, and every build has it.
		view.flat = new Material(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.shader);
		view.own = view.AddLabel();
		return view;
	}

	Transform AddLineLayer()
	{
		var layer = OverlayFactory.CreateRect(canvas.transform, "Lines");
		layer.anchorMin = Vector2.zero;
		layer.anchorMax = Vector2.one;
		layer.offsetMin = layer.offsetMax = Vector2.zero;
		return layer;
	}

	EffectLabel AddLabel()
	{
		var label = new EffectLabel(canvas.transform, lineLayer);
		label.Show(false);
		return label;
	}

	public void Show(EffectSurvey survey)
	{
		hasOwn = survey.Itself.Count > 0;
		own.Write(Describe(survey.Itself));
		gone.Clear();
		gone.AddRange(marks.Keys);
		foreach (var effects in survey.Others.GroupBy(effect => effect.Target))
		{
			gone.Remove(effects.Key);
			var mark = MarkOf(effects.Key);
			mark.Color = effects.All(effect => effect.IsGood) ? Good : Bad;
			mark.Text = Describe(effects);
		}
		foreach (var building in gone)
			Remove(building);
	}

	static string Describe(IEnumerable<BuildingEffect> effects) => string.Join("\n",
		effects.Select(effect => $"<color=#{ColorUtility.ToHtmlStringRGB(effect.IsGood ? Good : Bad)}>{effect.Label}</color>"));

	Mark MarkOf(Building building)
	{
		if (!marks.TryGetValue(building, out var mark))
			marks[building] = mark = new Mark { Outline = new BuildingOutline(transform, building, flat) };
		return mark;
	}

	void Remove(Building building)
	{
		marks[building].Outline.Destroy();
		marks.Remove(building);
	}

	void LateUpdate()
	{
		var camera = Camera.main;
		if (camera == null)
			return;
		RemoveLostBuildings();
		stack.Clear();
		PlaceOwn(camera);
		groups.Clear();
		foreach (var (building, mark) in marks)
		{
			mark.Outline.Follow(mark.Color, camera.orthographicSize * 2f);
			var top = OnCanvas(camera, TopOf(building));
			if (new Rect(Vector2.zero, ((RectTransform)canvas.transform).rect.size).Contains(top))
				groups.Add(mark.Text, top);
		}
		groups.Form();
		PlaceLabels();
	}

	void PlaceLabels()
	{
		while (labels.Count < groups.All.Count)
			labels.Add(AddLabel());
		for (int i = 0; i < labels.Count; i++)
		{
			if (i >= groups.All.Count)
			{
				labels[i].Show(false);
				continue;
			}
			labels[i].Write(groups.All[i].Text);
			labels[i].Place(stack.Add(BesideTheLayers(groups.All[i].Top, labels[i].Size.x) + Vector2.up * AboveRoof, labels[i].Size), groups.All[i].Points);
		}
	}

	Vector2 BesideTheLayers(Vector2 point, float width)
	{
		float right = ((RectTransform)canvas.transform).rect.width - Margin - width / 2f;
		return new Vector2(Mathf.Clamp(point.x, RightOfLayers + width / 2f, right), point.y);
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
	void PlaceOwn(Camera camera)
	{
		own.Show(hasOwn);
		if (!hasOwn)
			return;
		var point = OnCanvas(camera, Reach.Frame.ToWorld(new PlanetCoord(OwnArc, -BelowStreet))) + Vector2.down * own.Size.y;
		own.Place(stack.Add(point, own.Size), Nothing);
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
