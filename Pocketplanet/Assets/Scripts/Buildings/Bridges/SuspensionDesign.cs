using UnityEngine;

namespace Buildings
{
	internal sealed class SuspensionDesign : BridgeDesign
	{
		const float TowerPlace = .58f, OrdinaryHeight = 1.85f, TowerWidth = .11f;
		const float CableDrop = .11f, CableLow = .2f, CableWidth = .034f, HangerGap = .24f;
		static readonly Color32 SteelShade = new(144, 48, 65, 255);
		readonly float tower, towerHeight, cableTop;

		public SuspensionDesign(float span, bool walkway) : base(span, walkway)
		{
			tower = Half * TowerPlace;
			towerHeight = OrdinaryHeight * Stature;
			cableTop = towerHeight - CableDrop;
		}

		protected override Color32 Steel { get; } = new(206, 74, 58, 255);
		protected override Color32 SteelLight { get; } = new(244, 126, 92, 255);
		public override float Top => towerHeight + .05f;

		protected override bool CanPlaceLamp(float along) => Mathf.Abs(Mathf.Abs(along) - tower) > .25f;

		protected override Color32 Structure(float along, float height)
		{
			float fromTower = Mathf.Abs(along) - tower;
			if (height <= RoadBottom)
				return BridgePier.At(along < 0f ? along + tower : along - tower, height, .16f);
			var column = Tower(along < 0f ? -fromTower : fromTower, height);
			return column.a > 0 ? column : Cable(along, fromTower, height);
		}

		Color32 Tower(float across, float height)
		{
			float side = Mathf.Abs(across);
			float depth = towerHeight - height;
			bool cap = depth < .12f;
			float width = TowerWidth + (cap || height < .16f ? .04f : 0f);
			if (height > towerHeight || side > width)
				return Clear;
			if (side > width - .02f || depth < .02f || cap && depth > .095f || height > .13f && height < .16f)
				return Ink;
			if (cap)
				return side < .055f ? Lamp : Steel;
			if (across > width - .065f || depth < .16f)
				return SteelShade;
			if (across < -width + .055f)
				return SteelLight;
			return height > .18f && Every(height, .4f) < .025f ? SteelShade : Steel;
		}

		Color32 Cable(float along, float fromTower, float height)
		{
			if (Mathf.Abs(along) > Half)
				return Clear;
			float sag = fromTower < 0f
				? CableLow + (cableTop - CableLow) * (along / tower) * (along / tower)
				: cableTop * Mathf.Pow(1f - fromTower / (Half - tower), 1.25f);
			float slope = fromTower < 0f ? 2f * (cableTop - CableLow) * along / (tower * tower) : cableTop / (Half - tower);
			if (height > sag + .12f)
				return Clear;
			if (Mathf.Abs(height - sag) / Mathf.Sqrt(1f + slope * slope) < CableWidth)
				return height > sag ? SteelLight : Ink;
			return height < sag && Mathf.Abs(Every(along + HangerGap / 2f, HangerGap) - HangerGap / 2f) < Pixel ? Ink : Clear;
		}
	}
}
