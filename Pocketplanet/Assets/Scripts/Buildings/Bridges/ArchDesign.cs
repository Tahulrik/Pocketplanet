using UnityEngine;

namespace Buildings
{
	internal sealed class ArchDesign : BridgeDesign
	{
		const float Rise = 1.35f, RibWidth = .05f, HangerGap = .42f, PierInset = .3f;

		public ArchDesign(float span, bool walkway) : base(span, walkway) { }

		protected override Color32 Steel { get; } = new(62, 142, 150, 255);
		protected override Color32 SteelLight { get; } = new(128, 204, 196, 255);
		public override float Top => Rise + .1f;

		protected override Color32 Structure(float along, float height)
		{
			if (height <= RoadBottom)
				return Pier(along < 0f ? along + Half - PierInset : along - Half + PierInset, height, .13f);
			float share = along / Half;
			float crown = Rise * (1f - share * share);
			float steepness = 2f * Rise * share / Half;
			var rib = Rib(Mathf.Abs(height - crown) / Mathf.Sqrt(1f + steepness * steepness), RibWidth);
			if (rib.a > 0 || height > crown)
				return rib;
			return Mathf.Abs(Every(along + HangerGap / 2f, HangerGap) - HangerGap / 2f) < Pixel ? Ink : Clear;
		}
	}
}
