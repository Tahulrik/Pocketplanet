using System.Collections.Generic;
using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

internal enum OrbitalEvent { SolarFlare, SpaceDebris }

internal sealed class OrbitalHazards
{
    const float CheckSeconds = 30f;
    const float Chance = .03f;
    const float ReportSeconds = 3f;

    readonly PlanetFrame frame;
    readonly OrbitFleet fleet;
    readonly IReadOnlyList<Satellite> satellites;
    OrbitalStrike strike;
    float untilCheck = CheckSeconds;
    float reportLeft;

    internal static bool IsOn { get; set; } = true;
    internal string Status { get; private set; }

    internal OrbitalHazards(PlanetFrame frame, OrbitFleet fleet, IReadOnlyList<Satellite> satellites)
    {
        this.frame = frame;
        this.fleet = fleet;
        this.satellites = satellites;
    }

    static bool Suspended => Saving.CitySaver.IsLoading || CityInterior.IsOpen || Time.timeScale == 0;

    internal void Tick(float seconds)
    {
        if (seconds <= 0)
            return;
        if (Suspended)
        {
            strike?.DriftWithSatellite(seconds);
            return;
        }
        if (strike != null)
        {
            strike.Advance(seconds);
            if (strike.Result != null)
            {
                Status = strike.Result;
                reportLeft = ReportSeconds;
            }
            if (strike.Finished)
            {
                strike.Dispose();
                strike = null;
            }
            return;
        }
        if (reportLeft > 0 && (reportLeft -= seconds) <= 0)
            Status = null;
        if (!IsOn || satellites.Count == 0 && !fleet.Stations.Any)
            return;
        untilCheck -= seconds;
        if (untilCheck > 0)
            return;
        untilCheck = CheckSeconds;
        if (Random.value < Chance)
            Summon(fleet.Stations.Any && Random.value < .5f ? OrbitalEvent.SolarFlare : OrbitalEvent.SpaceDebris);
    }

    internal string Summon(OrbitalEvent kind)
    {
        if (Suspended)
            return "Return to the planet first";
        if (strike != null)
            return "An orbital event is in progress";
        if (kind == OrbitalEvent.SolarFlare && !fleet.Stations.Any)
            return "Launch a station core first";
        if (satellites.Count == 0 && !fleet.Stations.Any)
            return "Launch a satellite or station first";

        bool aimAtSatellite = kind == OrbitalEvent.SpaceDebris && satellites.Count > 0;
        var target = aimAtSatellite ? SatelliteCrossing() : StationSite();
        strike = new OrbitalStrike(frame, fleet, kind, target, aimAtSatellite);
        EventJingles.Play(kind == OrbitalEvent.SolarFlare ? Jingle.Flare : Jingle.Debris);
        untilCheck = CheckSeconds;
        Status = kind == OrbitalEvent.SolarFlare ? "Solar flare" : "Space debris";
        return aimAtSatellite ? "Crossing a satellite’s path" : "Heading for a space station";
    }

    PlanetCoord SatelliteCrossing()
    {
        var satellite = satellites[Random.Range(0, satellites.Count)];
        var now = frame.ToCoord(satellite.Position);
        return new PlanetCoord(now.Arc + Satellite.Speed * OrbitalStrike.Approach, now.Height);
    }

    PlanetCoord StationSite()
    {
        var stations = fleet.Stations.All.Where(station => station.Exists).ToArray();
        return new PlanetCoord(stations[Random.Range(0, stations.Length)].Arc, SpaceStation.Altitude);
    }

    internal void Dispose() => strike?.Dispose();
}
