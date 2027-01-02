using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class DistrictAudio
{
    readonly TransitAudio transit = new();
    float nextSample;
    BuriedBuilding focus;
    BuriedBuilding previous;
    Vector2 center;
    int bars;
    bool selected;
    bool running;
    float score;

    internal void Listen(CityAudio audio, Camera camera, PlanetDistricts city, float depth)
    {
        transit.Listen(audio, city, depth);
        var stations = city.Orbit.Stations.All;
        for (int i = 0; i < stations.Count; i++)
            if (stations[i].Exists && PlanetDistricts.OrbitProgress > 0)
                audio.Loop(CityCue.Console, stations[i].Position, .16f * PlanetDistricts.OrbitProgress);
        if (depth <= .05f)
        {
            focus = null;
            selected = false;
            return;
        }

        audio.Loop(CityCue.Tunnel, camera.transform.position + camera.transform.forward, .09f * depth);
        if (Time.unscaledTime >= nextSample)
        {
            nextSample = Time.unscaledTime + .15f;
            FindRoom(audio, camera, city);
        }
        if (!focus || focus.HasCollapsed)
            return;

        var (cue, gain) = focus switch
        {
            { IsUnderConstruction: true } => (CityCue.Dig, .17f),
            Bunker bunker => (CityCue.Shelter, bunker.Beds.Count > 0 ? .18f : .14f),
            Vault => (CityCue.Secure, .19f),
            Generator when running => (CityCue.Diesel, .15f),
            _ => (CityCue.Console, .13f)
        };
        audio.Loop(cue, center, gain * depth * (selected ? 1 : .8f), priority: selected);
    }

    void FindRoom(CityAudio audio, Camera camera, PlanetDistricts city)
    {
        previous = focus;
        focus = null;
        score = 0;
        var frame = city.Planet.Frame;
        Consider(city.Network.Shelters, camera, frame);
        Consider(city.Vaults.All, camera, frame);
        Consider(city.Generators.All, camera, frame);
        bool chosen = focus && WorldTapSelector.IsSelected(focus.gameObject);
        if (focus is Generator generator)
        {
            bool powered = generator.CanSupply && city.Generators.Needed;
            if (generator == previous && running != powered)
                audio.At(powered ? CityCue.Ignition : CityCue.Shutdown, center, .14f, 3, CityLayer.Underground);
            running = powered;
        }
        if (focus is Vault { Standing: true } vault)
        {
            int stored = city.Gold.BarsIn(vault);
            if (previous == focus && stored > bars)
                audio.At(CityCue.Coins, center, .15f, 4, CityLayer.Underground);
            bars = stored;
        }
        selected = chosen;
    }

    void Consider(IReadOnlyList<BuriedBuilding> rooms, Camera camera, PlanetFrame frame)
    {
        for (int i = 0; i < rooms.Count; i++)
        {
            var room = rooms[i];
            if (!room || room.HasCollapsed)
                continue;
            var point = frame.ToWorld(new PlanetCoord(room.Arc, -BuriedBuilding.Depth));
            Vector3 screen = camera.WorldToViewportPoint(point);
            if (screen.z <= 0 || screen.x < 0 || screen.x > 1 || screen.y < 0 || screen.y > 1)
                continue;
            float weight = 1 - ((Vector2)screen - new Vector2(.5f, .5f)).sqrMagnitude;
            if (WorldTapSelector.IsSelected(room.gameObject))
                weight += 1;
            else if (room == previous)
                weight += .015f;
            if (weight <= score)
                continue;
            score = weight;
            focus = room;
            center = point;
        }
    }

    internal void Reset()
    {
        focus = previous = null;
        selected = false;
        transit.Reset();
    }
}
