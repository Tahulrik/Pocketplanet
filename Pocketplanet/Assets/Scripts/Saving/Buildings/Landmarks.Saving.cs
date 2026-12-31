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

		private protected override void SaveUpgrades(SavedValues to) => to.Set("level", StepsRisen);

		private protected override void LoadUpgrades(SavedValues from)
		{
			for (int steps = from.Whole("level"); steps > 0 && Level.Next != null; steps--)
				Rise();
		}
	}

	public sealed partial class Factory
	{
		private protected override void SaveUpgrades(SavedValues to) => to.Set("product", Product.ToString());
		private protected override void LoadUpgrades(SavedValues from) => Make(from.Choice("product", Product));
	}

	public sealed partial class Bridge
	{
		// What is being built on it takes seconds and is paid for, so it is simply there after loading.
		private protected override void SaveUpgrades(SavedValues to)
		{
			to.Set("look", (PendingUpgrade?.Look ?? Kind).ToString());
			to.Set("walkway", HasWalkway || PendingUpgrade is { Look: null });
		}

		internal override void Prepare(SavedValues from)
		{
			if (from.Has("look"))
				Kind = from.Choice("look", BridgeKind.Beam);
			HasWalkway = from.Flag("walkway");
		}
	}
}
