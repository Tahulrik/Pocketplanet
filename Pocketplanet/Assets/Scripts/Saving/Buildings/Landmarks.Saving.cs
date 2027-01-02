using Saving;

namespace Buildings
{
	public sealed partial class Resort
	{
		int StepsRisen
		{
			get
			{
				int steps = 0;
				for (var level = ResortLevel.Lodge; level != Level; level = level.Next)
					steps++;
				return steps;
			}
		}

		private protected override void SaveUpgrades(SavedValues to)
		{
			to.Set("level", StepsRisen);
			if (rise != null)
				to.Set("rise", rise.Progress);
			Suites.Save(to);
		}

		private protected override void ResumeWork(SavedValues from)
		{
			Suites.Load(from, GameHandler.Instance);
			if (!from.Has("rise") || Level.Next == null)
				return;
			BeginRise();
			rise.Resume(from.Number("rise"));
		}

		private protected override void LoadUpgrades(SavedValues from)
		{
			for (int steps = from.Whole("level"); steps > 0 && Level.Next != null; steps--)
				Rise();
		}
	}

	public partial class Factory
	{
		private protected override void SaveUpgrades(SavedValues to)
		{
			base.SaveUpgrades(to);
			to.Set("product", Product.ToString());
		}

		private protected override void LoadUpgrades(SavedValues from)
		{
			Make(from.Choice("product", Product));
			// Its worker is still on the way.
			RunOn();
		}
	}

	public sealed partial class Bridge
	{
		const string PendingWalkway = "Walkway";

		private protected override void SaveUpgrades(SavedValues to)
		{
			to.Set("look", Kind.ToString());
			to.Set("walkway", HasWalkway);
			to.Set("broken", IsBroken);
			if (PendingUpgrade is not { } pending)
				return;
			to.Set("pending", pending.Look?.ToString() ?? PendingWalkway);
			to.Set("work", work.Progress);
		}

		private protected override void LoadUpgrades(SavedValues from)
		{
			if (!from.Flag("broken"))
				return;
			fall = 1f;
			Break();
		}

		private protected override void ResumeWork(SavedValues from)
		{
			if (!from.Has("pending"))
				return;
			Begin(from.Text("pending") == PendingWalkway ? BridgeUpgrade.Walkway : BridgeUpgrade.To(from.Choice("pending", Kind)));
			work.Resume(from.Number("work"));
		}

		internal override void Prepare(SavedValues from)
		{
			if (from.Has("look"))
				Kind = from.Choice("look", BridgeKind.Beam);
			HasWalkway = from.Flag("walkway");
		}
	}
}
