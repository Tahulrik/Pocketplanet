using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	internal sealed class RocketModel
	{
		const float LowestDrop = .04f;
		const int FlightOrder = 160;

		static readonly string[] Names = { "Booster", "Tank", "Nose" };

		readonly SpriteRenderer[] sections = new SpriteRenderer[Names.Length];
		readonly float[] rests = new float[Names.Length];
		readonly RowDepthStyle row;
		Transform flame;
		Color rowTint;
		float shown = -1f;

		public Transform Root { get; }
		public float Height { get; }

		public RocketModel(SpriteRenderer facade, RowDepthStyle row, int slot)
		{
			this.row = row;
			Root = new GameObject($"Rocket {slot + 1}").transform;
			Root.SetParent(facade.transform, false);
			Root.localPosition = SiloParts.RocketPoint(facade, slot);
			for (int i = 0; i < sections.Length; i++)
			{
				sections[i] = Picture(Names[i], facade);
				row.SetBaseColor(sections[i], Color.white);
				rests[i] = Height;
				Height += sections[i].sprite.bounds.size.y;
			}
			Show(0f);
		}

		// The crane lowers the sections one after another.
		public void Show(float progress)
		{
			if (progress == shown)
				return;
			shown = progress;
			for (int i = 0; i < sections.Length; i++)
			{
				float lowered = progress * sections.Length - i;
				sections[i].enabled = lowered >= 0f;
				float top = rests[i] + sections[i].sprite.bounds.size.y;
				float drop = Mathf.Max(LowestDrop, Height - top);
				sections[i].transform.localPosition = Vector3.up * (rests[i] + drop * (1f - Mathf.SmoothStep(0f, 1f, lowered)));
			}
		}

		public void LiftOff()
		{
			rowTint = sections[0].color;
			foreach (var section in sections)
				row.Forget(section);
			Root.SetParent(null, true);
			Root.gameObject.AddComponent<SortingGroup>().sortingOrder = FlightOrder;
			flame = Picture("Flame", sections[0]).transform;
			flame.GetComponent<SpriteRenderer>().sortingOrder = sections[0].sortingOrder - 1;
		}

		public void Brighten(float amount)
		{
			foreach (var section in sections)
				section.color = Color.Lerp(rowTint, Color.white, amount);
		}

		public void Burn(float strength) =>
			flame.localScale = new Vector3(1f, strength * (.8f + .4f * Mathf.PerlinNoise(Time.time * 14f, 0f)), 1f);

		public void Remove()
		{
			if (Root == null)
				return;
			Root.gameObject.SetActive(false);
			Object.Destroy(Root.gameObject);
		}

		SpriteRenderer Picture(string name, SpriteRenderer like)
		{
			var picture = new GameObject(name).AddComponent<SpriteRenderer>();
			picture.gameObject.layer = like.gameObject.layer;
			picture.transform.SetParent(Root, false);
			picture.sprite = SiloParts.RocketArt(name);
			picture.sortingLayerID = like.sortingLayerID;
			picture.sortingOrder = like.sortingOrder + 2;
			return picture;
		}
	}
}
