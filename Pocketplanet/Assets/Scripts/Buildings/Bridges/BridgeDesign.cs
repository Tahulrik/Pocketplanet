using UnityEngine;

namespace Buildings
{
	/// <summary>What a bridge looks like at each place. The road matches the one drawn on land.</summary>
	internal abstract class BridgeDesign
	{
		internal const float Overlap = .12f;
		internal const float DeckTop = .1f, DeckBottom = Underside;
		protected const float Pixel = .01f;
		protected const float RoadBottom = -.30f;
		protected const float Underside = -.38f;
		protected const float WaterLine = -.84f;
		const float KerbTop = -.062f, RoadTop = -.087f, FarKerb = -.264f, FarEdge = -.279f, StripeAt = -.18f;
		const float OrdinaryHalf = 3.5f;
		const float SlabWidth = .22f, RailHeight = .1f, LampHeight = .46f, LampGap = 1.1f;

		protected static readonly Color32 Clear = new(0, 0, 0, 0);
		protected static readonly Color32 Ink = new(39, 49, 74, 255);
		protected static readonly Color32 Stone = new(214, 206, 190, 255);
		protected static readonly Color32 StoneLight = new(240, 233, 216, 255);
		protected static readonly Color32 StoneShade = new(160, 158, 160, 255);
		static readonly Color32 Foam = new(226, 244, 252, 255);
		static readonly Color32 Paving = new(242, 224, 184, 255);
		static readonly Color32 Kerb = new(150, 153, 166, 255);
		static readonly Color32 Asphalt = new(64, 79, 107, 255);
		static readonly Color32 Stripe = new(255, 217, 125, 255);
		static readonly Color32 Lamp = new(255, 232, 140, 255);

		readonly bool walkway;

		protected BridgeDesign(float span, bool walkway)
		{
			Half = span / 2f;
			this.walkway = walkway;
		}

		protected float Half { get; }
		/// <summary>How tall it stands next to one across an ordinary sea, so short bridges keep their proportions.</summary>
		protected float Stature => Mathf.Clamp(Half / OrdinaryHalf, .5f, 1.2f);
		protected abstract Color32 Steel { get; }
		protected abstract Color32 SteelLight { get; }
		public abstract float Top { get; }
		public float Bottom => WaterLine - .06f;

		public static BridgeDesign Of(BridgeKind kind, float span, bool walkway) => kind switch
		{
			BridgeKind.Suspension => new SuspensionDesign(span, walkway),
			BridgeKind.Arch => new ArchDesign(span, walkway),
			_ => new BeamDesign(span, walkway)
		};

		/// <summary>Whether a place, seen from the middle of the bridge, lies on the deck or on whatever stands on it.</summary>
		public static bool Covers(BridgeCurve curve, BridgeKind kind, bool walkway, Vector2 local, float margin)
		{
			var place = curve.Straighten(local);
			if (Mathf.Abs(place.x) > curve.Half + margin)
				return false;
			return place.y > DeckBottom - margin && place.y < DeckTop + margin
				|| Of(kind, curve.Span, walkway).At(place.x, place.y).a > 0;
		}

		public Color32 At(float along, float height)
		{
			if (Mathf.Abs(along) > Half + Overlap)
				return Clear;
			if (height <= 0f && height > RoadBottom)
				return Road(along, height);
			var structure = Structure(along, height);
			if (structure.a > 0)
				return structure;
			if (height > 0f)
				return Railing(along, height);
			return height > Underside ? Girder(along, height) : Clear;
		}

		protected abstract Color32 Structure(float along, float height);

		Color32 Road(float along, float height)
		{
			if (height > RoadTop && !walkway)
				return Barrier(along, height);
			bool joint = Every(along, SlabWidth) < .016f;
			if (height > KerbTop)
				return joint ? Kerb : Paving;
			if (height > RoadTop)
				return Kerb;
			if (height > FarKerb)
				return Mathf.Abs(height - StripeAt) < .007f && Every(along, SlabWidth) < .112f ? Stripe : Asphalt;
			return height > FarEdge && !joint ? Paving : Kerb;
		}

		Color32 Barrier(float along, float height)
		{
			if (height > -2 * Pixel || height < RoadTop + Pixel)
				return Ink;
			return Every(along, .3f) < .15f ? Steel : StoneLight;
		}

		Color32 Railing(float along, float height)
		{
			if (!walkway || Mathf.Abs(along) > Half)
				return Clear;
			float lamp = Mathf.Round(along / LampGap) * LampGap;
			float fromLamp = Mathf.Abs(lamp) > Half - .1f ? LampGap : Mathf.Abs(along - lamp);
			if (height > LampHeight - .07f && height < LampHeight && fromLamp < .035f)
				return height > LampHeight - 2 * Pixel ? Ink : Lamp;
			if (height < LampHeight && fromLamp < Pixel)
				return Ink;
			if (height > RailHeight)
				return Clear;
			return height > RailHeight - 2 * Pixel ? SteelLight : Every(along, .08f) < .015f ? Steel : Clear;
		}

		Color32 Girder(float along, float height)
		{
			if (height < Underside + Pixel)
				return Ink;
			return Every(along, .16f) < Pixel ? Ink : height > RoadBottom - 2 * Pixel ? SteelLight : Steel;
		}

		protected static Color32 Pier(float fromMiddle, float height, float halfWidth)
		{
			float side = Mathf.Abs(fromMiddle);
			if (height > RoadBottom || height < WaterLine - .03f)
				return Clear;
			if (height < WaterLine)
				return side < halfWidth + .07f ? Foam : Clear;
			bool cap = height > Underside - .05f;
			float edge = cap ? halfWidth + .04f : halfWidth;
			if (side > edge)
				return Clear;
			if (side > edge - Pixel || cap && height < Underside - .05f + Pixel)
				return Ink;
			if (Every(height, .09f) < Pixel)
				return StoneShade;
			return fromMiddle < -halfWidth * .4f ? StoneLight : fromMiddle > halfWidth * .4f ? StoneShade : Stone;
		}

		protected static float Every(float place, float gap) => place - Mathf.Floor(place / gap) * gap;

		protected Color32 Rib(float distance, float halfWidth) =>
			distance > halfWidth ? Clear : distance > halfWidth - Pixel ? Ink : distance < halfWidth * .35f ? SteelLight : Steel;
	}
}
