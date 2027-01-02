using System;
using System.Collections.Generic;
using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>What an upgrade of a room can add, side by side.</summary>
internal sealed class RoomPickButtons
{
	const float RowWidth = 590;
	const float Gap = 10;
	const float Height = 98;

	readonly RectTransform root;
	readonly Dictionary<RoomPick, (Button button, Text caption)> buttons = new();

	public RoomPickButtons(Transform parent, float y, IReadOnlyList<RoomPick> choices, Action<RoomPick> choose)
	{
		root = OverlayFactory.CreateRect(parent, "Room picks");
		root.anchoredPosition = Vector2.up * y;
		float width = (RowWidth + Gap) / Mathf.Max(1, choices.Count) - Gap;
		for (int i = 0; i < choices.Count; i++)
		{
			var pick = choices[i];
			float x = (width - RowWidth) / 2 + i * (width + Gap);
			var frame = Frame(root, $"More {pick.ToString().ToLowerInvariant()}", x, 0, width, Height, HudFrame.Selected);
			buttons[pick] = (Click(frame, () => choose(pick)), Label(frame.transform, "", choices.Count > 2 ? 24 : 30, Ink, 5));
		}
		Hide();
	}

	/// <summary>Nobody new would come to a full city, so the player can't pay for it.</summary>
	public void Show(IPickRoom room)
	{
		foreach (var (pick, (button, caption)) in buttons)
		{
			bool isFull = pick == RoomPick.People && !GodMode.Enabled && WorldObjects.IsCityFull;
			caption.text = isFull ? "More people\nThe city is full"
				: RoomPickReport.Gain(pick, room.WorthOf(pick)) + (pick == RoomPick.People ? "\nresident" : "");
			Enable(button, !isFull);
		}
		root.gameObject.SetActive(true);
	}

	public void Hide() => root.gameObject.SetActive(false);
}
