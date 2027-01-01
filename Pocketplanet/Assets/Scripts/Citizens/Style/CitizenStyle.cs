using System;
using System.Collections.Generic;
using Saving;
using UnityEngine;

namespace Citizens
{
	/// <summary>A person's age, and what the player chose for them in the character editor.</summary>
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Citizen))]
	internal sealed class CitizenStyle : MonoBehaviour
	{
		const int LinesOrder = 2;

		readonly Dictionary<FacePart, FaceLayer> face = new();
		SpriteRenderer lines;
		Color natural = Color.white;
		int age = AgeLook.Youngest;

		/// <summary>Set when the player named them. Code finds people by their own name, so that one stays.</summary>
		public string ChosenName { get; private set; }

		/// <summary>The player picked the clothes, so they no longer follow the wealth of the home.</summary>
		public bool HasChosenClothes { get; set; }

		/// <summary>A hair color the player picked. It does not turn gray.</summary>
		public Color? Dye { get; private set; }

		/// <summary>The resident this crew member is out as.</summary>
		public CitizenBehaviour StandsInFor { get; private set; }

		public int Age
		{
			get => age;
			set
			{
				age = Mathf.Clamp(value, AgeLook.Youngest, AgeLook.Oldest);
				Show();
			}
		}

		public Color UndyedHair => AgeLook.Hair(natural, age);
		public Color Hair => Dye ?? UndyedHair;

		/// <summary>A scar and a bandanna sit where a beard does, and keep a color of their own.</summary>
		public bool HasBeard => IsBeard(FaceAccessory.sprite);

		SpriteRenderer HairLayer => CitizenLayers.Part(this, "Bodypart/Hair");
		SpriteRenderer FaceAccessory => CitizenLayers.Part(this, "Accessories/Face");

		public static CitizenStyle Of(Component person) =>
			person.TryGetComponent<CitizenStyle>(out var style) ? style : person.gameObject.AddComponent<CitizenStyle>();

		/// <summary>Takes on the hair they were just given, and gets an age. Somebody bald was never given a color.</summary>
		public void Begin()
		{
			natural = HairLayer.sprite != null ? HairLayer.color : Color.black;
			Age = AgeLook.Roll();
		}

		public void Rename(string name)
		{
			name = name?.Replace("<", "").Replace(">", "").Trim();
			ChosenName = string.IsNullOrEmpty(name) || name == gameObject.name ? null : name;
		}

		public void DyeHair(Color? colour)
		{
			Dye = colour;
			Show();
		}

		public Sprite Worn(FacePart part) => face.TryGetValue(part, out var layer) ? layer.Worn : null;

		public void Wear(FacePart part, Sprite picture)
		{
			if (!face.TryGetValue(part, out var layer))
			{
				if (picture == null)
					return;
				face[part] = layer = new FaceLayer(this, part);
			}
			layer.Wear(picture);
			Show();
		}

		public void Show()
		{
			HairLayer.color = Hair;
			if (HasBeard)
				FaceAccessory.color = Hair;
			var skin = CitizenLayers.Part(this, "Bodypart/BodyType").color;
			foreach (var (part, layer) in face)
				layer.Tint(skin, part == FacePart.Brows ? Hair : Color.white);
			var picture = AgeLook.Lines(age);
			if (picture != null && lines == null)
				lines = CitizenLayers.Add(this, "Lines", LinesOrder);
			if (lines == null)
				return;
			lines.sprite = picture;
			lines.gameObject.SetActive(picture != null);
		}

		static bool IsBeard(Sprite picture) => picture != null && Array.Exists(CitizenManager.instance.allFaceAccessories,
			accessory => accessory.isBeard && accessory.GetComponent<SpriteRenderer>().sprite == picture);

		public void CopyFrom(CitizenStyle other, CitizenBehaviour standsInFor)
		{
			StandsInFor = standsInFor;
			Return(other.Remember());
		}

		public Memory Remember()
		{
			var memory = new Memory { Age = age, Name = ChosenName, Clothes = HasChosenClothes, Dye = Dye, Natural = natural };
			foreach (FacePart part in Enum.GetValues(typeof(FacePart)))
				memory.Face[part] = Worn(part);
			return memory;
		}

		public void Return(Memory memory)
		{
			(age, ChosenName, HasChosenClothes, Dye, natural) = (memory.Age, memory.Name, memory.Clothes, memory.Dye, memory.Natural);
			foreach (var (part, picture) in memory.Face)
				Wear(part, picture);
			Show();
		}

		internal sealed class Memory
		{
			public int Age { get; set; }
			public string Name { get; set; }
			public bool Clothes { get; set; }
			public Color? Dye { get; set; }
			public Color Natural { get; set; }
			public Dictionary<FacePart, Sprite> Face { get; } = new();
		}

		public void Save(SavedValues to)
		{
			to.Set("age", age);
			to.Set("chosen name", ChosenName);
			to.Set("chosen clothes", HasChosenClothes);
			to.Set("natural hair", ColorUtility.ToHtmlStringRGBA(natural));
			if (Dye is { } dye)
				to.Set("dyed hair", ColorUtility.ToHtmlStringRGBA(dye));
			foreach (var (part, layer) in face)
				if (layer.Worn != null)
					to.Set("face " + part, layer.Worn.name);
		}

		/// <summary>Older saves have no age, so whoever comes from one keeps the one they began with.</summary>
		public void Load(SavedValues from)
		{
			ChosenName = from.Text("chosen name");
			HasChosenClothes = from.Flag("chosen clothes");
			natural = Colour(from, "natural hair") ?? natural;
			Dye = Colour(from, "dyed hair");
			foreach (FacePart part in Enum.GetValues(typeof(FacePart)))
				Wear(part, FaceParts.Find(from.Text("face " + part)));
			Age = from.Whole("age", age);
		}

		static Color? Colour(SavedValues from, string name) =>
			ColorUtility.TryParseHtmlString("#" + from.Text(name), out var colour) ? colour : null;
	}
}
