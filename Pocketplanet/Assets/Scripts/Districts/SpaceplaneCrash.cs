using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class SpaceplaneCrash
{
    readonly PlanetFrame frame;
    readonly SpaceplaneModel plane;
    readonly List<SpaceTrip> passengers;
    readonly CrashDive dive;
    readonly SmokeTrail smoke;

    internal bool Landed { get; private set; }

    internal SpaceplaneCrash(PlanetFrame frame, SpaceplaneModel plane, List<SpaceTrip> passengers, float glide)
    {
        this.frame = frame;
        this.plane = plane;
        this.passengers = passengers;
        dive = new CrashDive(frame, plane.Centre, glide);
        smoke = SmokeTrail.Create(null, frame);
    }

    internal void Fall(float seconds)
    {
        dive.Tick(seconds);
        plane.Plunge(dive, seconds);
        smoke.Emit(dive.Place, burns: true);
        if (!dive.HasLanded)
            return;

        // Finish the trip before the blast, which can destroy the passengers' own silo.
        Landed = true;
        var survivors = new List<CitizenBehaviour>(passengers.Count);
        foreach (var passenger in passengers)
        {
            if (passenger.Exists)
                survivors.Add(passenger.Self);
            passenger.End(0);
        }
        passengers.Clear();
        CrashLanding.Scatter(survivors, frame, dive.Coord.Arc);
        plane.Remove();
        Object.Destroy(smoke.gameObject, 2f);
        CrashSite.Burn(dive.Place);
    }

    internal void Dispose()
    {
        plane.Remove();
        if (smoke != null)
            Object.Destroy(smoke.gameObject);
    }
}
