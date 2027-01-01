using Saving;

namespace Buildings
{
	public sealed partial class BunkerEntrance
	{
		private protected override void SaveUpgrades(SavedValues to)
		{
			base.SaveUpgrades(to);
			Growth.Save(to);
		}

		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			Growth.Prepare(from);
		}

		private protected override void ResumeWork(SavedValues from)
		{
			base.ResumeWork(from);
			Growth.Resume(from);
		}
	}
}
