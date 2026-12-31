using UnityEngine;

namespace Buildings
{
	internal sealed class SuspensionDesign : BridgeDesign
	{
		const float TowerPlace = .58f, OrdinaryHeight = 1.85f, TowerWidth = .09f;
		const float CableDrop = .11f, CableLow = .2f, CableWidth = .024f, HangerGap = .24f;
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

		protected override Color32 Structure(float along, float height)
		{
			float fromTower = Mathf.Abs(along) - tower;
			if (height <= RoadBottom)
				return Pier(along < 0f ? along + tower : along - tower, height, .15f);
			var column = Tower(along < 0f ? -fromTower : fromTower, height);
			return column.a > 0 ? column : Cable(along, fromTower, height);
		}

		Color32 Tower(float across, float height)
		{
			float side = Mathf.Abs(across);
			bool cap = height > towerHeight - .07f;
			float width = TowerWidth + (cap ? .03f : 0f);
			if (height > towerHeight || side > width)
				return Clear;
			if (side > width - Pixel || height > towerHeight - Pixel || height > .3f && Every(height, .42f) < 2 * Pixel)
				return Ink;
			return across < -TowerWidth * .3f ? SteelLight : Steel;
		}

		Color32 Cable(float along, float fromTower, float height)
		{
			float sag = fromTower < 0f
				? CableLow + (cableTop - CableLow) * (along / tower) * (along / tower)
				: cableTop * Mathf.Pow(1f - fromTower / (Half - tower), 1.25f);
			float slope = fromTower < 0f ? 2f * (cableTop - CableLow) * along / (tower * tower) : cableTop / (Half - tower);
			if (Mathf.Abs(along) > Half || height > sag + .12f)
				return Clear;
			if (Mathf.Abs(height - sag) / Mathf.Sqrt(1f + slope * slope) < CableWidth)
				return height > sag ? SteelLight : Ink;
			return height < sag && Mathf.Abs(Every(along + HangerGap / 2f, HangerGap) - HangerGap / 2f) < Pixel / 2f ? StoneLight : Clear;
		}
	}
}
