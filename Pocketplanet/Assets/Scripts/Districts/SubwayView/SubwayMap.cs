using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using static HouseWidgets;

/// <summary>Draws the subway under the bunkers: tunnels, stations, trains and everybody in them.</summary>
internal sealed class SubwayMap
{
    internal const float Top = 1.3f;
    internal const float Bottom = 2.12f;
    const float Units = 1000;
    internal const float UpperTrack = 1.45f;
    internal const float LowerTrack = 1.95f;
    internal const float RailDrop = .145f;
    const float Coupling = .02f;
    const float TunnelStep = .5f;
    const float SwitchSpeed = .5f;
    static readonly Color32 Tunnel = new(38, 42, 62, 255);
    internal static readonly Color32 Rail = new(131, 140, 152, 255);

    sealed class DrawnTrain
    {
        internal readonly List<SubwayCarriage> Carriages = new();
        internal float Depth;
    }

    readonly PlanetFrame frame;
    readonly Subway subway;
    readonly RectTransform tunnels;
    readonly RectTransform stations;
    readonly RectTransform rolling;
    readonly List<TransitStop> drawnStops = new();
    readonly Dictionary<TransitStop, SubwayPlatform> platforms = new();
    readonly Dictionary<TransitTrain, DrawnTrain> trains = new();
    readonly Dictionary<TransitTrip, int> seated = new();
    readonly List<TransitTrain> retired = new();
    readonly Dictionary<(int left, int right), string> signs = new();

    internal SubwayMap(RectTransform root, PlanetDistricts city)
    {
        frame = city.Planet.Frame;
        subway = city.Subway;
        tunnels = OverlayFactory.CreateRect(root, "Subway tunnels");
        stations = OverlayFactory.CreateRect(root, "Subway stations");
        rolling = OverlayFactory.CreateRect(root, "Trains");
        // Their own canvas, so moving trains don't rebuild the tunnels every frame.
        rolling.gameObject.AddComponent<Canvas>();
    }

    internal void Draw()
    {
        if (StopsChanged())
            Build();
        DrawPeople();
        DrawTrains();
    }

    bool StopsChanged()
    {
        var stops = subway.Network.Stops;
        if (stops.Count != drawnStops.Count)
            return true;
        for (int i = 0; i < stops.Count; i++)
            if (stops[i] != drawnStops[i])
                return true;
        return false;
    }

    void Build()
    {
        Clear(tunnels);
        Clear(stations);
        platforms.Clear();
        drawnStops.Clear();
        drawnStops.AddRange(subway.Network.Stops);
        DigTunnels();
        foreach (var stop in drawnStops)
        {
            var platform = new SubwayPlatform(stations, stop);
            Place(platform.Root, stop.Arc, (Top + Bottom) / 2);
            platforms.Add(stop, platform);
        }
        foreach (var station in SubwayStation.All)
            if (subway.StopOf(station) is { } stop && platforms.TryGetValue(stop, out var platform))
                platform.FinishArt.Owner = station;
    }

    static void Clear(RectTransform parent)
    {
        foreach (Transform child in parent)
        {
            child.gameObject.SetActive(false);
            Object.Destroy(child.gameObject);
        }
    }

    void DigTunnels()
    {
        if (drawnStops.Count == 2)
            Dig(drawnStops[0], drawnStops[1], subway.Network.DirectionTo(drawnStops[0], drawnStops[1]));
        else if (drawnStops.Count > 2)
            for (int i = 0; i < drawnStops.Count; i++)
                Dig(drawnStops[i], drawnStops[(i + 1) % drawnStops.Count], 1);
    }

    void Dig(TransitStop from, TransitStop to, int direction)
    {
        float length = ArcRange.Wrap((to.Arc - from.Arc) * direction, frame.Circumference);
        int pieces = Mathf.CeilToInt(length / TunnelStep);
        for (int i = 0; i < pieces; i++)
        {
            float arc = from.Arc + direction * (i + .5f) * length / pieces;
            float width = length / pieces * Units;
            Segment(arc, (Top + Bottom) / 2, width, (Bottom - Top) * Units + 40, Ink);
            Segment(arc, (Top + Bottom) / 2, width, (Bottom - Top) * Units - 20, Tunnel);
            Segment(arc, UpperTrack + RailDrop, width, 14, Rail);
            Segment(arc, LowerTrack + RailDrop, width, 14, Rail);
        }
    }

    // A little wider than its share, so the straight pieces close the curve.
    void Segment(float arc, float depth, float width, float height, Color color) =>
        Place(Panel(tunnels, "Tunnel", 0, 0, width * 1.06f, height, color).rectTransform, arc, depth);

    void Place(RectTransform tile, float arc, float depth)
    {
        tile.anchoredPosition = frame.Outward(arc) * ((frame.Radius - depth) * Units);
        tile.localRotation = frame.UprightRotation(arc);
    }

    void DrawPeople()
    {
        foreach (var platform in platforms.Values)
            platform.Begin();
        var rides = subway.Rides;
        for (int i = 0; i < rides.Count; i++)
        {
            var ride = rides[i];
            var trip = ride.Trip;
            if (trip.Stage is not (TripStage.Stairs or TripStage.Waiting) ||
                !platforms.TryGetValue(trip.IsGoingUp ? trip.Exit : trip.From, out var platform))
                continue;
            for (int j = 0; j < ride.Riders.Count; j++)
                if (ride.Riders[j].Exists)
                    platform.Add(ride.Riders[j].Person, Climbed(trip));
        }
        foreach (var platform in platforms.Values)
            platform.Finish(Departures(platform.Stop));
    }

    float Climbed(TransitTrip trip)
    {
        if (trip.Stage != TripStage.Stairs)
            return 0;
        float left = Mathf.Clamp01(trip.StairsLeft / (trip.IsGoingUp ? trip.Exit : trip.From).StairSeconds);
        return Mathf.Max(.01f, trip.IsGoingUp ? 1 - left : left);
    }

    // The planet turns upright under the camera, so a rising arc runs to the left.
    string Departures(TransitStop stop)
    {
        int left = -1, right = -1;
        var running = subway.Network.Trains;
        for (int i = 0; i < running.Count; i++)
        {
            var train = running[i];
            if (train.At != stop)
                continue;
            int seconds = Mathf.CeilToInt(Mathf.Max(0, train.Countdown));
            if (train.Direction > 0)
                left = seconds;
            else
                right = seconds;
        }
        return left < 0 && right < 0 ? "Next train soon" : Sign(left, right);
    }

    string Sign(int left, int right)
    {
        if (signs.TryGetValue((left, right), out string text))
            return text;
        text = ((left < 0 ? "" : $"< {left} s") + "   " + (right < 0 ? "" : $"{right} s >")).Trim();
        signs.Add((left, right), text);
        return text;
    }

    void DrawTrains()
    {
        var running = subway.Network.Trains;
        retired.Clear();
        foreach (var train in trains.Keys)
            if (!Contains(running, train))
                retired.Add(train);
        for (int i = 0; i < retired.Count; i++)
            Remove(retired[i]);
        for (int i = 0; i < running.Count; i++)
            Draw(running[i]);
    }

    static bool Contains(IReadOnlyList<TransitTrain> running, TransitTrain train)
    {
        for (int i = 0; i < running.Count; i++)
            if (running[i] == train)
                return true;
        return false;
    }

    void Remove(TransitTrain train)
    {
        foreach (var carriage in trains[train].Carriages)
            Object.Destroy(carriage.Root.gameObject);
        trains.Remove(train);
    }

    void Draw(TransitTrain train)
    {
        float track = train.Direction > 0 ? UpperTrack : LowerTrack;
        if (!trains.TryGetValue(train, out var drawn))
            trains.Add(train, drawn = new DrawnTrain { Depth = track });
        // At the end of the line the train crosses over to the other track.
        drawn.Depth = Mathf.MoveTowards(drawn.Depth, track, SwitchSpeed * Time.deltaTime);
        int windows = train.Seats.Count / train.Carriages;
        while (drawn.Carriages.Count < train.Carriages)
            drawn.Carriages.Add(new SubwayCarriage(rolling, windows));
        while (drawn.Carriages.Count > train.Carriages)
            Uncouple(drawn.Carriages);
        float length = SubwayCarriage.WidthFor(windows) / Units + Coupling;
        float arcPerUnit = frame.Radius / (frame.Radius - drawn.Depth);
        for (int i = 0; i < drawn.Carriages.Count; i++)
            Place(drawn.Carriages[i].Root, train.Arc + (i - (drawn.Carriages.Count - 1) * .5f) * length * arcPerUnit, drawn.Depth);
        Seat(train, drawn.Carriages, windows);
    }

    static void Uncouple(List<SubwayCarriage> carriages)
    {
        Object.Destroy(carriages[^1].Root.gameObject);
        carriages.RemoveAt(carriages.Count - 1);
    }

    void Seat(TransitTrain train, List<SubwayCarriage> carriages, int windows)
    {
        seated.Clear();
        for (int i = 0; i < train.Seats.Count; i++)
            carriages[i / windows].Seat(i % windows, NextOf(train.Seats[i]));
    }

    // A party of two holds two seats: the first gets the first person, the second the other.
    CitizenBehaviour NextOf(TransitTrip trip)
    {
        if (trip == null)
            return null;
        seated.TryGetValue(trip, out int index);
        seated[trip] = index + 1;
        var riders = ((SubwayRide)trip.Party).Riders;
        return index < riders.Count && riders[index].Exists ? riders[index].Person : null;
    }
}
