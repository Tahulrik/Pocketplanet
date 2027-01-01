using System;
using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

/// <summary>Knows which bunkers each entrance leads to. Worked out again whenever the ground, a bunker or an entrance changes.</summary>
internal sealed class EntranceRoutes
{
    readonly ShelterNetwork network;
    readonly OccupancyTrack ground;
    readonly List<(BunkerEntrance entrance, bool ready, bool open, float arc, float span)> known = new();
    readonly List<EntranceRoute> routes = new();
    bool stale = true;

    internal event Action Changed;

    internal EntranceRoutes(ShelterNetwork network, OccupancyTrack ground)
    {
        this.network = network;
        this.ground = ground;
        ground.Changed += Forget;
        network.Changed += Forget;
    }

    internal void Dispose()
    {
        ground.Changed -= Forget;
        network.Changed -= Forget;
    }

    void Forget() => stale = true;

    /// <summary>Every finished entrance, also one that is on fire.</summary>
    internal IReadOnlyList<EntranceRoute> All
    {
        get
        {
            Refresh();
            return routes;
        }
    }

    internal void Refresh()
    {
        if (!stale && !EntrancesChanged())
            return;
        stale = false;
        known.Clear();
        routes.Clear();
        foreach (var entrance in BunkerEntrance.All)
        {
            known.Add(StateOf(entrance));
            if (entrance.Ready)
                routes.Add(RouteFrom(entrance));
        }
        Changed?.Invoke();
    }

    bool EntrancesChanged()
    {
        var all = BunkerEntrance.All;
        if (all.Count != known.Count)
            return true;
        for (int i = 0; i < all.Count; i++)
            if (known[i] != StateOf(all[i]))
                return true;
        return false;
    }

    static (BunkerEntrance, bool, bool, float, float) StateOf(BunkerEntrance entrance) =>
        (entrance, entrance.Ready, entrance.Open, Reach.ArcOf(entrance), entrance.CorridorSpan);

    EntranceRoute RouteFrom(BunkerEntrance entrance)
    {
        float arc = Reach.ArcOf(entrance);
        var leads = LeadsWithin(arc, entrance.CorridorSpan);
        return new EntranceRoute(entrance, arc, leads, network.Joined(leads));
    }

    /// <summary>The bunkers a new entrance there would lead to, nearest first. One that is being built counts.</summary>
    internal List<Bunker> LeadsFrom(float arc) => LeadsWithin(arc, ShelterNetwork.MaxSpan);

    /// <summary>The same for one with longer corridors.</summary>
    internal List<Bunker> LeadsWithin(float arc, float span)
    {
        var leads = new List<Bunker>();
        foreach (var bunker in network.Shelters)
            if (!bunker.HasCollapsed && network.Distance(arc, bunker.Arc) <= span
                && Reach.Land.ContinentAt(arc) == Reach.Land.ContinentAt(bunker.Arc) && IsClear(arc, bunker.Arc))
                leads.Add(bunker);
        leads.Sort((a, b) => network.Distance(arc, a.Arc).CompareTo(network.Distance(arc, b.Arc)));
        return leads;
    }

    // Corridors pass buried rooms and tunnels, but not a launch shaft or a stairwell to the subway.
    bool IsClear(float from, float to)
    {
        float delta = ArcRange.SignedDelta(from, to, network.Circumference);
        var corridor = new ArcRange(delta < 0 ? to : from, Math.Abs(delta), network.Circumference);
        foreach (var (occupant, _) in ground.OccupantsIn(corridor))
            if (occupant is not (BuriedBuilding or Passage))
                return false;
        return true;
    }

    internal bool Reaches(BunkerEntrance entrance, Bunker bunker) => RouteOf(entrance)?.Reaches(bunker) ?? false;

    internal IReadOnlyList<Bunker> ReachedFrom(BunkerEntrance entrance) =>
        RouteOf(entrance)?.Reached ?? Array.Empty<Bunker>();

    /// <summary>There is a way down, but so far only to bunkers that are still being built.</summary>
    internal bool AwaitsBunker(BunkerEntrance entrance) =>
        RouteOf(entrance) is { } route && route.Reached.Count == 0 && route.Leads.Count > 0;

    EntranceRoute RouteOf(BunkerEntrance entrance)
    {
        foreach (var route in All)
            if (route.Entrance == entrance)
                return route;
        return null;
    }

    internal bool HasEntrance(Bunker bunker)
    {
        foreach (var route in All)
            if (route.Open && route.Reaches(bunker))
                return true;
        return false;
    }

    /// <summary>The way up from a bunker: through the preferred entrance if that still works, else the nearest one.</summary>
    internal EntranceRoute WayOut(Bunker bunker, BunkerEntrance preferred)
    {
        EntranceRoute best = null;
        foreach (var route in All)
        {
            if (!route.Reaches(bunker))
                continue;
            if (route.Entrance == preferred)
                return route;
            if (best == null || network.Distance(route.Arc, bunker.Arc) < network.Distance(best.Arc, bunker.Arc))
                best = route;
        }
        return best;
    }
}
