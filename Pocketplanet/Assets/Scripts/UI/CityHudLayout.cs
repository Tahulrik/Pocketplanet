using UnityEngine;

[RequireComponent(typeof(Canvas))]
public sealed class CityHudLayout : MonoBehaviour
{
	const float Padding = 36f;
	const float LayerWidth = 192f;
	const float LayerHeight = 236f;
	const float StripGap = 10f;
	const float StripShift = -102f;
	const float StripScale = 1.6f;
	[SerializeField] RectTransform status;
	[SerializeField] RectTransform points;
	[SerializeField] RectTransform tray;
	[SerializeField] RectTransform buildings;
	[SerializeField] GameObject eventsButton;
	[SerializeField] RectTransform eventsPanel;
	[SerializeField] RectTransform eventsMenu;

	bool compact;
	float stripHeight;
	float pointsStripHeight;
	public bool TrayOpen { get; private set; }
	internal float FilterHeight { get; set; }
	public float MaxRadiusFraction { get; private set; } = .5f;
	public float TopLeftInset => compact ? Padding + LayerHeight * status.localScale.y : 0f;

	/// <summary>How far the status bar reaches down from the top of the screen, in pixels.</summary>
	internal float HeaderInset => ((status.rect.height * .5f + stripHeight) * status.localScale.y - status.anchoredPosition.y) * ((RectTransform)transform).lossyScale.y;

	void OnEnable()
	{
		ShowEvents(GodMode.Enabled);
		Layout();
	}

	void ShowEvents(bool visible)
	{
		eventsButton.SetActive(visible);
		eventsPanel.gameObject.SetActive(visible);
		if (!visible)
			eventsPanel.anchoredPosition = Vector2.zero;
	}

	/// <summary>Adds room for more readings right below the planet panel, which it follows on every screen shape.</summary>
	internal RectTransform AddStrip(string title, Vector2 size)
	{
		var strip = OverlayFactory.CreateRect(status, title);
		strip.anchorMin = strip.anchorMax = new Vector2(.5f, 0f);
		strip.pivot = new Vector2(.5f, 1f);
		strip.sizeDelta = size;
		strip.localScale = Vector3.one * StripScale;
		strip.anchoredPosition = new Vector2(StripShift, -StripGap);
		stripHeight = StripGap + size.y * StripScale;
		return strip;
	}

	/// <summary>Adds room right below the point counter.</summary>
	internal RectTransform AddPointsStrip(string title, Vector2 size)
	{
		var strip = OverlayFactory.CreateRect(points, title);
		strip.anchorMin = strip.anchorMax = new Vector2(.5f, 0f);
		strip.pivot = new Vector2(.5f, 1f);
		strip.sizeDelta = size;
		strip.anchoredPosition = Vector2.down * StripGap;
		pointsStripHeight = StripGap + size.y;
		return strip;
	}

	void OnRectTransformDimensionsChange()
	{
		if (isActiveAndEnabled)
			Layout();
	}

	void Layout()
	{
		var size = ((RectTransform)transform).rect.size;
		if (size.y <= 0f)
			return;
		float aspect = size.x / size.y;
		compact = aspect >= .75f;
		bool corners = aspect >= 1.25f;
		MaxRadiusFraction = compact && !corners ? .31f : .5f;
		float scale = corners ? Mathf.Min(1f, aspect * .68f) : 1f;
		float y = compact ? -Padding - status.rect.height * scale * .5f : -285f;
		float left = Padding + (LayerWidth + status.rect.width * .5f) * scale;
		float right = Padding + points.rect.width * .5f;
		Position(status, corners ? 0f : .5f, corners ? left : 0f, y, scale);
		Position(points, corners ? 1f : .5f, corners ? -right : 516f, y, 1f);
		if (!compact)
		{
			TrayOpen = false;
			tray.anchoredPosition = Vector2.zero;
		}
	}

	static void Position(RectTransform panel, float anchor, float x, float y, float scale)
	{
		panel.anchorMin = panel.anchorMax = new Vector2(anchor, 1f);
		panel.anchoredPosition = new Vector2(x, y);
		panel.localScale = Vector3.one * scale;
	}

	void LateUpdate()
	{
		if (eventsButton.activeSelf != GodMode.Enabled)
			ShowEvents(GodMode.Enabled);
		if (!compact)
			return;
		// The events clip slides its parent while the menu starts one tray width to the left.
		float buildOffset = Mathf.Abs(buildings.anchoredPosition.x);
		float eventOffset = Mathf.Abs(eventsPanel.anchoredPosition.x + eventsMenu.anchoredPosition.x);
		float closed = Mathf.Clamp01(Mathf.Min(buildOffset, eventOffset) / tray.rect.width);
		TrayOpen = closed < .99f;
		float y = -closed * tray.rect.height;
		if (!Mathf.Approximately(tray.anchoredPosition.y, y))
			tray.anchoredPosition = Vector2.up * y;
	}

	public bool CoversHeader(Vector2 center, float radius)
	{
		return compact && (Touches(status, LayerWidth, stripHeight, center, radius) || Touches(points, 0f, pointsStripHeight, center, radius));
	}

	static bool Touches(RectTransform panel, float extraLeft, float extraBelow, Vector2 center, float radius)
	{
		Vector2 local = panel.InverseTransformPoint(center);
		var rect = panel.rect;
		var nearest = new Vector2(Mathf.Clamp(local.x, rect.xMin - extraLeft, rect.xMax),
			Mathf.Clamp(local.y, rect.yMin - extraBelow, rect.yMax));
		return (local - nearest).magnitude * panel.lossyScale.x < radius;
	}

	public float BottomInset(Vector2 center, float radius)
	{
		if (!compact || Mathf.Abs(center.x - tray.position.x) > tray.rect.width * tray.lossyScale.x * .5f + radius)
			return 0f;
		return ((TrayOpen ? tray.rect.height : 0f) + FilterHeight + 250f) * tray.lossyScale.y;
	}
}
