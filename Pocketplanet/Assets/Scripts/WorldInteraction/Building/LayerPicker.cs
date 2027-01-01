using System;
using System.Collections.Generic;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The three layers at the left edge while a building looks for a place. Hovering over one switches to it at once,
/// with the mouse, a finger that slides over them or the finger that holds a new building.
/// </summary>
internal sealed class LayerPicker : MonoBehaviour
{
	const int SortingOrder = 57;
	const float Edge = 24f;
	static readonly Vector2 Size = new(230f, 120f);
	static readonly Vector2 Step = Vector2.up * 132f;

	readonly Dictionary<SurfaceRow, Image> layers = new();
	Func<SurfaceRow?> landing;
	SurfaceRow? hovered;

	/// <summary>For a new building, if it stands in a single layer.</summary>
	public static void Attach(ObjectSpawner spawner, GameObject prefab)
	{
		if (spawner.currentType == EventCategory.Building && !prefab.TryGetComponent<BuriedBuilding>(out _)
			&& !prefab.TryGetComponent<IStandsAcrossLayers>(out _))
			Open(spawner.gameObject, () => spawner.OverWorld ? spawner.Spot.Row : null);
	}

	/// <summary>Lights the layer the building would land in, or the active one while that is unknown.</summary>
	public static void Open(GameObject owner, Func<SurfaceRow?> landing)
	{
		if (BuildRowSelection.Active != null)
			owner.AddComponent<LayerPicker>().Build(landing);
	}

	void Build(Func<SurfaceRow?> shownLayer)
	{
		landing = shownLayer;
		var canvas = OverlayFactory.CreateOverlay(transform, "Layer picker", SortingOrder);
		var column = OverlayFactory.CreateRect(canvas.transform, "Layers");
		column.anchorMin = column.anchorMax = new Vector2(0f, .5f);
		column.anchoredPosition = new Vector2(Edge + Size.x / 2f, 0f);
		foreach (var row in SurfaceRows.FrontToBack)
			layers[row] = AddLayer(column, row, Step * (layers.Count - 1));
	}

	static Image AddLayer(Transform column, SurfaceRow row, Vector2 place)
	{
		var image = OverlayFactory.CreateImage(column, $"{row} layer", null, Size, Color.white);
		HudFrame.Apply(image, HudFrame.Dark, 6f);
		image.rectTransform.anchoredPosition = place;
		OverlayFactory.CreateText(image.transform, $"{row} layer", 30);
		return image;
	}

	void LateUpdate()
	{
		Hover(LayerUnderPointer());
		Light(landing() ?? BuildRowSelection.ActiveRow);
	}

	// A finger that drags the planet may pass over the layers without switching them.
	SurfaceRow? LayerUnderPointer()
	{
		foreach (var finger in LeanTouch.Fingers)
			if (finger.StartedOverGui && At(finger.ScreenPosition) is { } touched)
				return touched;
		return Input.mousePresent && !Input.GetMouseButton(0) ? At(Input.mousePosition) : null;
	}

	SurfaceRow? At(Vector2 screen)
	{
		foreach (var (row, image) in layers)
			if (RectTransformUtility.RectangleContainsScreenPoint(image.rectTransform, screen))
				return row;
		return null;
	}

	// Only on arrival, so a resting mouse doesn't undo a swipe or a key.
	void Hover(SurfaceRow? row)
	{
		if (row == hovered)
			return;
		hovered = row;
		if (row.HasValue)
			BuildRowSelection.Active?.Select(row.Value);
	}

	void Light(SurfaceRow? lit)
	{
		foreach (var (row, image) in layers)
		{
			image.sprite = row == lit ? HudFrame.Selected : HudFrame.Dark;
			image.GetComponentInChildren<Text>().color = row == lit ? HudFrame.Ink : HudFrame.Cream;
		}
	}
}
