using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Citizens
{
	// Dresses a citizen for work. Skin, eyes, hair, glasses and beard stay their own; only the clothes and hat change.
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Citizen))]
	public sealed class WorkUniform : MonoBehaviour
	{
		internal const string LooksPath = "GraphicsParent/Graphics/Close";
		const int OutfitOrder = 6;
		const int HeadgearOrder = 10;

		readonly List<SpriteRenderer> covered = new();
		SpriteRenderer outfit;
		SpriteRenderer headgear;

		Special current;

		public bool IsWorn { get; private set; }

		public void Wear(Special.SpecialType job)
		{
			TakeOff();
			var uniform = Pick(job);
			if (uniform == null)
			{
				Debug.LogError($"No uniform has the type {job}. Add one to the Specials folder.");
				return;
			}
			Dress(uniform);
		}

		/// <summary>Puts on the very uniform a colleague wears.</summary>
		public void WearSame(WorkUniform colleague)
		{
			if (colleague == null || colleague.current == null)
				return;
			TakeOff();
			Dress(colleague.current);
		}

		/// <summary>Shows the clothes underneath until <see cref="PutBackOn"/>.</summary>
		internal bool LayAside()
		{
			bool worn = IsWorn;
			TakeOff();
			return worn;
		}

		internal void PutBackOn()
		{
			if (!IsWorn && current != null)
				Dress(current);
		}

		void Dress(Special uniform)
		{
			current = uniform;
			CreateLayersOnce();
			Cover("Clothes");
			Cover("Accessories/Hat");
			Cover("Accessories/Body");
			CoverMask("Accessories/Face", CitizenManager.instance.allFaceAccessories);
			CoverMask("Accessories/Glasses", CitizenManager.instance.allGlasses);
			if (uniform.headgear == Headgear.Helmet)
				Cover("Bodypart/Hair");
			var picture = uniform.GetComponent<SpriteRenderer>().sprite;
			outfit.sprite = UniformSprites.Outfit(picture);
			headgear.sprite = uniform.headgear == Headgear.None ? null : UniformSprites.Headgear(picture);
			Show(true);
		}

		public void TakeOff()
		{
			if (!IsWorn)
				return;
			foreach (var layer in covered)
				layer.enabled = true;
			covered.Clear();
			Show(false);
		}

		Special Pick(Special.SpecialType job)
		{
			bool capFits = Part("Accessories/Hat").gameObject.activeSelf;
			var choices = CitizenManager.instance.allSpecials
				.Where(special => special.type == job && (capFits || special.headgear != Headgear.Cap)).ToArray();
			return choices.Length == 0 ? null : choices[Random.Range(0, choices.Length)];
		}

		void CoverMask(string part, IEnumerable<Accessories> choices)
		{
			var worn = Part(part).GetComponent<SpriteRenderer>().sprite;
			if (worn != null && choices.Any(choice => choice.isMask && choice.GetComponent<SpriteRenderer>().sprite == worn))
				Cover(part);
		}

		void Show(bool worn)
		{
			IsWorn = worn;
			outfit.enabled = worn;
			headgear.enabled = worn;
		}

		void Cover(string part)
		{
			foreach (var layer in Part(part).GetComponentsInChildren<SpriteRenderer>(true))
			{
				layer.enabled = false;
				covered.Add(layer);
			}
		}

		Transform Part(string part) => transform.Find($"{LooksPath}/{part}");

		void CreateLayersOnce()
		{
			if (outfit != null)
				return;
			outfit = CreateLayer("Uniform", OutfitOrder);
			headgear = CreateLayer("Uniform headgear", HeadgearOrder);
		}

		SpriteRenderer CreateLayer(string title, int order)
		{
			var layer = new GameObject(title).AddComponent<SpriteRenderer>();
			layer.transform.SetParent(transform.Find(LooksPath), false);
			layer.gameObject.layer = gameObject.layer;
			var skin = Part("Bodypart/BodyType").GetComponent<SpriteRenderer>();
			layer.sharedMaterial = skin.sharedMaterial;
			layer.sortingLayerID = skin.sortingLayerID;
			layer.sortingOrder = GetComponent<Citizen>().layerIndex + order;
			return layer;
		}
	}
}
