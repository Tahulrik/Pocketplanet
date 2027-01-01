using System.Collections.Generic;
using Citizens;
using UnityEngine;

/// <summary>How somebody looked and what they were called at one moment.</summary>
internal sealed class LooksSnapshot
{
	static readonly string[] Groups = { "Bodypart", "Clothes", "Accessories" };

	readonly List<(SpriteRenderer layer, Sprite picture, Color colour, int order, bool active)> layers = new();
	readonly Citizen person;
	readonly Citizen.Gender gender;
	readonly CitizenStyle.Memory style;

	public LooksSnapshot(Citizen person)
	{
		this.person = person;
		gender = person.gender;
		style = CitizenStyle.Of(person).Remember();
		foreach (string group in Groups)
			foreach (Transform part in person.transform.Find($"{WorkUniform.LooksPath}/{group}"))
				if (part.TryGetComponent<SpriteRenderer>(out var layer))
					layers.Add((layer, layer.sprite, layer.color, layer.sortingOrder, part.gameObject.activeSelf));
	}

	public void Return()
	{
		person.gender = gender;
		foreach (var (layer, picture, colour, order, active) in layers)
		{
			layer.sprite = picture;
			layer.color = colour;
			layer.sortingOrder = order;
			layer.gameObject.SetActive(active);
		}
		CitizenStyle.Of(person).Return(style);
	}
}
