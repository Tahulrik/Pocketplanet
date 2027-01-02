using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Now and then a thunderstorm gathers over the city, or a flock of birds gets in the way of a plane.</summary>
internal sealed class AirAccidents : MonoBehaviour
{
    const float CheckSeconds = 30f;
    const float StormChance = .06f;
    const float BirdChance = .1f;

    /// <summary>Tests switch it off, so that nothing happens in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    readonly List<Airliner> inFlight = new();
    CloudSky clouds;
    Thunderstorm storm;
    float untilCheck = CheckSeconds;
    bool birdsAreWaiting;

    static PlanetFrame Frame => PlanetHost.Active.Planet.Frame;

    void Update()
    {
        if (Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        if (birdsAreWaiting)
            birdsAreWaiting = !TrySendBirds();
        if (!IsOn)
            return;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += CheckSeconds;
        if (storm == null && Random.value < StormChance && AnyBuilding() is { } building)
            Gather(Frame.ToCoord(building.transform.position).Arc);
        birdsAreWaiting |= Random.value < BirdChance;
    }

    /// <summary>For the events menu: a thunderstorm where the camera looks.</summary>
    internal void SummonStorm()
    {
        if (storm == null)
            Gather(Frame.ToCoord(Frame.Center + (Vector2)Camera.main.transform.up).Arc);
    }

    /// <summary>For the events menu: the flock waits for the next plane in the air.</summary>
    internal void SummonBirds() => birdsAreWaiting = true;

    void Gather(float arc)
    {
        if (clouds == null)
            clouds = FindAnyObjectByType<CloudSky>();
        if (clouds != null)
        {
            storm = Thunderstorm.Gather(clouds, Frame, arc);
            if (storm != null)
                EventJingles.Play(Jingle.Storm);
        }
    }

    static Building AnyBuilding()
    {
        var buildings = FindObjectsByType<Building>();
        return buildings.Length == 0 ? null : buildings[Random.Range(0, buildings.Length)];
    }

    bool TrySendBirds()
    {
        inFlight.Clear();
        foreach (var plane in AirTraffic.Airliners)
            if (plane.SecondsLeft >= BirdStrike.ShortestFlight)
                inFlight.Add(plane);
        if (inFlight.Count == 0 || BirdStrike.Send(inFlight[Random.Range(0, inFlight.Count)], Frame) == null)
            return false;
        EventJingles.Play(Jingle.Birds);
        return true;
    }
}
