using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Saving
{
	/// <summary>Finds the pictures citizens are made of by their name.</summary>
	internal sealed class CitizenWardrobe
	{
		readonly Dictionary<string, Sprite> pictures = new();
		readonly HashSet<Sprite> overSuit;
		readonly CitizenManager manager;

		public CitizenWardrobe(CitizenManager manager)
		{
			this.manager = manager;
			foreach (var part in Parts(manager))
				if (PictureOf(part) is { } picture && picture != null)
					pictures[picture.name] = picture;
			overSuit = manager.allBodyAccessories.Where(accessory => accessory.needSuit).Select(PictureOf).ToHashSet();
		}

		public bool Has(string name) => pictures.ContainsKey(name);
		public Sprite Find(string name) => pictures.TryGetValue(name, out var picture) ? picture : null;

		/// <summary>Whether it is worn on top of a suit, which other accessories hide under.</summary>
		public bool IsOverSuit(Sprite picture) => overSuit.Contains(picture);

		public bool IsBonus(GameObject person) => manager.spawnedBonusCitizens.Contains(person);

		/// <summary>The picture of a bonus character. There is only one of each in a city.</summary>
		public Sprite TakeBonus(string name, GameObject person)
		{
			var special = manager.allBonusCitizens.Find(bonus => bonus.name == name);
			if (special == null)
				return null;
			manager.spawnedBonusCitizens.Add(person);
			return PictureOf(special);
		}

		static Sprite PictureOf(Component part) => part.GetComponent<SpriteRenderer>().sprite;

		static IEnumerable<Component> Parts(CitizenManager manager) => new Component[][]
		{
			manager.allBodytypes, manager.allEyes, manager.allHair, manager.allShirts, manager.allPants, manager.allShoes,
			manager.allJackets, manager.allSuits, manager.allHats, manager.allGlasses, manager.allBodyAccessories, manager.allFaceAccessories
		}.SelectMany(parts => parts);
	}
}
