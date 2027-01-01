using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A landmark that starts small and grows twice.</summary>
	public abstract partial class GrowingLandmark : Building, ILandmark, IStartsSmall, IGrows
	{
		[SerializeField] Sprite fullFront;
		BuildingGrowth growth;

		internal BuildingGrowth Growth => growth ??= new BuildingGrowth(this);
		BuildingGrowth IGrows.Growth => Growth;
		internal int Level => Growth.Level;
		public bool IsSmall => Level == 1;
		float IGrows.RoomFrontHeight => fullFront.rect.height;
		internal override IWorkInProgress Work => Growth.Work ?? base.Work;

		internal abstract string NextBenefit { get; }
		string IGrows.NextBenefit => NextBenefit;

		internal virtual ArcRange? NextReach(float arc) => null;
		ArcRange? IGrows.NextReach(float arc) => NextReach(arc);

		Sprite IGrows.FrontAt(int level) => StationFront.At(fullFront, level);

		internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade
			? Growth.RaiseScaffold()
			: base.RaiseCover(purpose);

		private protected virtual void Grow() => Growth.Raise();
		void IGrows.Grow() => Grow();
	}
}
