using UnityEngine;

namespace Buildings
{
	internal static class BridgePier
	{
		public const float WaterLine = -.84f;
		const float Outline = .02f;
		static readonly Color32 Ink = new(39, 49, 74, 255);
		static readonly Color32 Light = new(255, 246, 216, 255);
		static readonly Color32 Face = new(218, 210, 187, 255);
		static readonly Color32 Shadow = new(150, 161, 174, 255);
		static readonly Color32 Slate = new(93, 113, 141, 255);
		static readonly Color32 Wet = new(55, 81, 110, 255);
		static readonly Color32 Foam = new(211, 245, 240, 255);
		static readonly Color32 Ripple = new(101, 193, 212, 255);

		public static Color32 At(float across, float height, float halfWidth)
		{
			float above = height - WaterLine;
			if (height > BridgeDesign.DeckBottom || above < -.05f)
				return default;
			if (above < 0)
				return Wash(across, above, halfWidth + .05f);
			if (above < .11f)
				return Footing(across, above, halfWidth + .05f);
			float depth = BridgeDesign.DeckBottom - height;
			if (depth < .09f)
				return Cap(across, depth, halfWidth + .09f);
			float shoulder = depth < .13f ? .05f : depth < .17f ? .025f : 0;
			float edge = halfWidth + shoulder;
			if (Mathf.Abs(across) > edge)
				return default;
			if (Mathf.Abs(across) > edge - Outline)
				return Ink;
			if (depth < .13f)
				return across > halfWidth * .4f ? Slate : Shadow;
			if (Mathf.Abs(across) < halfWidth * .38f && depth > .18f && above > .14f)
				return depth < .2f || across < -halfWidth * .23f ? Slate : Shadow;
			return Stone(across, edge);
		}

		static Color32 Stone(float across, float edge) =>
			across < -edge + .055f ? Light : across > edge - .07f ? Shadow : Face;

		static Color32 Cap(float across, float depth, float edge)
		{
			if (Mathf.Abs(across) > edge)
				return default;
			if (Mathf.Abs(across) > edge - Outline || depth > .07f)
				return Ink;
			if (depth < .02f)
				return Shadow;
			return Stone(across, edge);
		}

		static Color32 Footing(float across, float above, float edge)
		{
			if (Mathf.Abs(across) > edge)
				return default;
			if (Mathf.Abs(across) > edge - Outline || above > .09f)
				return Ink;
			if (above > .065f)
				return across > edge - .07f ? Shadow : Light;
			return above < .025f || across > edge - .07f ? Wet : Slate;
		}

		static Color32 Wash(float across, float above, float edge)
		{
			if (above > -.02f)
				return across > -edge - .08f && across < edge + .04f ? Foam : default;
			if (Mathf.Abs(across - .03f) < edge)
				return Ripple;
			return across > edge + .06f && across < edge + .12f ? Foam : default;
		}
	}
}
