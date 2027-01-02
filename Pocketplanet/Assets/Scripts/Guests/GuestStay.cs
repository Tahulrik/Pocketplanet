using System.Collections.Generic;
using Buildings;
using Citizens;

/// <summary>One visit to the city. Guests who travel together share it, so that their time is up at the same moment.</summary>
internal sealed class GuestStay
{
    readonly List<Citizen_Guest> party = new();
    readonly HashSet<CitizenBehaviour> met = new();
    readonly HashSet<Building> seen = new();
    int contacts;

    internal HashSet<string> Visited { get; } = new();
    internal float SecondsLeft { get; set; }
    /// <summary>How many people they have met. Saved, unlike who it was.</summary>
    internal int Meetings { get; set; }
    /// <summary>How many of the buildings they drop in at still get wealthier.</summary>
    internal int Presents { get; set; }
    internal Citizen_Guest Leader => party.Count > 0 ? party[0] : null;
    internal bool MayVanish => party.TrueForAll(guest => guest.MayVanish);

    GuestStay(float seconds) => SecondsLeft = seconds;

    internal static GuestStay For(GuestProfile profile, IGuestHome home)
    {
        if (profile.IsPair)
            foreach (var guest in CityGuests.Current.All)
                if (guest.Profile == profile && guest.IsStaying)
                    return guest.Stay;
        return new GuestStay(home.VisitSeconds);
    }

    internal void Join(Citizen_Guest guest) => party.Add(guest);
    internal void Quit(Citizen_Guest guest) => party.Remove(guest);

    internal bool HasMet(CitizenBehaviour person) => met.Contains(person);
    internal bool HasSeen(Building building) => seen.Contains(building);
    /// <summary>False when they, or whoever came with them, were there already.</summary>
    internal bool TrySee(Building building)
    {
        if (!seen.Add(building))
            return false;
        ForgetDepartures();
        return true;
    }

    /// <summary>False when they know each other already.</summary>
    internal bool TryMeet(CitizenBehaviour person)
    {
        if (!met.Add(person))
            return false;
        Meetings++;
        ForgetDepartures();
        return true;
    }

    void ForgetDepartures()
    {
        if (++contacts < 64)
            return;
        contacts = 0;
        met.RemoveWhere(person => person == null);
        seen.RemoveWhere(place => place == null);
    }
}
