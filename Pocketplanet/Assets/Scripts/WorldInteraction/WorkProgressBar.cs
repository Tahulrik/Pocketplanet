using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>How far the work on the selected building is, and how long it still takes.</summary>
internal sealed class WorkProgressBar
{
	public const float Width = 300f;
	const float Height = 66f;
	const float Inset = 12f;
	const float BarHeight = 14f;
	const float Gap = 16f;
	const float Below = 64f;

	readonly RectTransform panel;
	readonly RectTransform fill;
	readonly Text label;
	Building building;
	IWorkInProgress other;
	int shownSeconds = -1;

	IWorkInProgress Work => building != null ? building.Work : other is BuriedBuilding room ? room.Work : other is { Progress: < 1 } ? other : null;
	bool IsPaused => building != null && building.IsOnFire;

	public WorkProgressBar(Transform parent)
	{
		var background = OverlayFactory.CreateImage(parent, "Work progress", null, new Vector2(Width, Height), Color.white);
		HudFrame.Apply(background, HudFrame.Dark, 2.5f);
		background.raycastTarget = false;
		panel = background.rectTransform;
		label = OverlayFactory.CreateText(panel, "", 24);
		label.color = HudFrame.Cream;
		label.rectTransform.offsetMin = new Vector2(0f, Inset + BarHeight);
		float full = Width - 2f * Inset;
		var track = Stripe("Track", full, HudFrame.Ink);
		track.anchoredPosition = new Vector2(Inset, Inset);
		fill = Stripe("Done", full, HudFrame.Gold);
		fill.anchoredPosition = track.anchoredPosition;
		panel.gameObject.SetActive(false);
	}

	RectTransform Stripe(string name, float width, Color color)
	{
		var image = OverlayFactory.CreateImage(panel, name, null, new Vector2(width, BarHeight), color);
		image.raycastTarget = false;
		image.rectTransform.anchorMin = image.rectTransform.anchorMax = image.rectTransform.pivot = Vector2.zero;
		return image.rectTransform;
	}

	public void Follow(GameObject target)
	{
		target.TryGetComponent(out building);
		other = building == null ? target.GetComponent<IWorkInProgress>() : null;
		shownSeconds = -1;
	}

	/// <summary>Below the building where there is room, and otherwise above its menu.</summary>
	public void Place(float roomBelow, float scale, float menuEdge, bool covered)
	{
		var work = covered ? null : Work;
		panel.gameObject.SetActive(work != null);
		if (work == null)
			return;
		panel.anchoredPosition = roomBelow > scale * (Below + Height)
			? Vector2.down * (Below + Height / 2f)
			: Vector2.up * (menuEdge + Gap + Height / 2f);
		panel.rotation = Quaternion.identity;
		fill.sizeDelta = new Vector2(Mathf.Round((Width - 2f * Inset) * work.Progress), BarHeight);
		ShowTime(IsPaused ? int.MaxValue : Mathf.CeilToInt(work.SecondsLeft));
	}

	void ShowTime(int seconds)
	{
		if (seconds == shownSeconds)
			return;
		shownSeconds = seconds;
		label.text = IsPaused ? "Paused by the fire" : WorkTimes.Left(seconds);
	}
}
