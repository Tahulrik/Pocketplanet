using System;
using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>The small menu beside a building in the city that asks for a spot in it.</summary>
internal sealed class PlaceMenu : MonoBehaviour
{
	const int AboveCity = 200;
	static PlaceMenu current;
	Building place;
	RectTransform stage;
	RectTransform spot;
	JobMenu menu;

	public static bool IsOpen => current != null;

	public static void Open(Building place, Func<JobMenu, IJobCard> card)
	{
		if (CityInterior.IsOpen || place == null || place.Facade == null || Camera.main == null)
			return;
		var canvas = OverlayFactory.CreateOverlay(null, "Place menu", AboveCity);
		canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		current = canvas.gameObject.AddComponent<PlaceMenu>();
		current.Build(place, card);
	}

	public static void Close()
	{
		if (!IsOpen)
			return;
		Destroy(current.gameObject);
		current = null;
	}

	void Build(Building asked, Func<JobMenu, IJobCard> card)
	{
		place = asked;
		var outside = Panel(transform, "Outside", 0, 0, 0, 0, Color.clear);
		outside.rectTransform.anchorMin = Vector2.zero;
		outside.rectTransform.anchorMax = Vector2.one;
		Click(outside, () => menu.Dismiss());
		stage = OverlayFactory.CreateRect(transform, "Stage");
		spot = OverlayFactory.CreateRect(stage, "Place");
		Follow();
		menu = new JobMenu(stage, Close);
		menu.Open(card(menu), spot);
	}

	void Follow()
	{
		var area = Screen.safeArea;
		bool wide = area.width > area.height * 1.32f;
		stage.localScale = Vector3.one * Mathf.Min(area.width / (wide ? 2280 : 1080), area.height / (wide ? 1120 : 1380));
		stage.position = area.center;
		var camera = Camera.main;
		var bounds = place.Facade.bounds;
		spot.position = (Vector2)camera.WorldToScreenPoint(bounds.center);
		float pixelsPerUnit = camera.pixelHeight / (2 * camera.orthographicSize);
		spot.sizeDelta = (Vector2)bounds.size * pixelsPerUnit / stage.localScale.x;
	}

	void LateUpdate()
	{
		if (place == null || place.Facade == null || Camera.main == null || GameHandler.Instance == null)
		{
			Close();
			return;
		}
		if (CancelInput.TryUse())
		{
			menu.StepBack();
			return;
		}
		Follow();
		menu.Update();
		menu.Layout();
	}

	void OnDestroy()
	{
		if (current == this)
			current = null;
	}
}
