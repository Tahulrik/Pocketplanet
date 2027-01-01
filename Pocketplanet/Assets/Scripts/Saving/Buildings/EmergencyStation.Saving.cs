using System.Linq;
using Buildings;
using Saving;

public abstract partial class EmergencyStation
{
	const string NoModule = "Core";

	private protected override void SaveUpgrades(SavedValues to)
	{
		to.Set("small", core.StartedSmall);
		to.Set("core", IsUpgraded);
		to.Set("modules", fleet.Modules.Select(module => (int)module));
		if (work == null)
			return;
		to.Set("pending", pendingModule?.ToString() ?? NoModule);
		to.Set("work", work.Progress);
	}

	internal override void Prepare(SavedValues from)
	{
		base.Prepare(from);
		if (!from.Flag("small"))
			StartFull();
	}

	private protected override void LoadUpgrades(SavedValues from)
	{
		if (from.Flag("core"))
			EnlargeCore();
		foreach (int module in from.Wholes("modules"))
			EndModule((StationModule)module, true);
	}

	private protected override void ResumeWork(SavedValues from)
	{
		if (!from.Has("pending"))
			return;
		if (from.Text("pending") == NoModule)
			BeginCoreUpgrade();
		else
			BeginModule(from.Choice("pending", StationModule.Garage));
		work.Resume(from.Number("work"));
	}
}
