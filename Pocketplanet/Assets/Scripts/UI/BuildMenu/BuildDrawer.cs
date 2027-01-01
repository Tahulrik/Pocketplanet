using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the cards of one category that can be built where the camera is: on the surface or underground.</summary>
public sealed class BuildDrawer : MonoBehaviour
{
	readonly List<DragObjectToWorld> cards = new List<DragObjectToWorld>();
	ScrollRect tray;
	BuildFilterBar filters;
	CardCategory chosen;
	bool underground;
	bool godMode;

	internal void Bind(ScrollRect scroller)
	{
		tray = scroller;
		GetComponentsInChildren(true, cards);
		filters = BuildFilterBar.On(scroller, Choose);
		underground = PlanetDistricts.IsUnderground;
		godMode = GodMode.Enabled;
		Choose(CardCategory.All);
	}

	// Hiding a card cancels its placement, so the cards stay as they are while one is held.
	void Update()
	{
		if (tray == null || IsUpToDate || ObjectSpawner.Active != null)
			return;
		underground = PlanetDistricts.IsUnderground;
		godMode = GodMode.Enabled;
		Choose(chosen);
	}

	bool IsUpToDate => underground == PlanetDistricts.IsUnderground && godMode == GodMode.Enabled;

	// The choice is remembered on a layer that has nothing of the kind, for when the camera comes back.
	void Choose(CardCategory wanted)
	{
		chosen = wanted;
		var offered = Offered();
		var category = offered.Contains(wanted) ? wanted : CardCategory.All;
		foreach (var card in cards)
			card.transform.parent.gameObject.SetActive(Fits(card) && (category == CardCategory.All || card.Info.Category == category));
		filters.Show(offered, category, Heading(category));
		tray.velocity = Vector2.zero;
		tray.content.anchoredPosition = new Vector2(0f, tray.content.anchoredPosition.y);
	}

	bool Fits(DragObjectToWorld card) => card.Info.Underground == underground && (godMode || !card.Info.NeedsGodMode);

	HashSet<CardCategory> Offered()
	{
		var offered = new HashSet<CardCategory> { CardCategory.All };
		foreach (var card in cards)
			if (Fits(card))
				offered.Add(card.Info.Category);
		return offered;
	}

	string Heading(CardCategory category) => category != CardCategory.All ? category.ToString() : underground ? "Underground buildings" : "All buildings";
}
