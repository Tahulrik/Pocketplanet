using System;
using System.Linq;
using Buildings;
using Saving;

public partial class Building_Normal_Service_Store
{
	private protected override void SaveUpgrades(SavedValues to)
	{
		base.SaveUpgrades(to);
		to.Set("shopType", Type.Name);
		to.Set("shopTypes", past.Write());
		to.Set("foodCounter", foodCounter);
		if (untilDecline is { } left)
			to.Set("untilDecline", left);
		if (conversion == null)
			return;
		to.Set("upcoming", Upcoming.Name);
		to.Set("conversion", UpgradeProgress);
	}

	private protected override void LoadUpgrades(SavedValues from)
	{
		int retained = from.Wholes("rooms").Length;
		if (retained > InteriorRooms.Count)
			Workplace.RefitShop(Type, retained);
		base.LoadUpgrades(from);
		untilDecline = from.Has("untilDecline") ? from.Number("untilDecline") : null;
		if (from.Has("shopType"))
			LoadType(from);
		else
			LoadBranch(from);
	}

	void LoadType(SavedValues from)
	{
		past.Read(from.Text("shopTypes", ""));
		var saved = ShopType.Named(from.Text("shopType")) ?? past.Best;
		past.Add(saved);
		ChangeTo(saved);
		foodCounter = from.Flag("foodCounter");
	}

	// Saves from before shops could change type for ever hold the way through a tree, such as "/Market/Supermarket".
	void LoadBranch(SavedValues from)
	{
		var steps = StepsOf(from.Text("branch", ""));
		foreach (var step in steps)
			past.Add(step);
		if (steps.Length > 0)
			ChangeTo(steps[^1]);
		foodCounter = Type.Level > 1 && originalTrade == Goods.Food;
		RestoreStockroom(from.Whole("reinforcement", 1));
	}

	static ShopType[] StepsOf(string path) => path.Split('/', StringSplitOptions.RemoveEmptyEntries)
		.Select(ShopType.Named).Where(step => step != null).ToArray();

	// A tool shop had no room for it, so its level was kept aside.
	void RestoreStockroom(int level) => ((WorkplaceRoom)InteriorRooms[1]).RestoreLevel(level);

	// It is paid already, so its needs don't matter any more.
	private protected override void ResumeWork(SavedValues from)
	{
		if (StepsOf(from.Text("upcoming", "")).LastOrDefault() is not { } next || next == Type)
			return;
		Convert(next);
		conversion.Resume(from.Number("conversion"));
	}
}
