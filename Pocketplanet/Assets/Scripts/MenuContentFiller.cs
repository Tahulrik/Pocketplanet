using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public enum InteractionCategory
{
	Buildings,
	Events,
}

public class MenuContentFiller : MonoBehaviour
{
	public InteractionCategory Content;
	public GameObject ContentButton;

	ScrollRect scroller;

	void Start()
	{
		scroller = GetComponentInParent<ScrollRect>();
		foreach (var prefab in Resources.LoadAll<GameObject>(Content.ToString())
			.Where(CardInfo.IsOffered).OrderBy(card => CardInfo.Of(card).Category).ThenBy(CostOf))
			AddCard(prefab);
		gameObject.AddComponent<CardPicker>().Watch(scroller);
		if (Content == InteractionCategory.Buildings)
			gameObject.AddComponent<BuildDrawer>().Bind(scroller);
		else
			gameObject.AddComponent<EventCards>().Fill(ContentButton, gameObject.AddComponent<GodModeCards>());
	}

	static int CostOf(GameObject prefab)
	{
		var cost = prefab.GetComponentInChildren<EventCost>();
		return cost != null ? cost.Cost : 0;
	}

	void AddCard(GameObject prefab)
	{
		var button = Instantiate(ContentButton, transform);
		button.name = prefab.name + " Button";
		button.GetComponentInChildren<DragObjectToWorld>().Bind(prefab, scroller);
	}
}
