using Saving;

namespace Buildings
{
	/// <summary>The level of a building and the work on its next one.</summary>
	internal sealed class BuildingGrowth
	{
		const string Underway = "growth";

		readonly Building building;
		readonly IGrows plan;
		UpgradeWork work;
		UnityEngine.Sprite firstFront;

		internal BuildingGrowth(Building building)
		{
			this.building = building;
			plan = (IGrows)building;
		}

		internal int Level { get; private set; } = 1;
		internal IWorkInProgress Work => work;
		internal int NextPrice => plan.PriceOf(Level + 1);
		internal bool CanGrow => Level < LevelRules.Highest && building.Ready && !building.IsOnFire && !building.IsUnderWork;

		internal bool TryGrow(GameHandler payer)
		{
			if (!CanGrow || !UpgradePrice.CanPay(payer, NextPrice))
				return false;
			UpgradePrice.Pay(payer, NextPrice);
			Begin();
			return true;
		}

		void Begin()
		{
			work = UpgradeWork.Begin(building, LevelRules.SecondsFor(Level + 1), End);
			Announce();
		}

		void End(bool completed)
		{
			work = null;
			if (!completed)
				return;
			plan.Grow();
			Announce();
		}

		void Announce()
		{
			building.RefreshActions();
			building.RefreshCondition();
		}

		internal IWorkCover RaiseScaffold() => WorkScaffold.Raise(building, ScaffoldPurpose.Upgrade, plan.FrontAt(Level + 1));

		internal void Raise()
		{
			if (building.TakesDamage)
			{
				building.MaxHealth += LevelRules.HealthPerLevel;
				building.Health += LevelRules.HealthPerLevel;
			}
			Show(Level + 1);
		}

		/// <summary>The opposite of growing. False on the first level.</summary>
		internal bool TryLower()
		{
			if (Level == 1)
				return false;
			if (building.TakesDamage)
				building.LoseStrength(LevelRules.HealthPerLevel);
			Show(Level - 1);
			Announce();
			return true;
		}

		void Show(int level)
		{
			if (Level == 1)
				firstFront = building.Facade.sprite;
			Level = level;
			StationFront.Show(building, level == 1 ? firstFront : plan.FrontAt(level));
		}

		internal void Save(SavedValues to)
		{
			SavedLevel.Write(to, Level);
			if (work != null)
				to.Set(Underway, work.Progress);
		}

		/// <summary>One without a level in its save never grew.</summary>
		internal void Prepare(SavedValues from)
		{
			if (SavedLevel.TryRead(from, out int level))
				Restore(level);
		}

		internal void Restore(int level)
		{
			if (level > 1)
				Show(level);
		}

		internal void Resume(SavedValues from)
		{
			if (Level == LevelRules.Highest || !from.Has(Underway))
				return;
			Begin();
			work.Resume(from.Number(Underway));
		}
	}
}
