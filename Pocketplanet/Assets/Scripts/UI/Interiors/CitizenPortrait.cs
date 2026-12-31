using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class CitizenPortrait
{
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
		foreach (var layer in CitizenLayers.Visible(body))
		{
			var part = Panel(Root, layer.name, 0, 0, 91, 137, layer.color, layer.sprite);
			part.preserveAspect = true;
		}
	}
}
