using UnityEngine;

namespace Buildings
{
	internal sealed class ArchDesign : BridgeDesign
	{
		const float OrdinaryRise = 1.35f, RibWidth = .07f, HangerGap = .42f, PierInset = .3f;

		readonly float rise;

		public ArchDesign(float span, bool walkway) : base(span, walkway) => rise = OrdinaryRise * Stature;

		protected override Color32 Steel { get; } = new(62, 142, 150, 255);
		protected override Color32 SteelLight { get; } = new(128, 204, 196, 255);
		public override float Top => rise + .1f;

		protected override Color32 Structure(float along, float height)
		{
			if (height <= RoadBottom)
				return BridgePier.At(along < 0f ? along + Half - PierInset : along - Half + PierInset, height, .14f);
			float share = along / Half;
			float crown = rise * (1f - share * share);
			float steepness = 2f * rise * share / Half;
			var rib = Rib(Mathf.Abs(height - crown) / Mathf.Sqrt(1f + steepness * steepness), RibWidth);
			if (rib.a > 0 || height > crown)
				return rib;
			return Mathf.Abs(Every(along + HangerGap / 2f, HangerGap) - HangerGap / 2f) < .015f ? Ink : Clear;
		}
	}
}
