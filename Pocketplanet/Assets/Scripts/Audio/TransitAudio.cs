using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class TransitAudio
{
    Dictionary<TransitTrain, bool> current = new();
    Dictionary<TransitTrain, bool> previous = new();

    internal void Listen(CityAudio audio, PlanetDistricts city, float depth)
    {
        var trains = city.Subway.Network.Trains;
        for (int i = 0; i < trains.Count; i++)
        {
            var train = trains[i];
            bool stopped = train.At != null;
            bool changed = Changed(train, stopped);
            if (depth < .1f || stopped && !changed)
                continue;
            float track = train.Direction > 0 ? SubwayMap.UpperTrack : SubwayMap.LowerTrack;
            var point = city.Planet.Frame.ToWorld(new PlanetCoord(train.Arc, -track));
            if (changed)
                audio.At(stopped ? CityCue.Brake : CityCue.Board, point, stopped ? .12f : .095f, 6, CityLayer.Underground);
            if (!stopped)
                audio.Loop(CityCue.Rail, point, .13f * depth);
        }

        var routes = city.Transit.Shipping.Routes;
        for (int i = 0; i < routes.Count; i++)
        {
            var route = routes[i];
            var ship = route.Vehicle;
            if (ship == null)
                continue;
            bool stopped = ship.At != null;
            bool changed = Changed(ship, stopped);
            if (!audio.SurfaceAudible || stopped && !changed)
                continue;
            var point = city.Planet.Frame.Center + route.Course.At(route.Course.Fold(ship.Arc));
            if (changed)
                audio.At(stopped ? CityCue.Moor : CityCue.Horn, point, .18f, 9);
            if (!stopped)
                audio.Track(CityCue.Harbor, point, .13f);
        }

        (previous, current) = (current, previous);
        current.Clear();
    }

    bool Changed(TransitTrain vehicle, bool stopped)
    {
        current[vehicle] = stopped;
        return previous.TryGetValue(vehicle, out bool wasStopped) && stopped != wasStopped;
    }

    internal void Reset()
    {
        current.Clear();
        previous.Clear();
    }
}
