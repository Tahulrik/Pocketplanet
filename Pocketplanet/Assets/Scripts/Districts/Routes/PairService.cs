using System;
using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

/// <summary>Joins terminals of one kind in pairs, and runs the route of every pair.</summary>
internal abstract class PairService
{
    readonly Predicate<CitizenBehaviour> mayRide;
    readonly List<PairRoute> routes = new();
    readonly List<Terminal> free = new();
    readonly List<(Terminal, float)> stranded = new();

    protected PairService(IPlanet planet, Predicate<CitizenBehaviour> mayRide)
    {
        Planet = planet;
        this.mayRide = mayRide;
    }

    protected IPlanet Planet { get; }
    protected abstract TransitSettings Settings { get; }
    protected abstract float ShortestCourse { get; }
    internal IReadOnlyList<PairRoute> Routes => routes;

    protected abstract bool Serves(Terminal terminal);
    /// <summary>Null when there is no way between them.</summary>
    protected abstract Course Chart(Terminal from, Terminal to);

    protected virtual void Opened(PairRoute route) { }

    internal PairRoute RouteOf(Terminal terminal)
    {
        foreach (var route in routes)
            if (route.Uses(terminal))
                return route;
        return null;
    }

    internal virtual void Tick(float seconds)
    {
        foreach (var route in routes)
            route.Tick(seconds);
        routes.RemoveAll(route => route.IsOver);
        PairUp();
    }

    // Finding a way is slow, so terminals that found no partner only try again once others are free or one has moved.
    void PairUp()
    {
        FindFree();
        if (free.Count < 2 || AreStillStranded())
            return;
        while (TryOpenBest())
            FindFree();
        stranded.Clear();
        foreach (var terminal in free)
            stranded.Add((terminal, Reach.ArcOf(terminal)));
    }

    bool AreStillStranded()
    {
        if (free.Count != stranded.Count)
            return false;
        for (int i = 0; i < free.Count; i++)
            if (stranded[i] != (free[i], Reach.ArcOf(free[i])))
                return false;
        return true;
    }

    void FindFree()
    {
        free.Clear();
        for (int i = 0; i < Terminal.All.Count; i++)
            if (Terminal.All[i] is { Open: true } terminal && Serves(terminal) && RouteOf(terminal) == null)
                free.Add(terminal);
        if (free.Count < 2)
            stranded.Clear();
    }

    bool TryOpenBest()
    {
        (Terminal From, Terminal To, Course Course)? best = null;
        for (int i = 0; i < free.Count; i++)
            for (int j = i + 1; j < free.Count; j++)
            {
                var course = Chart(free[i], free[j]);
                if (course == null || course.Length < ShortestCourse)
                    continue;
                if (best is not { } known || IsBetter(free[i], free[j], course, known))
                    best = (free[i], free[j], course);
            }
        if (best is not { } pair)
            return false;
        var route = new PairRoute(pair.From, pair.To, pair.Course, Settings, Planet.Frame, mayRide);
        routes.Add(route);
        RouteMiniature.Launch(route, Planet.Frame);
        Opened(route);
        return true;
    }

    static bool IsBetter(Terminal from, Terminal to, Course course, (Terminal From, Terminal To, Course Course) known)
    {
        bool joins = !Reach.SameContinent(from, to);
        bool knownJoins = !Reach.SameContinent(known.From, known.To);
        return joins != knownJoins ? joins : course.Length < known.Course.Length;
    }
}
