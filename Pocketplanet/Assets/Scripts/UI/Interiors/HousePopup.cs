using UnityEngine;
using static HouseWidgets;

internal sealed class HousePopup
{
	const float UsualWidth = 660;
	public const float BaseHeight = 374;
	const float Gap = 40;
	const float TipWidth = 9 * FramePixel;
	const float TipLength = 8 * FramePixel;
	const float TipReach = TipLength / 2 - HudFrame.PointerOverlap * FramePixel;
	const float CornerRoom = TipWidth / 2 + 3 * FramePixel;
	readonly float width;
	readonly RectTransform stage;
	readonly RectTransform tip;
	readonly RectTransform paper;
	float Height => Root.sizeDelta.y;

	public RectTransform Root { get; }
	/// <summary>What the pop-up says, which moves up when there is another row below it.</summary>
	public RectTransform Body { get; }

	public HousePopup(RectTransform stage, UnityEngine.Events.UnityAction close, float width = UsualWidth)
	{
		this.width = width;
		this.stage = stage;
		Root = OverlayFactory.CreateRect(stage, "Room details");
		Root.sizeDelta = new Vector2(width, BaseHeight);
		var sheet = Frame(Root, "Paper", 0, 0, width, BaseHeight, HudFrame.Light);
		sheet.raycastTarget = true;
		paper = sheet.rectTransform;
		Body = OverlayFactory.CreateRect(Root, "Body");
		Body.sizeDelta = Root.sizeDelta;
		tip = Panel(Root, "Pointer", 0, 0, TipWidth, TipLength, Color.white, HudFrame.Pointer).rectTransform;
		var dismiss = Panel(Body, "Close details", width / 2 - 47, BaseHeight / 2 - 47, 94, 94, Color.clear);
		Click(dismiss, close);
		Label(Frame(dismiss.transform, "Cross", 0, 0, 62, 62, HudFrame.Selected, 4).transform, "×", 46, Ink, 4);
		Root.gameObject.SetActive(false);
	}

	/// <summary>Changes the height. The upper edge of the body stays at the top.</summary>
	public void Fit(float height)
	{
		Root.sizeDelta = new Vector2(width, height);
		paper.sizeDelta = Root.sizeDelta;
		Body.anchoredPosition = Vector2.up * (height - BaseHeight) / 2;
	}

	public void Place(RectTransform target)
	{
		Vector2 centre = stage.InverseTransformPoint(target.position);
		Vector2 half = target.rect.size * (target.lossyScale.x / stage.lossyScale.x / 2);
		Vector2 limit = Screen.safeArea.size / (2 * stage.localScale.x) - Vector2.one * 22;
		float top = limit.y - 128;
		float sideSpace = limit.x - half.x - Mathf.Abs(centre.x);
		float side = centre.x < -1 ? -1 : 1;
		float above = top - centre.y - half.y;
		float below = centre.y + limit.y - half.y;
		bool outside = sideSpace >= width + Gap;
		if (!outside && Mathf.Max(above, below) < Height + Gap && sideSpace + 2 * Mathf.Abs(centre.x) >= width + Gap)
		{
			outside = true;
			side = -side;
		}
		if (outside)
		{
			float x = centre.x + side * (half.x + Gap + width / 2);
			float y = Mathf.Clamp(centre.y, Height / 2 - limit.y, top - Height / 2);
			Root.anchoredPosition = new Vector2(x, y);
			Point(-side * (width / 2 + TipReach), Along(centre.y - y, Height), 90 * side);
			return;
		}
		float direction = top - centre.y > centre.y + limit.y ? 1 : -1;
		float left = limit.x - width / 2;
		float middle = Mathf.Clamp(centre.x, -left, left);
		float offset = centre.y + direction * (half.y + Gap + Height / 2);
		Root.anchoredPosition = new Vector2(middle, Mathf.Clamp(offset, Height / 2 - limit.y, top - Height / 2));
		Point(Along(centre.x - middle, width), -direction * (Height / 2 + TipReach), direction > 0 ? 180 : 0);
	}

	static float Along(float position, float side)
	{
		float limit = side / 2 - CornerRoom;
		return Mathf.Clamp(position, -limit, limit);
	}

	void Point(float x, float y, float angle)
	{
		tip.anchoredPosition = new Vector2(x, y);
		tip.localRotation = Quaternion.Euler(0, 0, angle);
	}
}
