using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using Saving;

/// <summary>The rooms of one resort that were turned into guest suites.</summary>
internal sealed class GuestSuites
{
    readonly Resort resort;
    readonly List<GuestSuite> suites = new();

    internal IReadOnlyList<GuestSuite> All => suites;
    internal int BedsLost => suites.Count * GuestSuite.BedsLost;

    internal GuestSuites(Resort resort) => this.resort = resort;

    internal int GuestsInside
    {
        get
        {
            int inside = 0;
            foreach (var suite in suites)
                inside += suite.Guests.Count(guest => guest != null && resort.PeopleInside.Contains(guest.gameObject));
            return inside;
        }
    }

    internal static bool Fits(InteriorRoom room) =>
        room is WorkplaceRoom { Suite: null, Benefit: RoomBenefit.Guests, IsPlanned: false };

    internal bool CanConvert(InteriorRoom room, GameHandler payer) => Fits(room) && !room.IsUnderConstruction
        && resort.Ready && !resort.IsOnFire && !resort.IsUnderWork && UpgradePrice.CanPay(payer, GuestSuite.Price);

    internal bool TryConvert(InteriorRoom room, GameHandler payer)
    {
        if (!CanConvert(room, payer))
            return false;
        UpgradePrice.Pay(payer, GuestSuite.Price);
        Convert(room, payer, 0f);
        return true;
    }

    internal GuestSuite In(int room) => suites.Find(suite => suite.Room.Index == room);

    void Convert(InteriorRoom room, GameHandler game, float progress)
    {
        var suite = new GuestSuite(resort, room);
        suites.Add(suite);
        ((WorkplaceRoom)room).Suite = suite;
        if (progress >= 1f)
            suite.Open();
        else
            room.Rebuild(game, GuestSuite.WorkSeconds, progress, suite.Open);
    }

    internal void Lose(InteriorRoom room)
    {
        if (In(room.Index) is not { } suite)
            return;
        suites.Remove(suite);
        suite.Lose();
    }

    internal void Save(SavedValues to)
    {
        if (suites.Count == 0)
            return;
        to.Set("suites", suites.Select(suite => suite.Room.Index));
        to.Set("suiteWork", suites.Select(suite => suite.IsReady ? 1f : suite.Room.Progress));
    }

    internal void Load(SavedValues from, GameHandler game)
    {
        int[] places = from.Wholes("suites");
        float[] work = from.Numbers("suiteWork");
        for (int i = 0; i < places.Length && i < work.Length; i++)
            if (places[i] >= 0 && places[i] < resort.InteriorRooms.Count && Fits(resort.InteriorRooms[places[i]]))
                Convert(resort.InteriorRooms[places[i]], game, work[i]);
    }
}
