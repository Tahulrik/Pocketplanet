using UnityEngine;

namespace Buildings
{
	/// <summary>A landmark that starts small and grows once.</summary>
	public abstract partial class GrowingLandmark : Building, ILandmark, IStartsSmall
	{
		internal const int GrowthPrice = UpgradePrice.SecondLevel;
		internal const int GrowthHealth = 100;

		[SerializeField] Sprite fullFront;
		UpgradeWork growth;

		public bool IsSmall { get; private set; } = true;
		internal bool CanGrow => IsSmall && Ready && !IsOnFire && !IsUnderWork;
		internal override IWorkInProgress Work => growth != null ? growth : base.Work;

		internal bool TryGrow(GameHandler payer)
		{
			if (!CanGrow || payer == null || payer.gamePoints < GrowthPrice)
				return false;
			payer.SpendGamePoint(GrowthPrice);
			BeginGrowth();
			return true;
		}

		void BeginGrowth()
		{
			growth = UpgradeWork.Begin(this, WorkTimes.LandmarkGrowth, EndGrowth);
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
			? WorkScaffold.Raise(this, purpose, fullFront)
			: base.RaiseCover(purpose);

		void Grow()
		{
			MaxHealth += GrowthHealth;
			Health += GrowthHealth;
			ShowFull();
		}

		void ShowFull()
		{
			IsSmall = false;
			StationFront.Show(this, fullFront);
		}
	}
}
