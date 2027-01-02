using UnityEngine;
using UnityEngine.UI;

/// <summary>A small gold sign that says somebody is a special guest and not a resident.</summary>
internal static class GuestTag
{
	const string Words = "Guest";

	public static RectTransform Create(Transform parent, Vector2 size, int letters, float pixel)
	{
		var sign = OverlayFactory.CreateImage(parent, "Guest tag", null, size, Color.white);
		HudFrame.Apply(sign, HudFrame.Selected, pixel);
		sign.raycastTarget = false;
		Text text = OverlayFactory.CreateText(sign.transform, Words, letters);
		text.color = HudFrame.Ink;
		text.rectTransform.anchoredPosition = Vector2.up * pixel;
		return sign.rectTransform;
	}
}
