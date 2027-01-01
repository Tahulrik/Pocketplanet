using System.Collections.Generic;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The needs icons of one building, side by side.</summary>
sealed class NeedRow
{
	const float IconSize = NeedIcons.Size * 2.5f;
	const float Step = IconSize + 2f;

	readonly RectTransform root;
	readonly List<Image> icons = new();

	public const float Height = IconSize + 6f;
	public float Width => Count * Step;
	public int Count { get; private set; }

	public NeedRow(Transform parent)
	{
		root = OverlayFactory.CreateRect(parent, "Needs");
		root.anchorMin = root.anchorMax = new Vector2(.5f, 0f);
		root.anchoredPosition = Vector2.up * (Height * .5f + 5f);
	}

	public void Show(IReadOnlyList<BuildingNeed> needs)
	{
		Count = needs.Count;
		while (icons.Count < Count)
			icons.Add(CreateIcon());
		for (int i = 0; i < icons.Count; i++)
		{
			icons[i].gameObject.SetActive(i < Count);
			if (i >= Count)
				continue;
			icons[i].sprite = NeedIcons.Of(needs[i].Kind, needs[i].Level);
			icons[i].rectTransform.anchoredPosition = Vector2.right * ((i - (Count - 1) * .5f) * Step);
		}
	}

	Image CreateIcon()
	{
		var icon = OverlayFactory.CreateImage(root, "Need", null, Vector2.one * IconSize, Color.white);
		icon.raycastTarget = false;
		return icon;
	}
}
