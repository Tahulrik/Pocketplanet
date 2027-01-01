using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Lets a bridge look as poor, rich, happy or gloomy at each place as the streets it joins.</summary>
	internal static class BridgeSurface
	{
		public const float WaterLine = -.84f;

		static readonly int StreetMap = Shader.PropertyToID("_StreetMap");
		static readonly int Area = Shader.PropertyToID("_Area");
		static readonly int Shape = Shader.PropertyToID("_Bridge");

		static readonly int Break = Shader.PropertyToID("_Break");

		/// <summary>Half the width of the hole in a broken bridge.</summary>
		public static float HalfGap(float span) => Mathf.Clamp(span * .13f, .65f, 1.1f);

		/// <param name="fall">0 for a whole bridge, and 1 once its middle lies in the water.</param>
		public static void Apply(SpriteRenderer picture, ArcRange sea, bool walkway, float fall)
		{
			var view = PlanetHost.Active.GetComponentInChildren<PlanetView>();
			if (view == null || view.StreetMap == null)
				return;
			var bounds = picture.sprite.bounds;
			var block = new MaterialPropertyBlock();
			picture.sharedMaterial = Resources.Load<Material>("BridgeSurface");
			picture.GetPropertyBlock(block);
			block.SetTexture(StreetMap, view.StreetMap);
			block.SetVector(Area, new Vector4(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));
			block.SetVector(Shape, new Vector4(sea.Circumference / (2f * Mathf.PI), sea.Center / sea.Circumference, sea.Length / 2f, walkway ? 1 : 0));
			block.SetVector(Break, new Vector4(HalfGap(sea.Length), WaterLine, fall, 0));
			picture.SetPropertyBlock(block);
		}
	}
}
