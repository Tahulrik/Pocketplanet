using System.Collections.Generic;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The effects on one building as icons with a short text, one above the other. It never catches a finger.</summary>
internal sealed class EffectLabel
{
	public static readonly Color Good = HudFrame.Mint;
	public static readonly Color Bad = new Color32(255, 128, 112, 255);

	const int FontSize = 30;
	const float IconSize = 36f;
	const float RowHeight = 40f;
	const float Gap = 6f;
	const float Edge = 2.5f;

	sealed class Row
	{
		public Image Icon;
		public Text Amount;
	}

	readonly List<Row> rows = new();
	readonly RectTransform root;

	public EffectLabel(Transform parent)
	{
		root = OverlayFactory.CreateRect(parent, "Effect");
		root.anchorMin = root.anchorMax = Vector2.zero;
		root.pivot = new Vector2(.5f, 0f);
	}

	public Vector2 Size => root.sizeDelta * root.localScale.x;

	public float Scale { set => root.localScale = new Vector3(value, value, 1f); }

	public void Write(IReadOnlyList<BuildingEffect> effects, Sprite giver)
	{
		while (rows.Count < effects.Count)
			rows.Add(AddRow());
		float widest = 0f;
		for (int i = 0; i < rows.Count; i++)
		{
			bool used = i < effects.Count;
			rows[i].Icon.gameObject.SetActive(used);
			rows[i].Amount.gameObject.SetActive(used);
			if (used)
				widest = Mathf.Max(widest, Fill(rows[i], effects[i], giver));
		}
		root.sizeDelta = new Vector2(widest, effects.Count * RowHeight);
		for (int i = 0; i < effects.Count; i++)
			Arrange(rows[i], (effects.Count - i - .5f) * RowHeight);
	}

	static float Fill(Row row, BuildingEffect effect, Sprite giver)
	{
		row.Icon.sprite = EffectIcons.Of(effect, giver);
		row.Amount.text = effect.Amount;
		row.Amount.color = effect.IsGood ? Good : Bad;
		return IconSize + Gap + row.Amount.preferredWidth;
	}

	static void Arrange(Row row, float height)
	{
		float width = IconSize + Gap + row.Amount.preferredWidth;
		row.Icon.rectTransform.anchoredPosition = new Vector2((IconSize - width) / 2f, height);
		row.Amount.rectTransform.anchoredPosition = new Vector2(IconSize + Gap - width / 2f, height);
	}

	Row AddRow()
	{
		var icon = OverlayFactory.CreateImage(root, "Icon", null, Vector2.one * IconSize, Color.white);
		icon.raycastTarget = false;
		icon.preserveAspect = true;
		var amount = OverlayFactory.CreateText(root, "", FontSize);
		amount.alignment = TextAnchor.MiddleLeft;
		var edge = amount.gameObject.AddComponent<Outline>();
		edge.effectColor = HudFrame.Ink;
		edge.effectDistance = Vector2.one * Edge;
		icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(.5f, 0f);
		amount.rectTransform.anchorMin = amount.rectTransform.anchorMax = new Vector2(.5f, 0f);
		amount.rectTransform.pivot = new Vector2(0f, .5f);
		amount.rectTransform.sizeDelta = new Vector2(0f, RowHeight);
		return new Row { Icon = icon, Amount = amount };
	}

	/// <summary>Puts the lower middle at a place on the canvas.</summary>
	public void Place(Vector2 position)
	{
		Show(true);
		root.anchoredPosition = position;
	}

	public void Show(bool visible) => root.gameObject.SetActive(visible);

	public void Destroy() => Object.Destroy(root.gameObject);
}
