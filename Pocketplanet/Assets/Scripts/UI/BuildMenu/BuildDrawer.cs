using System.Collections.Generic;
using Buildings;
using Saving;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the cards of one category that can be built where the camera is: on the surface or underground.</summary>
public sealed class BuildDrawer : MonoBehaviour
{
	readonly List<DragObjectToWorld> cards = new List<DragObjectToWorld>();
	ScrollRect tray;
	BuildFilterBar filters;
	CardCategory chosen;
	HashSet<string> standing = new HashSet<string>();
	BuildingReserve reserve;
	bool underground;
	bool godMode;
	bool loading;
	bool stale;

	internal void Bind(ScrollRect scroller)
	{
		tray = scroller;
		GetComponentsInChildren(true, cards);
		filters = BuildFilterBar.On(scroller, Choose);
		reserve = GameHandler.Instance.Reserve;
		reserve.Changed += Expire;
		BuildingArrival.Arrived += Expire;
		ObjectSpawner.Released += OnPlaced;
		Building.OnDestroyed += Expire;
		LookAround();
		Choose(CardCategory.All);
	}

	void OnDestroy()
	{
		if (reserve != null)
			reserve.Changed -= Expire;
		BuildingArrival.Arrived -= Expire;
		ObjectSpawner.Released -= OnPlaced;
		Building.OnDestroyed -= Expire;
	}

	void Expire(GameObject building) => Expire();
	void OnPlaced(EventCategory kind, Vector2 position, GameObject prefab, bool player)
	{
		if (kind == EventCategory.Building && StandingBuildings.Unique(prefab))
			Expire();
	}
	void Expire() => stale = true;

	void LookAround()
	{
		underground = PlanetDistricts.IsUnderground;
		godMode = GodMode.Enabled;
		loading = CitySaver.IsLoading;
		stale = false;
		standing = StandingBuildings.Names();
	}

	// Hiding a card cancels its placement, so the cards stay as they are while one is held.
	void Update()
	{
		if (tray == null || IsUpToDate || ObjectSpawner.Active != null)
			return;
		bool isElsewhere = underground != PlanetDistricts.IsUnderground;
		LookAround();
		if (isElsewhere)
			Choose(chosen);
		else
			ShowCards();
	}

	bool IsUpToDate => !stale && loading == CitySaver.IsLoading && underground == PlanetDistricts.IsUnderground && godMode == GodMode.Enabled;

	// The choice is remembered on a layer that has nothing of the kind, for when the camera comes back.
	void Choose(CardCategory wanted)
	{
		chosen = wanted;
		ShowCards();
		tray.velocity = Vector2.zero;
		tray.content.anchoredPosition = new Vector2(0f, tray.content.anchoredPosition.y);
	}

	void ShowCards()
	{
		var offered = Offered();
		var category = offered.Contains(chosen) ? chosen : CardCategory.All;
		foreach (var card in cards)
		{
			card.AlreadyHere = (card.Info.NeedsGodMode || card.PrefabName == "BlockulaMansion") && standing.Contains(card.PrefabName);
			card.transform.parent.gameObject.SetActive(Fits(card) && (category == CardCategory.All || card.Info.Category == category));
			card.Refresh();
		}
		filters.Show(offered, category, Heading(category));
	}

	bool Fits(DragObjectToWorld card) => card.Info.Underground == underground
		&& (godMode || !card.Info.NeedsGodMode || card.Info.IsReserved && (card.Available > 0 || standing.Contains(card.PrefabName)));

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
