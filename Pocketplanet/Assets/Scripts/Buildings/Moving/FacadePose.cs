using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>How the picture of a building stands on its ground, whatever layer the building is in.</summary>
	internal readonly struct FacadePose
	{
		readonly Vector2 offset;
		readonly Vector3 scale;
		readonly bool flipped;

		FacadePose(Vector2 offset, Vector3 scale, bool flipped)
		{
			this.offset = offset;
			this.scale = scale;
			this.flipped = flipped;
		}

		public static FacadePose Of(GameObject building, SpriteRenderer art)
		{
			var root = building.transform;
			float layer = building.TryGetComponent<RowDepthStyle>(out var style) ? RowDepth.Scale(style.Row) : 1f;
			Vector2 offset = Vector2.Scale(root.InverseTransformPoint(art.transform.position), root.localScale);
			return new FacadePose(offset / layer, art.transform.lossyScale / layer, art.flipX);
		}

		public void Put(SpriteRenderer picture, Vector2 shift = default)
		{
			picture.flipX = flipped;
			picture.transform.localPosition = offset + shift;
			picture.transform.localScale = scale;
		}
	}
}
