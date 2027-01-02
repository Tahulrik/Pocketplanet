using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

sealed class ArchButton
{
	static readonly Color Ink = HudFrame.Ink;
	static readonly Color Cream = HudFrame.Cream;
	static readonly Color Gold = HudFrame.Gold;
	static readonly Color PaleGold = new Color32(255, 237, 181, 255);
	static readonly Color Disabled = new Color32(183, 187, 190, 255);
	const float HangingTextShift = 16f;
	const float WideTextShift = 14f;
	const float TextShiftWithoutCost = 8f;
	const float WideAngle = Mathf.PI / 3f;
	const float FullSizeAngle = Mathf.PI / 5f;
	readonly Button button;
	readonly ArchGraphic graphic;
	readonly RectTransform content;
	readonly RectTransform arrow;
	readonly bool secondary;

	public ContextAction Action { get; }
	public ArchSector Sector { get; }
	float Span => (Sector.End - Sector.Start) * Sector.HalfSpan;

	public ArchButton(RectTransform parent, ContextAction action, ArchSector sector, bool secondary,
		System.Action<ArchButton> press)
	{
		Action = action;
		Sector = sector;
		this.secondary = secondary;
		var rect = OverlayFactory.CreateRect(parent, action.Label);
		graphic = rect.gameObject.AddComponent<ArchGraphic>();
		button = rect.gameObject.AddComponent<Button>();
		button.targetGraphic = graphic;
		DeclinedSound.Attach(button);
		var colors = button.colors;
		colors.disabledColor = Color.white;
		button.colors = colors;
		button.onClick.AddListener(() => press(this));
		content = OverlayFactory.CreateRect(rect, "Content");
		CreateContent();
		if (!secondary)
			content.localScale = Vector3.one * Mathf.Min(1f, Span / FullSizeAngle);
		if (action.Children != null)
		{
			var marker = OverlayFactory.CreateImage(rect, "Expand", UiShapes.Arrow, new Vector2(19f, 11f), Ink);
			marker.raycastTarget = false;
			arrow = marker.rectTransform;
		}
	}

	void CreateContent()
	{
		if (secondary && Action.Detail != null)
		{
			CreateChoice();
			return;
		}
		if (Action.Icon != null)
		{
			var icon = OverlayFactory.CreateImage(content, "Icon", Action.Icon, Vector2.one * (secondary ? 108f : 54f), Color.white);
			icon.preserveAspect = true;
			icon.raycastTarget = false;
			if (secondary)
				return;
			icon.rectTransform.anchoredPosition = Vector2.up * (Action.Detail == null ? 16f : 25f);
		}
		var label = OverlayFactory.CreateText(content, Action.Label, 26);
		label.color = Ink;
		if (Action.Icon != null)
			label.rectTransform.anchoredPosition = Vector2.down * (Action.Detail == null ? 29f : 23f);
		if (Action.Detail == null)
			return;
		var cost = OverlayFactory.CreateText(content, Action.Detail, 21);
		cost.color = Ink;
		cost.rectTransform.anchoredPosition = Vector2.down * 50f;
	}

	void CreateChoice()
	{
		var sign = OverlayFactory.CreateImage(content, "Sign", Action.Icon, new Vector2(62, 44), Color.white);
		sign.preserveAspect = true;
		sign.raycastTarget = false;
		sign.rectTransform.anchoredPosition = Vector2.up * 27;
		var label = OverlayFactory.CreateText(content, Action.Label, 18);
		label.color = Ink;
		label.rectTransform.anchoredPosition = Vector2.down * 6;
		var detail = OverlayFactory.CreateText(content, Action.Detail, 15);
		detail.color = Ink;
		detail.rectTransform.anchoredPosition = Vector2.down * 28;
	}

	public void Place(float planetRadius, float inner, float outer, bool selected)
	{
		button.interactable = Action.IsAvailable;
		graphic.color = !button.interactable ? Disabled : selected ? Gold : secondary ? PaleGold : Cream;
		content.rotation = Quaternion.identity;
		if (!graphic.Fit(Sector, inner, outer, planetRadius))
			return;
		var rect = graphic.rectTransform;
		content.anchorMin = content.anchorMax = rect.pivot;
		content.anchoredPosition = TextShift();
		if (arrow == null)
			return;
		arrow.anchorMin = arrow.anchorMax = rect.pivot;
		var offset = Sector.Point(outer - 17f, Sector.MarkFraction) - rect.anchoredPosition;
		arrow.anchoredPosition = offset;
		arrow.localRotation = Quaternion.LookRotation(Vector3.forward, Sector.Point(1f, Sector.MarkFraction));
	}

	// A hanging slice narrows towards its lowest line of text, so the text moves towards the middle of the menu.
	// The corner of the text would touch the health bar in an upright slice, most of all in a wide one, so that text moves outwards.
	Vector2 TextShift()
	{
		var outwards = Sector.Point(1f, .5f);
		if (Sector.Shape == ArchShape.Hanging && Action.Detail != null)
			return -HangingTextShift * outwards;
		if (Sector.Shape != ArchShape.Surface || secondary)
			return Vector2.zero;
		return Span > WideAngle ? WideTextShift * outwards : Action.Detail == null ? TextShiftWithoutCost * outwards : Vector2.zero;
	}

	public void Remove()
	{
		button.gameObject.SetActive(false);
		Object.Destroy(button.gameObject);
	}
}
