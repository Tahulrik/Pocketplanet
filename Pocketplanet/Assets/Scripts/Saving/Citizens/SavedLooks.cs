using System.Collections.Generic;
using System.Linq;
using Citizens;
using UnityEngine;

namespace Saving
{
	/// <summary>Face, body and clothes of a resident, without the uniform they may have over them.</summary>
	internal sealed class SavedLooks
	{
		const string Skin = "Bodypart/BodyType";
		const string Hair = "Bodypart/Hair";
		const string Hidden = " hidden";
		const string Tint = " colour";
		const int OverSuitOrder = 6;
		static readonly string[] Groups = { "Bodypart", "Clothes", "Accessories" };

		readonly CitizenWardrobe wardrobe;

		public SavedLooks(CitizenWardrobe wardrobe) => this.wardrobe = wardrobe;

		public void Save(Citizen person, SavedValues to)
		{
			to.Set("name", person.name);
			to.Set("gender", person.gender.ToString());
			bool bonus = wardrobe.IsBonus(person.gameObject);
			to.Set("bonus", bonus);
			if (!bonus)
				CitizenStyle.Of(person).Save(to);
			foreach (var (path, layer) in Layers(person))
			{
				to.Set(path + Hidden, !layer.gameObject.activeSelf);
				// Nobody chose what is in a hidden group. A bonus character wears everything in one picture.
				if (!layer.parent.gameObject.activeSelf)
					continue;
				if (!layer.TryGetComponent<SpriteRenderer>(out var renderer) || renderer.sprite == null || bonus && path == Hair)
					continue;
				to.Set(path, renderer.sprite.name);
				to.Set(path + Tint, ColorUtility.ToHtmlStringRGBA(renderer.color));
			}
		}

		public void Load(Citizen person, SavedValues from)
		{
			person.gender = from.Choice("gender", person.gender);
			person.name = from.Text("name", person.name);
			if (!IsComplete(person, from))
			{
				person.CreateCitizen();
				CitizenStyle.Of(person).Load(from);
				return;
			}
			foreach (var (path, layer) in Layers(person))
			{
				layer.gameObject.SetActive(!from.Flag(path + Hidden));
				if (layer.TryGetComponent<SpriteRenderer>(out var renderer))
					Paint(renderer, from.Text(path), from.Text(path + Tint));
			}
			if (from.Flag("bonus"))
				DressAsBonus(person);
			else
				LoadStyle(person, from);
		}

		static void LoadStyle(Citizen person, SavedValues from)
		{
			var style = CitizenStyle.Of(person);
			style.Begin();
			style.Load(from);
		}

		// A picture can be gone after an update, and somebody who had just appeared may not have been dressed yet.
		bool IsComplete(Citizen person, SavedValues from) => from.Has(Skin)
			&& Layers(person).All(layer => !from.Has(layer.Path) || wardrobe.Has(from.Text(layer.Path)));

		void Paint(SpriteRenderer renderer, string picture, string tint)
		{
			renderer.sprite = picture == null ? null : wardrobe.Find(picture);
			if (ColorUtility.TryParseHtmlString("#" + tint, out var colour))
				renderer.color = colour;
			if (renderer.sprite != null && wardrobe.IsOverSuit(renderer.sprite))
				renderer.sortingOrder += OverSuitOrder;
		}

		void DressAsBonus(Citizen person)
		{
			var hair = person.transform.Find($"{WorkUniform.LooksPath}/{Hair}").GetComponent<SpriteRenderer>();
			hair.sprite = wardrobe.TakeBonus(person.name, person.gameObject);
			hair.color = Color.white;
			person.specialType = Special.SpecialType.BonusCitizen;
		}

		static IEnumerable<(string Path, Transform Layer)> Layers(Citizen person)
		{
			var looks = person.transform.Find(WorkUniform.LooksPath);
			foreach (string name in Groups)
			{
				var group = looks.Find(name);
				yield return (name, group);
				foreach (Transform layer in group)
					yield return ($"{name}/{layer.name}", layer);
			}
		}
	}
}
