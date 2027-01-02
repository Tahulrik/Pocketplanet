using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class OutdoorAudio
{
    Wildlife wildlife;
    Factory factory;
    float nextSample;
    float nextBird;
    int start;
    float rain;
    Vector3 shower;
    bool wet;

    internal void Rain(Vector3 point, float intensity, Camera camera)
    {
        float strength = LocalAmbience.Proximity(camera, point, out _) * intensity;
        if (strength <= rain)
            return;
        shower = point;
        rain = strength;
    }

    internal void Listen(CityAudio audio, Camera camera, PlanetDistricts city)
    {
        if (Time.unscaledTime >= nextSample)
        {
            nextSample = Time.unscaledTime + .25f;
            factory = NearbyFactory(camera);
            if (Time.time >= nextBird)
                Birds(audio, city.Planet.Frame, camera);
            float arc = city.Planet.Frame.ToCoord(camera.transform.position).Arc;
            if (Wind.Gust(arc, Time.time) > .94f)
                audio.At(CityCue.Gust, city.Planet.Frame.ToWorld(new PlanetCoord(arc, 0)), .085f, 17);
        }
        if (factory)
            audio.Track(CityCue.Conveyor, factory.transform.position, .105f);
        if (rain > .04f)
            audio.Track(CityCue.Shower, shower, .16f * rain);
        else if (wet)
            audio.At(CityCue.Drips, shower, .10f, 8);
        wet = rain > .04f;
    }

    internal void EndFrame(bool audible)
    {
        rain = 0;
        if (!audible)
            wet = false;
    }

    static Factory NearbyFactory(Camera camera)
    {
        var all = Factory.ActiveFactories;
        float best = 0;
        Factory found = null;
        for (int i = 0; i < all.Count; i++)
        {
            var item = all[i];
            if (!item)
                continue;
            float near = LocalAmbience.Proximity(camera, item.transform.position, out _);
            if (near <= best || !item.Running)
                continue;
            found = item;
            best = near;
        }
        return found;
    }

    void Birds(CityAudio audio, PlanetFrame frame, Camera camera)
    {
        nextBird = Time.time + 1;
        if (!wildlife)
            wildlife = Object.FindAnyObjectByType<Wildlife>();
        if (!wildlife || !wildlife.isActiveAndEnabled || wildlife.Flock == null)
            return;
        var flock = wildlife.Flock.Critters;
        for (int i = 0; i < flock.Count; i++)
        {
            int index = (i + start) % flock.Count;
            var animal = flock[index];
            CityCue? call = animal.Kind.Name switch
            {
                "Drake" or "Duck family" => CityCue.Quack,
                "Gull" => CityCue.Gull,
                "Bluebird" or "Robin" => CityCue.Chirp,
                "Penguin" => CityCue.Penguin,
                _ => null
            };
            if (call == null || animal.Visibility < .6f)
                continue;
            var position = frame.ToWorld(new PlanetCoord(animal.Arc, animal.Height));
            if (LocalAmbience.Proximity(camera, position, out _) < .5f)
                continue;
            audio.At(call.Value, position, .105f, 12);
            start = index + 1;
            nextBird = Time.time + 6 + index % 4;
            return;
        }
    }
}
