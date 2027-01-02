using UnityEngine;

namespace Buildings
{
	internal sealed class BeamDesign : BridgeDesign
	{
		const float PierGap = 1.15f;
		readonly float gap;

		public BeamDesign(float span, bool walkway) : base(span, walkway) =>
			gap = span / Mathf.Max(2, Mathf.RoundToInt(span / PierGap));

		protected override Color32 Steel { get; } = new(196, 92, 74, 255);
		protected override Color32 SteelLight { get; } = new(232, 138, 108, 255);
		public override float Top => .5f;

		protected override Color32 Structure(float along, float height) =>
			Mathf.Abs(along) > Half - gap / 2f ? Clear : BridgePier.At(Every(along + Half + gap / 2f, gap) - gap / 2f, height, .12f);
	}
}
