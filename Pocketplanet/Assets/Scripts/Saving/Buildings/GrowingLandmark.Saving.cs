using Saving;

namespace Buildings
{
	public abstract partial class GrowingLandmark
	{
		private protected override void SaveUpgrades(SavedValues to)
		{
			to.Set(IsSmall ? "small" : "grown", true);
			if (growth != null)
				to.Set("growth", growth.Progress);
		}

		// One from before they started small keeps its size, and is as strong as one that has grown.
		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			if (from.Flag("small"))
				return;
			if (!from.Flag("grown"))
				Reinforce(from);
			ShowFull();
		}

		static void Reinforce(SavedValues from)
		{
			from.Set("extraHealth", from.Number("extraHealth") + GrowthHealth);
			if (from.Has("health"))
				from.Set("health", from.Number("health") + GrowthHealth);
		}

		private protected override void ResumeWork(SavedValues from)
		{
			if (!IsSmall || !from.Has("growth"))
				return;
			BeginGrowth();
			growth.Resume(from.Number("growth"));
		}
	}
}
