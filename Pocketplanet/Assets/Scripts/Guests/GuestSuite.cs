using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;

/// <summary>A hotel room for one special guest, or for two who travel together.</summary>
internal sealed class GuestSuite : IGuestHome
{
    internal const int Price = 10;
    internal const int BedsLost = 4;
    internal const float WorkSeconds = 60f;

    readonly List<Citizen_Guest> guests = new();
    bool isLost;

    internal Resort Resort { get; }
    public InteriorRoom Room { get; }
    internal IReadOnlyList<Citizen_Guest> Guests => guests;
    public Citizen_Guest Guest => guests.Count > 0 ? guests[0] : null;
    public Building Building => Resort;
    public bool LetsIn => !isLost && Resort.Open;
    internal bool IsReady { get; private set; }
    public bool Stands => !isLost && Resort != null && Resort.Ready;
    internal bool IsFree => IsReady && Guest == null && Resort.Open;

    internal GuestSuite(Resort resort, InteriorRoom room)
    {
        Resort = resort;
        Room = room;
    }

    internal void Open() => IsReady = true;

    /// <summary>The room is gone, which ends the visit of whoever lives in it.</summary>
    internal void Lose()
    {
        isLost = true;
        foreach (var guest in guests)
            if (guest != null && guest.CurrentAction is Citizens.Actions.HomeStay stay)
                stay.StopAction();
    }

    public void CheckIn(Citizen_Guest guest) => guests.Add(guest);
    public void CheckOut(Citizen_Guest guest) => guests.Remove(guest);

    internal string Describe() => !IsReady ? "Becomes a guest suite"
        : Guest != null ? string.Join(" and ", guests.Select(guest => CharacterNames.Of(guest.gameObject))) : "Waiting for a special guest";
}
