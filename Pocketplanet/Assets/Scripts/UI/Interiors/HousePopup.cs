using UnityEngine;
using static HouseWidgets;

internal sealed class HousePopup
{
	const float Width = 660;
	const float Height = 374;
	const float Gap = 40;
	readonly RectTransform stage;
	readonly RectTransform tip;

	public RectTransform Root { get; }

	public HousePopup(RectTransform stage, UnityEngine.Events.UnityAction close)
	{
		this.stage = stage;
		Root = OverlayFactory.CreateRect(stage, "Room details");
		Root.sizeDelta = new Vector2(Width, Height);
		Panel(Root, "Shadow", 0, -10, Width + 16, Height + 16, new Color32(9, 15, 32, 130));
		tip = Panel(Root, "Pointer", 0, 0, 68, 46, Cream, UiShapes.Arrow).rectTransform;
		Panel(Root, "Paper", 0, 0, Width, Height, Cream).raycastTarget = true;
		var dismiss = Panel(Root, "Close details", Width / 2 - 47, Height / 2 - 47, 94, 94, Color.clear);
		Click(dismiss, close);
		Label(dismiss.transform, "×", 54, Ink);
		Root.gameObject.SetActive(false);
	}

	public void Place(RectTransform target)
	{
		Vector2 centre = stage.InverseTransformPoint(target.position);
		Vector2 half = target.rect.size * (target.lossyScale.x / stage.lossyScale.x / 2);
		Vector2 limit = Screen.safeArea.size / (2 * stage.localScale.x) - Vector2.one * 22;
		float top = limit.y - 128;
		float sideSpace = limit.x - half.x - Mathf.Abs(centre.x);
		float side = centre.x < -1 ? -1 : 1;
		if (sideSpace >= Width + Gap)
		{
			float x = centre.x + side * (half.x + Gap + Width / 2);
			float y = Mathf.Clamp(centre.y, Height / 2 - limit.y, top - Height / 2);
			Root.anchoredPosition = new Vector2(x, y);
			Point(-side * (Width / 2 + 13), centre.y - y, 90 * side);
			return;
		}
		float direction = top - centre.y > centre.y + limit.y ? 1 : -1;
		float left = limit.x - Width / 2;
		float middle = Mathf.Clamp(centre.x, -left, left);
		float offset = centre.y + direction * (half.y + Gap + Height / 2);
		Root.anchoredPosition = new Vector2(middle, Mathf.Clamp(offset, Height / 2 - limit.y, top - Height / 2));
		Point(centre.x - middle, -direction * (Height / 2 + 13), direction > 0 ? 180 : 0);
	}

	void Point(float x, float y, float angle)
	{
		const float Edge = 13;
		tip.anchoredPosition = new Vector2(Mathf.Clamp(x, -Width / 2 - Edge, Width / 2 + Edge),
			Mathf.Clamp(y, -Height / 2 - Edge, Height / 2 + Edge));
		tip.localRotation = Quaternion.Euler(0, 0, angle);
	}
}
