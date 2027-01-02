using System;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Asks at the bottom of the screen whether the building goes here, and says what that takes.</summary>
internal sealed class MoveBar
{
	readonly Button confirm;
	readonly Text confirmLabel;

	public MoveBar(Transform owner, string building, float seconds, Action cancel, Action move)
	{
		var bar = new BottomBar(owner, "Move bar", $"Move the {building.ToLowerInvariant()}",
			$"Drag the planet to its new place · takes {WorkTimes.Describe(seconds)}");
		bar.AddButton("Cancel", -1f, HudFrame.Light, cancel);
		confirm = bar.AddButton($"Move here · {GameHandler.Instance.PriceTag(MoveRules.Price)}", 1f, HudFrame.Selected, move);
		DeclinedSound.Attach(confirm);
		confirmLabel = confirm.GetComponentInChildren<Text>();
	}

	public void Show(bool canMove)
	{
		if (confirm.interactable == canMove)
			return;
		HouseWidgets.Enable(confirm, canMove);
		confirmLabel.color = canMove ? HudFrame.Ink : HudFrame.Slate;
	}
}
