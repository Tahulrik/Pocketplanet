#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

internal sealed class DebugButton
{
	readonly Image frame;
	readonly Text label;

	internal RectTransform Rect => frame.rectTransform;

	internal DebugButton(Transform parent, string name, Vector2 size, UnityAction press)
	{
		frame = OverlayFactory.CreateImage(parent, name, null, size, Color.white);
		label = OverlayFactory.CreateText(frame.transform, name, 38);
		BankWidgets.ClickButton(frame, press);
		Show(name, false);
	}

	internal void Show(string text, bool selected)
	{
		HudFrame.Apply(frame, selected ? HudFrame.Selected : HudFrame.Dark, 5f);
		label.text = text;
		label.color = selected ? HudFrame.Ink : HudFrame.Cream;
	}
}
#endif
