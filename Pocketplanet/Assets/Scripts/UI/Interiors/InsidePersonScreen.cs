using System;
using Buildings;
using UnityEngine;

/// <summary>What the actions of a person do while the player looks into a building.</summary>
internal sealed class InsidePersonScreen : IPersonScreen, IContextMenu
{
	readonly JobMenu cards;
	readonly Action clear;
	readonly Action<Action> leaveFor;
	readonly Building house;
	CitizenPortrait portrait;

	public InsidePersonScreen(Building house, JobMenu cards, Action clear, Action<Action> leaveFor)
	{
		this.cards = cards;
		this.clear = clear;
		this.leaveFor = leaveFor;
		this.house = house;
	}

	public void Choose(CitizenPortrait chosen) => portrait = chosen;

	public void Pick(IPlaceChoice choice) => leaveFor(() => PlacePicker.Open(choice, house));

	public void Follow(Transform person) => leaveFor(() =>
	{
		if (person != null)
			CameraRig.Controller.Follow(person);
	});

	public void ShowInfo(string text)
	{
		clear();
		cards.Open(new InfoCard(portrait.Person.gameObject, text), portrait.Root);
	}

	// The card that was just opened stays.
	public void Close() { }
}
