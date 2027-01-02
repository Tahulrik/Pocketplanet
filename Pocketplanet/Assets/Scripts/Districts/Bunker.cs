using System;
using System.Collections.Generic;
using Buildings;

internal sealed partial class Bunker : BuriedBuilding
{
    const int MaxLevel = 2;
    internal const int Price = 2;
    public override int ActionState => PlanetDistricts.Current is not { } city ? 0 : HashCode.Combine(Standing, Health < MaxHealth,
        Bunks, Stores, city.Emergency.CanClear, city.Emergency.Outbreak, HashCode.Combine(city.Entrances.HasEntrance(this), city.Network.Shelters.Count, city.Network.Passages.Count, Level, CanGrow));
    protected override float BuildSeconds => WorkTimes.Bunker;
    internal int Bunks { get; private set; }
    internal int Stores { get; private set; }
    /// <summary>The beds in the room itself. The others are on the floors below.</summary>
    internal int RoomBeds => LevelRules.At(BuriedRules.Beds, 1) + 2 * Bunks;
    internal int Capacity => LevelRules.At(BuriedRules.Beds, Level) + 2 * Bunks;
    internal override string NextBenefit => $"{LevelRules.At(BuriedRules.Beds, Level + 1) - LevelRules.At(BuriedRules.Beds, Level)} more beds on a new floor";
    internal bool HasRoom => Standing && Beds.Count < Capacity;
    internal readonly List<SeekShelter> Beds = new();

    TimedWork improvements;
    bool addingStorage;
    private protected override TimedWork Furnishing => improvements;

    internal bool CanImprove(bool storage) => Standing && improvements == null && (!GodMode.Enabled || Growth == null)
        && (storage ? Stores : Bunks) < MaxLevel;

    internal bool Improve(bool storage)
    {
        if (!CanImprove(storage))
            return false;
        if (GodMode.Enabled)
        {
            addingStorage = storage;
            improvements = new TimedWork(6, 0);
        }
        else
            AddFurniture(storage);
        return true;
    }

    protected override void Update()
    {
        base.Update();
        if (improvements == null || Saving.CitySaver.IsLoading)
            return;
        if (!Standing)
        {
            improvements = null;
            return;
        }
        improvements.Advance(UnityEngine.Time.deltaTime);
        if (!improvements.IsDone)
            return;
        improvements = null;
        AddFurniture(addingStorage);
    }

    void AddFurniture(bool storage)
    {
        if (storage) Stores++;
        else Bunks++;
    }

    protected override void LoseFurnishings()
    {
        improvements = null;
        Stores = Bunks = 0;
    }
}
