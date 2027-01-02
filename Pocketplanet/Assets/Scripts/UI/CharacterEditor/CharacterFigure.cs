using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>A person drawn large, who blinks now and then.</summary>
internal sealed class CharacterFigure
{
	const float Width = 92;
	const float Height = 152;
	const float EyeLine = 56;
	const float BlinkSeconds = .13f;

	readonly Transform looks;
	RectTransform eyes;
	float nextBlink;

	public RectTransform Root { get; }

	public CharacterFigure(Transform parent, Citizen person)
	{
		looks = person.transform.Find(WorkUniform.LooksPath);
		Root = OverlayFactory.CreateRect(parent, "Figure");
		Root.sizeDelta = new Vector2(Width, Height);
	}

	public void Draw()
	{
		for (int i = Root.childCount - 1; i >= 0; i--)
			Object.Destroy(Root.GetChild(i).gameObject);
		eyes = null;
		foreach (var layer in CitizenLayers.Visible(looks))
		{
			var part = Panel(Root, layer.name, 0, 0, Width, Height, layer.color, layer.sprite).rectTransform;
			if (layer.name != "Eyes")
				continue;
			eyes = part;
			eyes.pivot = new Vector2(.5f, 1 - EyeLine / Height);
			eyes.anchoredPosition = Vector2.up * (Height / 2 - EyeLine);
		}
	}

	public void Blink()
	{
		if (eyes == null)
			return;
		if (Time.unscaledTime > nextBlink + BlinkSeconds)
			nextBlink = Time.unscaledTime + Random.Range(2f, 5f);
		eyes.localScale = new Vector3(1, Time.unscaledTime >= nextBlink ? .15f : 1, 1);
	}
}
