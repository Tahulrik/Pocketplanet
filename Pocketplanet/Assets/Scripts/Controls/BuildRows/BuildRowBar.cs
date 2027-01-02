using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

public sealed class BuildRowBar : MonoBehaviour
{
	SurfaceRow row;
	Image bar;
	Image marker;

	public void Bind(SurfaceRow layer)
	{
		row = layer;
		bar = OverlayFactory.CreateImage(transform, "Bar", null, new Vector2(122f, 34f), Color.white);
		bar.raycastTarget = false;
		bar.rectTransform.anchoredPosition = Vector2.right * 12f;
		marker = OverlayFactory.CreateImage(transform, "Current", UiShapes.Arrow, new Vector2(30f, 24f), HudFrame.Ink);
		marker.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
		marker.rectTransform.anchoredPosition = Vector2.left * 65f;
		marker.raycastTarget = false;
		Highlight(BuildRowSelection.ActiveRow ?? SurfaceRow.Front);
	}

	void OnEnable()
	{
		BuildRowSelection.ActiveRowChanged += Highlight;
		Highlight(BuildRowSelection.ActiveRow ?? SurfaceRow.Front);
	}

	void OnDisable() => BuildRowSelection.ActiveRowChanged -= Highlight;

	void Highlight(SurfaceRow active)
	{
		if (bar == null || marker == null)
			return;
		bool selected = active == row;
		HudFrame.Apply(bar, selected ? HudFrame.Selected : HudFrame.Dark, 4f);
		marker.gameObject.SetActive(selected);
	}
}
