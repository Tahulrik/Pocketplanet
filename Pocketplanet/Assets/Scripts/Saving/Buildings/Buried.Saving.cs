using Saving;
using UnityEngine;

internal abstract partial class BuriedBuilding
{
	internal virtual void Save(SavedValues to)
	{
		to.Set("arc", Arc);
		to.Set("health", Health);
		SavedLevel.Write(to, Level);
		if (growth != null)
			to.Set("growth", growth.Progress);
		if (IsUnderConstruction)
			to.Set("construction", Progress);
	}

	internal void Load(SavedValues from)
	{
		if (SavedLevel.TryRead(from, out int level))
			SetLevel(level);
		Health = Mathf.Clamp(from.Number("health", MaxHealth), 0f, MaxHealth);
		LoadFurnishings(from);
		if (from.Has("construction"))
			BeginConstruction(from.Number("construction"));
		else if (from.Has("growth") && CanGrow)
			BeginGrowth(from.Number("growth"));
		Restored?.Invoke();
	}

	private protected virtual void LoadFurnishings(SavedValues from) { }
}

internal sealed partial class Bunker
{
	internal override void Save(SavedValues to)
	{
		base.Save(to);
		to.Set("bunks", Bunks);
		to.Set("stores", Stores);
		if (improvements != null)
		{
			to.Set("furnishing", improvements.Progress);
			to.Set("addingStorage", addingStorage);
		}
	}

	private protected override void LoadFurnishings(SavedValues from)
	{
		Bunks = Mathf.Clamp(from.Whole("bunks"), 0, MaxLevel);
		Stores = Mathf.Clamp(from.Whole("stores"), 0, MaxLevel);
		addingStorage = from.Flag("addingStorage");
		if (from.Has("furnishing") && CanImprove(addingStorage))
			improvements = new TimedWork(6, from.Number("furnishing"));
	}
}

internal sealed partial class Generator
{
	internal override void Save(SavedValues to)
	{
		base.Save(to);
		to.Set("fuel", Fuel);
	}

	private protected override void LoadFurnishings(SavedValues from) =>
		Fuel = Mathf.Clamp(from.Number("fuel", Tank), 0f, Tank);
}
