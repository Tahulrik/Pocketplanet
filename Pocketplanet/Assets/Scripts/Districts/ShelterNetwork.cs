using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class ShelterNetwork
{
    internal const float MaxSpan = 3.2f;
    readonly IPlanet planet;
    readonly BuriedGround ground;
    readonly OccupancyTrack track;
    readonly List<Bunker> shelters = new();
    readonly List<Passage> passages = new();
    readonly List<Tunnel> tunnels = new();
    readonly HashSet<Bunker> visited = new();
    internal IReadOnlyList<Bunker> Shelters => shelters;
    internal IReadOnlyList<Passage> Passages => passages;
    internal IReadOnlyList<Tunnel> Tunnels => tunnels;
    internal event System.Action Changed;
    internal float Circumference => planet.Frame.Circumference;

    internal ShelterNetwork(IPlanet planet, BuriedGround ground)
    {
        this.planet = planet;
        this.ground = ground;
        track = planet.Underground.Track(0);
    }

    internal float Distance(float a, float b) => ArcRange.Distance(a, b, Circumference);

    /// <summary>These bunkers and every one joined to them by open tunnels, nearest first.</summary>
    internal List<Bunker> Joined(IEnumerable<Bunker> starts)
    {
        var found = new List<Bunker>();
        visited.Clear();
        foreach (var start in starts)
            if (start != null && start.Standing && visited.Add(start))
                found.Add(start);
        for (int i = 0; i < found.Count; i++)
            foreach (var passage in passages)
            {
                var next = passage.Other(found[i]);
                if (passage.Open && next != null && visited.Add(next))
                    found.Add(next);
            }
        return found;
    }

    internal bool Vacant(float arc) => ground.Vacant(arc);

    internal Bunker Build(float arc)
    {
        var bunker = ground.Dig<Bunker>("Civilian bunker", arc);
        if (bunker == null)
            return null;
        bunker.Collapsed += Evacuate;
        bunker.Restored += Announce;
        shelters.Add(bunker);
        Announce();
        return bunker;
    }

    internal Passage Connection(Bunker first, Bunker second)
    {
        foreach (var passage in passages)
            if (passage.Other(first) == second)
                return passage;
        return null;
    }

    internal bool CanLink(Bunker a, Bunker b, out ArcRange gap)
    {
        gap = default;
        if (a == null || b == null || a == b || !a.Standing || !b.Standing || Connection(a,b) != null)
            return false;
        float delta = ArcRange.SignedDelta(a.Arc, b.Arc, Circumference);
        if (Mathf.Abs(delta) > MaxSpan)
            return false;
        // Leave a small tolerance at each endpoint for wraparound rounding.
        const float epsilon = .0002f;
        float start = (delta > 0 ? a : b).Arc + Bunker.Width / 2 + epsilon;
        float span = Mathf.Abs(delta) - Bunker.Width - 2 * epsilon;
        gap = new ArcRange(start, Mathf.Max(0, span), Circumference);
        return span <= 0 || track.IsFree(gap) && Reach.SameContinent(a, b);
    }

    internal bool Link(Bunker first, Bunker second)
    {
        if (!CanLink(first, second, out var gap))
            return false;
        var link = new Passage(first, second, gap);
        if (gap.Length > 0 && !track.TryAdd(link, gap))
            return false;
        passages.Add(link);
        var tunnel = Tunnel.For(link, planet.Frame);
        tunnel.Changed += Announce;
        tunnels.Add(tunnel);
        Announce();
        return true;
    }

    void Announce() => Changed?.Invoke();

    /// <summary>The nearest bunker on that side that a tunnel can still reach.</summary>
    internal Bunker Linkable(Bunker from, bool rising)
    {
        Bunker best = null;
        float nearest = float.MaxValue;
        foreach (var other in shelters)
        {
            float delta = ArcRange.SignedDelta(from.Arc, other.Arc, Circumference);
            if (delta > 0 != rising || Mathf.Abs(delta) >= nearest || !CanLink(from, other, out _))
                continue;
            best = other;
            nearest = Mathf.Abs(delta);
        }
        return best;
    }

    void Evacuate(BuriedBuilding lost) => Evacuate((Bunker)lost);

    void Evacuate(Bunker bunker)
    {
        for (int i = passages.Count - 1; i >= 0; i--)
            if (passages[i].Other(bunker) != null)
            {
                track.Remove(passages[i]);
                passages.RemoveAt(i);
                Discard(tunnels[i]);
                tunnels.RemoveAt(i);
            }
        while (bunker.Beds.Count > 0)
            bunker.Beds[0].Release();
        Announce();
    }

    static void Discard(Tunnel tunnel)
    {
        if (tunnel != null)
            Object.Destroy(tunnel.gameObject);
    }

    internal void Remove(Bunker bunker)
    {
        if (!shelters.Remove(bunker))
            return;
        Evacuate(bunker);
        bunker.Collapsed -= Evacuate;
        bunker.Restored -= Announce;
        ground.Fill(bunker);
    }

    internal void Dispose()
    {
        while (shelters.Count > 0)
            Remove(shelters[shelters.Count - 1]);
    }
}
