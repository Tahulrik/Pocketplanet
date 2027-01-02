using Buildings;
using UnityEngine;
using UnityEngine.UI;

static class NeedIcons
{
	public const int Size = 17;

	public static Image Create(Transform parent, string name, float size)
	{
		var icon = OverlayFactory.CreateImage(parent, name, null, Vector2.one * size, Color.white);
		icon.raycastTarget = false;
		icon.preserveAspect = true;
		var badge = OverlayFactory.CreateImage(icon.transform, "Status", null, Vector2.one * size * .43f, Color.white);
		badge.raycastTarget = false;
		badge.rectTransform.anchoredPosition = Vector2.one * size * .30f;
		var mark = OverlayFactory.CreateText(badge.transform, "", Mathf.RoundToInt(size * .42f));
		mark.rectTransform.sizeDelta = Vector2.one * size;
		mark.alignment = TextAnchor.MiddleCenter;
		mark.color = HudFrame.Ink;
		mark.raycastTarget = false;
		return icon;
	}

	public static void Show(Image icon, BuildingNeed need) => Show(icon, need.Kind switch
		{
			NeedKind.Workers => "Office",
			NeedKind.Goods => "Shop",
			NeedKind.Missiles => "Military",
			NeedKind.Power => "Power",
			NeedKind.Water => "Water",
			NeedKind.Bunker => "Bunker",
			_ => throw new System.ArgumentOutOfRangeException(nameof(need))
		}, need.Level);

	public static void Show(Image icon, string sign, NeedLevel level)
	{
		icon.sprite = BuildingIcons.Load(sign);
		var badge = icon.transform.GetChild(0);
		badge.GetComponent<Image>().color = ColorOf(level);
		badge.GetChild(0).GetComponent<Text>().text = level switch
		{
			NeedLevel.Supplied => "+",
			NeedLevel.Short => "!",
			_ => "×"
		};
	}

	public static Color ColorOf(NeedLevel level) => level switch
	{
		NeedLevel.Supplied => new Color32(102, 217, 132, 255),
		NeedLevel.Short => new Color32(255, 209, 74, 255),
		_ => new Color32(245, 104, 88, 255)
	};
}
