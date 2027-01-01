using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

/// <summary>Who is visiting the city, and what it gets out of them together. Two guests with the same effect don't add up.</summary>
internal sealed class CityGuests : MonoBehaviour
{
    const int MostRewinds = 3;
    const int MostFoiled = 3;
    const string SavedRewinds = "rewinds";
    const string SavedFoiled = "foiledAttacks";

    readonly List<Citizen_Guest> guests = new();

    internal static CityGuests Current { get; private set; }
    internal static float UpgradeShareNow => Current != null ? Current.UpgradeShare : 1f;
    internal static int HappinessNow => 0;

    internal IReadOnlyList<Citizen_Guest> All => guests;
    internal float NuisanceShare { get; private set; } = 1f;
    internal int Rewinds { get; private set; }
    internal float UpgradeShare { get; private set; } = 1f;
    /// <summary>Attacks whose plan is known. They stay known after whoever told it has left.</summary>
    internal int FoiledAttacks { get; private set; }

    void Awake() => Current = this;
    void OnDestroy() => Volcano.AllRest = false;

    internal static int Soften(int nuisance) =>
        Current != null ? Mathf.CeilToInt(nuisance * Current.NuisanceShare) : nuisance;

    internal void Welcome(Citizen_Guest guest)
    {
        guests.Add(guest);
        Refresh();
    }

    internal void Forget(Citizen_Guest guest)
    {
        guests.Remove(guest);
        Refresh();
    }

    internal void ExpectRewind() => Rewinds = Mathf.Min(MostRewinds, Rewinds + 1);

    /// <summary>Whether the time traveler undoes what just happened.</summary>
    internal bool TurnBackTime()
    {
        if (Rewinds == 0)
            return false;
        Rewinds--;
        return true;
    }

    internal void LearnPlan() => FoiledAttacks = Mathf.Min(MostFoiled, FoiledAttacks + 1);

    /// <summary>Whether the next attack doesn't happen, because everybody knows about it.</summary>
    internal bool FoilAttack()
    {
        if (FoiledAttacks == 0)
            return false;
        FoiledAttacks--;
        ArrivalNotice.Show(this, "An attack was called off", "Everybody knew the plan already");
        return true;
    }

    // Asked for very often, so it is only worked out when somebody comes or their time is up.
    internal void Refresh()
    {
        NuisanceShare = 1f;
        UpgradeShare = 1f;
        bool turnsBack = false, calm = false;
        foreach (var guest in guests)
        {
            if (!guest.IsStaying)
                continue;
            NuisanceShare = Mathf.Min(NuisanceShare, guest.Profile.NuisanceShare);
            UpgradeShare = Mathf.Min(UpgradeShare, guest.Profile.UpgradeShare);
            calm |= guest.Profile.CalmsVolcanoes;
            turnsBack |= guest.Profile.TurnsBackTime;
        }
        Volcano.AllRest = calm;
        if (!turnsBack)
            Rewinds = 0;
    }

    internal void Save(SavedValues to)
    {
        to.Set(SavedRewinds, Rewinds);
        to.Set(SavedFoiled, FoiledAttacks);
    }

    internal void Load(SavedValues from)
    {
        Rewinds = Mathf.Clamp(from.Whole(SavedRewinds), 0, MostRewinds);
        FoiledAttacks = Mathf.Clamp(from.Whole(SavedFoiled), 0, MostFoiled);
    }
}
