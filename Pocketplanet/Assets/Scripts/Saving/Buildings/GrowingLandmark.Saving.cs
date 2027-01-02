using Saving;

namespace Buildings
{
	public abstract partial class GrowingLandmark
	{
		private protected override void SaveUpgrades(SavedValues to) => Growth.Save(to);

		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			Growth.Restore(LevelIn(from));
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

		private protected override void ResumeWork(SavedValues from) => Growth.Resume(from);
	}
}
