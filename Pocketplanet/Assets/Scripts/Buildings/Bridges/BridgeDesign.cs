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
		const float KerbTop = -.062f, RoadTop = -.087f, FarKerb = -.264f, FarEdge = -.279f, StripeAt = -.18f;
		const float OrdinaryHalf = 3.5f;
		const float SlabWidth = .22f, RailHeight = .1f, LampHeight = .46f, LampGap = 1.1f;

		protected static readonly Color32 Clear = new(0, 0, 0, 0);
		protected static readonly Color32 Ink = new(39, 49, 74, 255);
		protected static readonly Color32 StoneLight = new(240, 233, 216, 255);
		static readonly Color32 Paving = new(242, 224, 184, 255);
		static readonly Color32 Kerb = new(150, 153, 166, 255);
		static readonly Color32 Asphalt = new(64, 79, 107, 255);
		static readonly Color32 Stripe = new(255, 217, 125, 255);
		protected static readonly Color32 Lamp = new(255, 232, 140, 255);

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
		public float Bottom => BridgePier.WaterLine - .06f;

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
			if (walkway && height > 0 && height < LampHeight)
			{
				var light = StreetLight(along, height);
				if (light.a > 0)
					return light;
			}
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

		Color32 StreetLight(float along, float height)
		{
			float lamp = Mathf.Round(along / LampGap) * LampGap;
			if (Mathf.Abs(lamp) > Half - .35f || !CanPlaceLamp(lamp))
				return Clear;
			float fromLamp = Mathf.Abs(along - lamp);
			if (height > LampHeight - .09f && fromLamp < .05f)
				return height > LampHeight - .02f || height < LampHeight - .075f || fromLamp > .035f ? Ink : Lamp;
			return fromLamp < .015f ? Ink : Clear;
		}

		protected virtual bool CanPlaceLamp(float along) => true;

		Color32 Railing(float along, float height)
		{
			if (!walkway || Mathf.Abs(along) > Half || height > RailHeight)
				return Clear;
			if (height > RailHeight - .035f)
				return height > RailHeight - Pixel ? SteelLight : Steel;
			return Every(along, .11f) < .025f ? Ink : Clear;
		}

		Color32 Girder(float along, float height)
		{
			if (height < Underside + 2 * Pixel)
				return Ink;
			if (height > RoadBottom - 2 * Pixel)
				return SteelLight;
			return Every(along, .32f) < .025f ? Ink : Steel;
		}

		protected static float Every(float place, float gap) => place - Mathf.Floor(place / gap) * gap;

		protected Color32 Rib(float distance, float halfWidth) =>
			distance > halfWidth ? Clear : distance > halfWidth - .02f ? Ink : distance < halfWidth * .35f ? SteelLight : Steel;
	}
}
