using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

sealed class ArchButton
{
	static readonly Color Ink = new Color32(25, 36, 66, 255);
	static readonly Color Cream = new Color32(255, 249, 232, 255);
	static readonly Color Gold = new Color32(255, 211, 100, 255);
	static readonly Color PaleGold = new Color32(255, 237, 181, 255);
	static readonly Color Disabled = new Color32(183, 187, 190, 255);
	readonly Button button;
	readonly ArchGraphic graphic;
	readonly RectTransform content;
	readonly RectTransform arrow;
	readonly bool secondary;

	public ContextAction Action { get; }
	public ArchSector Sector { get; }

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
		button.onClick.AddListener(() => press(this));
		content = OverlayFactory.CreateRect(rect, "Content");
		CreateContent();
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
		var sign = OverlayFactory.CreateImage(content, "Sign", Action.Icon, new Vector2(62, 28), Color.white);
		sign.preserveAspect = true;
		sign.raycastTarget = false;
		sign.rectTransform.anchoredPosition = Vector2.up * 23;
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
		if (arrow == null)
			return;
		arrow.anchorMin = arrow.anchorMax = rect.pivot;
		var offset = Sector.Point(outer - 17f, Sector.MarkFraction) - rect.anchoredPosition;
		arrow.anchoredPosition = offset;
		arrow.localRotation = Quaternion.LookRotation(Vector3.forward, Sector.Point(1f, Sector.MarkFraction));
	}

	public void Remove()
	{
		button.gameObject.SetActive(false);
		Object.Destroy(button.gameObject);
	}
}
