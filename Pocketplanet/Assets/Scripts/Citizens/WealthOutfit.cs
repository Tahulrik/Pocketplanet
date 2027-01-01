using Buildings;
using UnityEngine;

namespace Citizens
{
	/// <summary>Dresses a resident in rags or in evening wear, like the home they live in. A uniform and clothes the player picked go before it.</summary>
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Citizen))]
	internal sealed class WealthOutfit : MonoBehaviour
	{
		const int OutfitOrder = 8;
		const int HatOrder = 10;
		const int Variants = 3;
		const float CheckSeconds = .5f;

		CitizenBehaviour person;
		WorkUniform uniform;
		CitizenStyle style;
		Transform ownHat;
		SpriteRenderer outfit;
		SpriteRenderer hat;
		WealthLevel? worn;
		float nextCheck;
		int variant;
		bool wasOnDuty;

		void Start()
		{
			person = GetComponent<CitizenBehaviour>();
			style = CitizenStyle.Of(this);
			outfit = CreateLayer("Wealth outfit", OutfitOrder);
			hat = CreateLayer("Wealth hat", HatOrder);
			ownHat = transform.Find(WorkUniform.LooksPath + "/Accessories/Hat");
			variant = (name.GetHashCode() & int.MaxValue) % Variants;
			nextCheck = Time.time + Random.value * CheckSeconds;
		}

		void LateUpdate()
		{
			if (uniform != null && uniform.IsWorn != wasOnDuty)
				Show();
			if (Time.time < nextCheck)
				return;
			nextCheck = Time.time + CheckSeconds;
			Check();
		}

		/// <summary>Dresses them again after something about them changed.</summary>
		public void Refresh()
		{
			if (outfit == null)
				return;
			worn = null;
			Check();
		}

		void Check()
		{
			if (uniform == null)
				TryGetComponent(out uniform);
			var level = person.HomeBuilding != null ? person.HomeBuilding.Wealth.Level : WealthLevel.Modest;
			if (level != worn)
				Dress(level);
			Show();
		}

		void Dress(WealthLevel level)
		{
			worn = level;
			bool isWoman = GetComponent<Citizen>().gender == Citizen.Gender.female;
			outfit.sprite = Picture(level + (isWoman ? "Woman" : "Man") + variant);
			hat.sprite = Picture(level + (isWoman ? "HatWoman" : "HatMan"));
		}

		// Special characters are one picture from head to toe.
		bool IsWellKnown => CitizenManager.instance.spawnedBonusCitizens.Contains(gameObject);

		static Sprite Picture(string name) => Resources.Load<Sprite>("WealthOutfits/" + name);

		void Show()
		{
			wasOnDuty = uniform != null && uniform.IsWorn;
			bool fits = !wasOnDuty && !IsWellKnown && !style.HasChosenClothes;
			outfit.enabled = fits;
			hat.enabled = fits && (ownHat == null || !ownHat.gameObject.activeInHierarchy);
		}

		SpriteRenderer CreateLayer(string title, int order)
		{
			var looks = transform.Find(WorkUniform.LooksPath);
			var skin = looks.Find("Bodypart/BodyType").GetComponent<SpriteRenderer>();
			var layer = new GameObject(title) { layer = gameObject.layer }.AddComponent<SpriteRenderer>();
			layer.transform.SetParent(looks, false);
			layer.sharedMaterial = skin.sharedMaterial;
			layer.sortingLayerID = skin.sortingLayerID;
			layer.sortingOrder = GetComponent<Citizen>().layerIndex + order;
			return layer;
		}
	}
}
