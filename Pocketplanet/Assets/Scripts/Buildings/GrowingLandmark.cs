using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A landmark that starts small and grows twice.</summary>
	public abstract partial class GrowingLandmark : Building, ILandmark, IStartsSmall
	{
		[SerializeField] Sprite fullFront;
		UpgradeWork growth;

		internal int Level { get; private set; } = 1;
		public bool IsSmall => Level == 1;
		internal bool CanGrow => Level < LevelRules.Highest && Ready && !IsOnFire && !IsUnderWork;
		internal float FullHeight => fullFront.rect.height;
		internal override IWorkInProgress Work => growth != null ? growth : base.Work;
		Sprite NextFront => StationFront.At(fullFront, Level + 1);

		/// <summary>What the next level brings, for the question that comes first.</summary>
		internal abstract string NextBenefit { get; }

		/// <summary>How far it would reach after growing. Null for one without a range.</summary>
		internal virtual ArcRange? NextReach(float arc) => null;

		internal bool TryGrow(GameHandler payer)
		{
			if (!CanGrow || payer == null || payer.gamePoints < LevelRules.PriceOf(Level + 1))
				return false;
			payer.SpendGamePoint(LevelRules.PriceOf(Level + 1));
			BeginGrowth();
			return true;
		}

		void BeginGrowth()
		{
			growth = UpgradeWork.Begin(this, LevelRules.SecondsFor(Level + 1), EndGrowth);
			RefreshActions();
			RefreshCondition();
		}

		void EndGrowth(bool completed)
		{
			growth = null;
			if (!completed)
				return;
			Grow();
			RefreshActions();
			RefreshCondition();
		}

		internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade
			? WorkScaffold.Raise(this, purpose, NextFront)
			: base.RaiseCover(purpose);

		private protected virtual void Grow()
		{
			MaxHealth += LevelRules.HealthPerLevel;
			Health += LevelRules.HealthPerLevel;
			ShowLevel(Level + 1);
		}

		void ShowLevel(int level)
		{
			Level = level;
			StationFront.Show(this, StationFront.At(fullFront, level));
		}
	}
}
