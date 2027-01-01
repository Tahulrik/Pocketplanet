using UnityEngine;

namespace Citizens
{
	/// <summary>One picture on a face, and a patch of skin that hides what was drawn there before.</summary>
	internal sealed class FaceLayer
	{
		const int CoverOrder = 3;
		const int PictureOrder = 4;

		readonly SpriteRenderer cover;
		readonly SpriteRenderer picture;

		public FaceLayer(Component person, FacePart part)
		{
			cover = CitizenLayers.Add(person, part + " cover", CoverOrder);
			cover.sprite = FaceParts.Cover(part);
			picture = CitizenLayers.Add(person, part.ToString(), PictureOrder);
		}

		public Sprite Worn => picture.sprite;

		public void Wear(Sprite sprite)
		{
			picture.sprite = sprite;
			picture.gameObject.SetActive(sprite != null);
			cover.gameObject.SetActive(sprite != null && cover.sprite != null);
		}

		public void Tint(Color skin, Color colour) => (cover.color, picture.color) = (skin, colour);
	}
}
