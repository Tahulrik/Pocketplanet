using System;
using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>The two things an upgrade of a home room can add, side by side.</summary>
internal sealed class RoomPickButtons
{
	const float Width = 290;
	const float Height = 98;

	readonly RectTransform root;
	readonly Button people;
	readonly Text peopleCaption;

	public RoomPickButtons(Transform parent, float y, Action<RoomPick> choose)
	{
		root = OverlayFactory.CreateRect(parent, "Room picks");
		root.anchoredPosition = Vector2.up * y;
		(people, peopleCaption) = Add(-Width / 2 - 5, "More people", () => choose(RoomPick.People));
		Add(Width / 2 + 5, "More happiness", () => choose(RoomPick.Happiness)).caption.text =
			$"Happiness +{HomeRoom.HappinessPerPick}";
		Hide();
	}

	(Button button, Text caption) Add(float x, string name, UnityEngine.Events.UnityAction press)
	{
		var frame = Frame(root, name, x, 0, Width, Height, HudFrame.Selected);
		var button = Click(frame, press);
		return (button, Label(frame.transform, "", 30, Ink, 5));
	}

	/// <summary>Nobody new would come to a full city, so the player can't pay for it.</summary>
	public void Show()
	{
		bool isFull = WorldObjects.IsCityFull;
		peopleCaption.text = isFull ? "More people\nThe city is full" : $"{RoomPickReport.People(HomeRoom.PeoplePerPick)}\nresident";
		Enable(people, !isFull);
		root.gameObject.SetActive(true);
	}

	public void Hide() => root.gameObject.SetActive(false);
}
