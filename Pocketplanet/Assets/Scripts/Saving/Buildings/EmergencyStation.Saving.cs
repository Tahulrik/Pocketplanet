using System.Linq;
using Buildings;
using Saving;

public abstract partial class EmergencyStation
{
	const string NoModule = "Core";

	private protected override void SaveUpgrades(SavedValues to)
	{
		SavedLevel.Write(to, Level);
		to.Set("modules", fleet.Modules.Select(module => (int)module));
		if (work == null)
			return;
		to.Set("pending", pendingModule?.ToString() ?? NoModule);
		to.Set("work", work.Progress);
	}

	internal override void Prepare(SavedValues from)
	{
		base.Prepare(from);
		int level = LevelIn(from);
		if (level > 1)
			ShowLevel(level);
	}

	// One from before they started small keeps its size, which is now worth a level of its own.
	static int LevelIn(SavedValues from)
	{
		if (SavedLevel.TryRead(from, out int level))
			return level;
		int upgrades = from.Flag("core") ? 1 : 0;
		if (from.Flag("small"))
			return 1 + upgrades;
		SavedLevel.AddHealthOfOneLevel(from);
		return 2 + upgrades;
	}

	private protected override void LoadUpgrades(SavedValues from)
	{
		foreach (int module in from.Wholes("modules"))
			EndModule((StationModule)module, true);
	}

	private protected override void ResumeWork(SavedValues from)
	{
		if (!from.Has("pending"))
			return;
		if (from.Text("pending") != NoModule)
			BeginModule(from.Choice("pending", StationModule.Garage));
		else if (Level < LevelRules.Highest)
			BeginCoreUpgrade();
		work?.Resume(from.Number("work"));
	}
}
