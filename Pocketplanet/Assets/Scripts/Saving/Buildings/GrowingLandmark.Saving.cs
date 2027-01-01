using Saving;

namespace Buildings
{
	public abstract partial class GrowingLandmark
	{
		private protected override void SaveUpgrades(SavedValues to)
		{
			SavedLevel.Write(to, Level);
			if (growth != null)
				to.Set("growth", growth.Progress);
		}

		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			int level = LevelIn(from);
			if (level > 1)
				ShowLevel(level);
		}

		// One from before they started small keeps its size, and is as strong as one that has grown.
		static int LevelIn(SavedValues from)
		{
			if (SavedLevel.TryRead(from, out int level))
				return level;
			if (from.Flag("small"))
				return 1;
			if (!from.Flag("grown"))
				SavedLevel.AddHealthOfOneLevel(from);
			return 2;
		}

		private protected override void ResumeWork(SavedValues from)
		{
			if (Level == LevelRules.Highest || !from.Has("growth"))
				return;
			BeginGrowth();
			growth.Resume(from.Number("growth"));
		}
	}
}
