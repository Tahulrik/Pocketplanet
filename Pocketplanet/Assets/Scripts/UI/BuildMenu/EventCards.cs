using UnityEngine;
using UnityEngine.UI;

/// <summary>The cards of the events menu that need no place. A tap starts one and tells what to expect.</summary>
internal sealed class EventCards : MonoBehaviour
{
	const float TooltipSeconds = 3f;

	readonly Vector3[] corners = new Vector3[4];
	HudTooltip tooltip;
	float hideAt;

	internal void Fill(GameObject template, GodModeCards godModeCards)
	{
		tooltip = new HudTooltip(null);
		foreach (var happening in GodModeEvent.All)
			godModeCards.Add(AddCard(template, happening));
	}

	GameObject AddCard(GameObject template, GodModeEvent happening)
	{
		var button = Instantiate(template, transform);
		button.name = happening.Name + " Button";
		button.GetComponentInChildren<Text>().text = "Free";
		var placing = button.GetComponentInChildren<DragObjectToWorld>();
		var card = (RectTransform)placing.transform;
		Destroy(placing);
		var frame = card.GetComponent<Image>();
		HudFrame.Apply(frame, HudFrame.Dark, 9f);
		_ = new CardFace(card, card.Find("SelectionImage").GetComponent<Image>(), BuildingIcons.Load(happening.Icon), happening.Name);
		BankWidgets.ClickButton(frame, () => Begin(happening, card));
		return button;
	}

	void Begin(GodModeEvent happening, RectTransform card)
	{
		string detail = happening.Start();
		card.GetWorldCorners(corners);
		tooltip.Show(happening.Name, detail, (corners[1] + corners[2]) / 2f);
		hideAt = Time.unscaledTime + TooltipSeconds;
	}

	void Update()
	{
		if (Time.unscaledTime >= hideAt)
			tooltip.Hide();
	}

	void OnDisable() => tooltip?.Hide();

	void OnDestroy() => tooltip?.Destroy();
}
