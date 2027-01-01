using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class CitizenPortrait
{
	const float Width = 91;
	const float Height = 137;
	const float WholeBody = .95f;
	static Sprite glow;
	readonly Image halo;
	public RectTransform Root { get; }
	public CitizenBehaviour Person { get; }

	public CitizenPortrait(Transform parent, CitizenBehaviour person, UnityEngine.Events.UnityAction inspect)
	{
		Person = person;
		var portrait = Panel(parent, person.name, 0, 0, 116, 144, Color.clear);
		Root = portrait.rectTransform;
		if (inspect != null)
			Click(portrait, inspect);
		if (glow == null)
			glow = UiShapes.Create(point => new Color(1, 1, 1, 1 - Mathf.SmoothStep(0, 1, point.magnitude)));
		halo = Panel(Root, "Citizen light", 0, 0, 198, 232, new Color32(255, 233, 124, 255), glow);
		Panel(halo.transform, "Footlight", 0, -62, 114, 22, Gold, UiShapes.Disc);
		Highlight(false);
		Draw(person.transform.GetChild(0));
	}

	public void Highlight(bool visible)
	{
		if (halo != null)
			halo.gameObject.SetActive(visible);
	}

	void Draw(Transform body)
	{
		SpriteRenderer skin = null;
		foreach (var layer in CitizenLayers.Visible(body))
		{
			skin ??= layer;
			var part = Panel(Root, layer.name, 0, 0, Width, Height, layer.color, layer.sprite);
			part.preserveAspect = true;
			if (layer.sprite.bounds.size.y < skin.sprite.bounds.size.y * WholeBody)
				FitOnto(part.rectTransform, layer, skin);
		}
	}

	// A uniform's picture covers only a part of the person, so it has to go where it sits on the skin.
	static void FitOnto(RectTransform part, SpriteRenderer layer, SpriteRenderer skin)
	{
		var whole = skin.sprite.bounds;
		var piece = layer.sprite.bounds;
		float scale = Mathf.Min(Width / whole.size.x, Height / whole.size.y);
		var centre = skin.transform.InverseTransformPoint(layer.transform.TransformPoint(piece.center));
		part.sizeDelta = piece.size * scale;
		part.anchoredPosition = (centre - whole.center) * scale;
	}
}
