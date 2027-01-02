using System;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A tip at the bottom of the screen, or at its left when that is wide, while the camera shows what it is about. The city waits meanwhile.</summary>
internal sealed class TipDialog : MonoBehaviour
{
	const int SortingOrder = UndergroundMap.SortingOrder + 10;
	const float Edge = 40f;
	const float Padding = 48f;
	const float MostWidth = 940f;
	// On a wide screen the middle stays free for what the tip is about.
	const float WidthBesideSubject = .34f;
	const float IconSize = 110f;
	const float TitleHeight = 90f;
	const int TextSize = 38;
	static readonly Vector2 ButtonSize = new(260f, 96f);
	static TipDialog current;

	Canvas canvas;
	RectTransform panel;
	CityHudVisibility hud;
	Action closed;
	float pace;
	bool isBeside;

	internal static bool IsOpen => current != null;

	internal static void Open(Tip tip, GameObject subject, bool showsSwipe, Action closed)
	{
		ClearSelection();
		var canvas = OverlayFactory.CreateOverlay(null, "Tip", SortingOrder);
		current = canvas.gameObject.AddComponent<TipDialog>();
		current.Build(canvas, tip, closed);
		PointAt(subject);
		if (showsSwipe)
			LayerSwipeDemo.Play(canvas.transform);
		else
			current.HideHud();
	}

	static void ClearSelection()
	{
		if (FindAnyObjectByType<WorldTapSelector>() is { } selector)
			selector.Selection.Clear();
	}

	void Build(Canvas own, Tip tip, Action whenClosed)
	{
		canvas = own;
		closed = whenClosed;
		pace = Time.timeScale;
		Time.timeScale = 0f;
		CoverScreen();
		Canvas.ForceUpdateCanvases();
		Write(tip);
	}

	void CoverScreen()
	{
		var cover = OverlayFactory.CreateImage(transform, "Cover", null, Vector2.zero, Color.clear).rectTransform;
		cover.anchorMin = Vector2.zero;
		cover.anchorMax = Vector2.one;
	}

	void Write(Tip tip)
	{
		var screen = ((RectTransform)transform).rect;
		isBeside = screen.width > screen.height;
		float width = Mathf.Min(MostWidth, isBeside ? screen.width * WidthBesideSubject : screen.width - 2f * Edge);
		panel = HouseWidgets.Frame(transform, "Panel", 0f, 0f, width, 0f, HudFrame.Light).rectTransform;
		panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(isBeside ? 0f : .5f, 0f);
		float top = Padding;
		if (tip.Signs.Count > 0)
			top += ShowSigns(tip, top);
		var title = AddText(tip.Title, 50, top, TitleHeight, width);
		float titleHeight = Mathf.Max(TitleHeight, title.preferredHeight + Padding * .6f);
		title.rectTransform.sizeDelta = new Vector2(width - 2f * Padding, titleHeight);
		top += titleHeight;
		var text = AddText(tip.Text, TextSize, top, 0f, width);
		float height = text.preferredHeight;
		text.rectTransform.sizeDelta = new Vector2(width - 2f * Padding, height);
		top += height + Padding * .7f;
		AddButton(top);
		panel.sizeDelta = new Vector2(width, top + ButtonSize.y + Padding);
		Place();
	}

	float ShowSigns(Tip tip, float top)
	{
		for (int i = 0; i < tip.Signs.Count; i++)
		{
			var icon = OverlayFactory.CreateImage(panel, "Sign", BuildingIcons.Load(tip.Signs[i]), Vector2.one * IconSize, Color.white);
			icon.raycastTarget = false;
			icon.preserveAspect = true;
			HangAt(icon.rectTransform, top, (i - (tip.Signs.Count - 1) * .5f) * (IconSize + 30f));
		}
		return IconSize;
	}

	Text AddText(string words, int size, float top, float height, float width)
	{
		var text = HouseWidgets.Label(panel, words, size, HudFrame.Ink);
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		HangAt(text.rectTransform, top);
		text.rectTransform.sizeDelta = new Vector2(width - 2f * Padding, height);
		return text;
	}

	void AddButton(float top)
	{
		var face = HouseWidgets.Frame(panel, "Got it", 0f, 0f, ButtonSize.x, ButtonSize.y, HudFrame.Selected);
		HangAt(face.rectTransform, top);
		HouseWidgets.Label(face.transform, "Got it", 40, HudFrame.Ink, 4f);
		HouseWidgets.Click(face, Close);
	}

	static void HangAt(RectTransform rect, float top, float side = 0f)
	{
		rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 1f);
		rect.anchoredPosition = new Vector2(side, -top);
	}

	void Place()
	{
		var corner = Screen.safeArea.min / canvas.scaleFactor + Edge * Vector2.one;
		panel.anchoredPosition = isBeside ? corner : Vector2.up * corner.y;
	}

	static void PointAt(GameObject subject)
	{
		if (!RowDepthStyle.IsInteractiveObject(subject))
			BuildRowSelection.Active?.Select(subject.GetComponent<RowDepthStyle>().Row);
		CameraRig.Controller.ShowPlace(subject.transform.position, IsSmall(subject));
	}

	static bool IsSmall(GameObject subject) =>
		subject.TryGetComponent<Citizens.CitizenBehaviour>(out _) || subject.TryGetComponent<VillainFlight>(out _);

	void HideHud()
	{
		hud = new CityHudVisibility(canvas);
		hud.Fade(1f);
	}

	void Update()
	{
		Place();
		if (CancelInput.TryUse())
			Close();
	}

	void Close()
	{
		closed?.Invoke();
		closed = null;
		CameraRig.Controller.LeavePlace();
		Destroy(gameObject);
	}

	void OnDestroy()
	{
		Time.timeScale = pace;
		hud?.Restore();
		if (current == this)
			current = null;
	}
}
