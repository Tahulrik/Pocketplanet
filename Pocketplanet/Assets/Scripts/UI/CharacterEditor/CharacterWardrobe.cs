using System.Collections.Generic;
using System.Linq;
using Citizens;
using UnityEngine;

/// <summary>Everything that can be changed about one person, and what goes together.</summary>
internal sealed class CharacterWardrobe
{
	const string Suit = "Clothes/Suit";
	const string Pants = "Clothes/Pants";
	const string Jacket = "Clothes/Jacket";
	const string Extra = "Accessories/Body";
	const int OverSuitOrder = 6;

	readonly Citizen person;
	readonly CitizenStyle style;
	readonly CitizenManager parts = CitizenManager.instance;
	readonly HashSet<Sprite> overSuit;

	public IReadOnlyList<WardrobeTab> Tabs { get; }

	public CharacterWardrobe(Citizen person)
	{
		this.person = person;
		style = CitizenStyle.Of(person);
		overSuit = parts.allBodyAccessories.Where(extra => extra.needSuit).Select(Picture).ToHashSet();
		Tabs = new[]
		{
			new WardrobeTab("Face", Body(), EyeShape(), Feature("Brows", FacePart.Brows), Feature("Mouth", FacePart.Mouth), Feature("Marks", FacePart.Marks)),
			new WardrobeTab("Hair", HairStyle(), Beard()),
			new WardrobeTab("Clothes",
				Garment("Top", "Clothes/Shirt", parts.allShirts.Select(one => Of(one, one.colorList)), false, _ => TakeOffSuit()),
				Garment("Jacket", Jacket, parts.allJackets.Select(one => Of(one, one.colorList)), true, WearJacket),
				Garment("Trousers", Pants, parts.allPants.Select(one => Of(one, one.colorList)), false, _ => TakeOffSuit()),
				Garment("Suit, dress", Suit, parts.allSuits.Select(one => Of(one, one.colorList)), true, WearSuit),
				Garment("Shoes", "Clothes/Shoe", parts.allShoes.Select(one => Of(one, one.colorList)), false)),
			new WardrobeTab("Extras",
				Garment("Hat", "Accessories/Hat", parts.allHats.Select(one => Of(one, one.colorList)), true, onFace: true),
				Glasses(),
				Garment("Tie and belt", Extra, parts.allBodyAccessories.Select(one => Of(one, one.colorList)), true, LiftOverSuit))
		};
	}

	WardrobeSlot Body() => new()
	{
		Title = "Body", OnFace = true, Colours = StylePalette.Skin,
		Pieces = parts.allBodytypes.Select(one => new Piece(Picture(one))).ToArray(),
		Worn = () => Layer("Bodypart/BodyType").sprite,
		Wear = piece =>
		{
			Layer("Bodypart/BodyType").sprite = piece.Picture;
			person.gender = (Citizen.Gender)parts.allBodytypes.First(one => Picture(one) == piece.Picture).gender;
		},
		Colour = () => Layer("Bodypart/BodyType").color,
		Paint = colour =>
		{
			Layer("Bodypart/BodyType").color = colour;
			style.Show();
		}
	};

	WardrobeSlot EyeShape() => Plain("Eyes", "Bodypart/Eyes", parts.allEyes.Select(one => new Piece(Picture(one))), StylePalette.Eyes);

	WardrobeSlot Glasses() => Plain("Glasses", "Accessories/Glasses", WithNone(parts.allGlasses.Select(one => Of(one, one.colorList))), StylePalette.Cloth);

	WardrobeSlot HairStyle()
	{
		var slot = Plain("Hair", "Bodypart/Hair", WithNone(parts.allHair.Select(one => new Piece(Picture(one)))), StylePalette.Hair);
		return Dyed(slot);
	}

	// Beards, a scar and a bandanna share one place on the face.
	WardrobeSlot Beard()
	{
		const string path = "Accessories/Face";
		var choices = parts.allFaceAccessories.OrderBy(one => !one.isBeard)
			.Select(one => new Piece(Picture(one), one.isBeard ? null : one.GetComponent<SpriteRenderer>().color));
		var slot = Dyed(Plain("Beard", path, WithNone(choices), StylePalette.Hair));
		bool IsCovered() => Worn(path) != null && !style.HasBeard;
		slot.Colour = () => IsCovered() ? Layer(path).color : style.Hair;
		slot.IsPainted = () => IsCovered() || style.Dye != null;
		slot.Paint = colour =>
		{
			if (IsCovered())
				Layer(path).color = colour;
			else
				style.DyeHair(colour);
		};
		return slot;
	}

	WardrobeSlot Feature(string title, FacePart part)
	{
		var slot = new WardrobeSlot
		{
			Title = title, OnFace = true, Cover = FaceParts.Cover(part),
			Pieces = WithNone(FaceParts.For(part).Select(picture => new Piece(picture))).ToArray(),
			Worn = () => style.Worn(part),
			Wear = piece => style.Wear(part, piece.Picture)
		};
		if (part == FacePart.Brows)
			slot.Colours = StylePalette.Hair;
		return part == FacePart.Brows ? Dyed(slot) : slot;
	}

	WardrobeSlot Dyed(WardrobeSlot slot)
	{
		slot.Colour = () => style.Hair;
		slot.Paint = colour => style.DyeHair(colour);
		slot.ClearColour = () => style.DyeHair(null);
		slot.OwnColour = () => style.UndyedHair;
		slot.IsPainted = () => style.Dye != null;
		return slot;
	}

	WardrobeSlot Plain(string title, string path, IEnumerable<Piece> pieces, Color[] colours) => new()
	{
		Title = title, OnFace = true, Pieces = pieces.ToArray(), Colours = colours,
		Worn = () => Worn(path),
		Wear = piece =>
		{
			PutOn(path, piece);
			style.Show();
		},
		Colour = () => Layer(path).color,
		Paint = colour => Layer(path).color = colour
	};

	WardrobeSlot Garment(string title, string path, IEnumerable<Piece> pieces, bool optional, System.Action<Piece> before = null, bool onFace = false) => new()
	{
		Title = title, OnFace = onFace, Pieces = (optional ? WithNone(pieces) : pieces).ToArray(), Colours = StylePalette.Cloth,
		Worn = () => Worn(path),
		Wear = piece =>
		{
			style.HasChosenClothes = true;
			before?.Invoke(piece);
			PutOn(path, piece);
		},
		Colour = () => Layer(path).color,
		Paint = colour =>
		{
			style.HasChosenClothes = true;
			Layer(path).color = colour;
		}
	};

	void WearJacket(Piece jacket)
	{
		if (jacket.Picture != null)
			TakeOffSuit();
	}

	void WearSuit(Piece suit)
	{
		if (suit.Picture == null)
		{
			TakeOffSuit();
			return;
		}
		Layer(Pants).gameObject.SetActive(false);
		Layer(Jacket).gameObject.SetActive(false);
	}

	void TakeOffSuit()
	{
		Layer(Suit).gameObject.SetActive(false);
		var pants = Layer(Pants);
		pants.gameObject.SetActive(true);
		if (pants.sprite == null)
			pants.sprite = Picture(parts.allPants[^1]);
	}

	// A badge belongs on the outside of a suit, everything else under it.
	void LiftOverSuit(Piece extra)
	{
		var layer = Layer(Extra);
		layer.sortingOrder += (overSuit.Contains(extra.Picture) ? OverSuitOrder : 0) - (overSuit.Contains(layer.sprite) ? OverSuitOrder : 0);
	}

	void PutOn(string path, Piece piece)
	{
		var layer = Layer(path);
		layer.sprite = piece.Picture;
		if (piece.Picture == null)
			return;
		layer.gameObject.SetActive(true);
		if (piece.Colour is { } colour)
			layer.color = colour;
	}

	Sprite Worn(string path)
	{
		var layer = Layer(path);
		return layer.gameObject.activeSelf ? layer.sprite : null;
	}

	SpriteRenderer Layer(string path) => CitizenLayers.Part(person, path);

	static IEnumerable<Piece> WithNone(IEnumerable<Piece> pieces) => pieces.Prepend(default);
	static Piece Of(Component part, Color[] colours) => new(Picture(part), colours.Length > 0 ? colours[0] : null);
	static Sprite Picture(Component part) => part.GetComponent<SpriteRenderer>().sprite;
}
