using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Keeps the cards of whatever comes by itself out of the events menu, except in god mode.</summary>
internal sealed class GodModeCards : MonoBehaviour
{
	readonly List<GameObject> cards = new();
	bool shown;

	void Start()
	{
		cards.AddRange(GetComponentsInChildren<DragObjectToWorld>(true).Where(card => card.Info.NeedsGodMode)
			.Select(card => card.transform.parent.gameObject));
		Show(GodMode.Enabled);
	}

	internal void Add(GameObject card) => cards.Add(card);

	// Hiding a card cancels its placement, so it stays while one is held.
	void Update()
	{
		if (shown != GodMode.Enabled && ObjectSpawner.Active == null)
			Show(GodMode.Enabled);
	}

	void Show(bool visible)
	{
		shown = visible;
		foreach (var card in cards)
			card.SetActive(visible);
	}
}
