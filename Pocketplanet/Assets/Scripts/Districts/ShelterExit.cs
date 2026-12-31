using Buildings;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Brings people out of a bunker again. Whoever has no way out is home once the player looks away.</summary>
internal sealed class ShelterExit
{
    readonly EntranceRoutes entrances;
    readonly PlanetFrame frame;

    internal ShelterExit(EntranceRoutes entrances, PlanetFrame frame)
    {
        this.entrances = entrances;
        this.frame = frame;
    }

    /// <summary>Returns whether they left.</summary>
    internal bool TryLeave(SeekShelter stay, bool dangerOutside)
    {
        var wayOut = entrances.WayOut(stay.Shelter, stay.Entrance);
        if (wayOut == null)
            return TryVanish(stay);
        if (dangerOutside)
            return false;
        stay.LeaveAt(StreetAt(wayOut.Arc));
        return true;
    }

    Vector2 StreetAt(float arc) => frame.ToWorld(new PlanetCoord(arc, 0));

    bool TryVanish(SeekShelter stay)
    {
        var camera = Camera.main;
        if (camera == null || IsSeen(stay.Shelter, camera))
            return false;
        if (stay.Self.HomeBuilding is Building_Normal_Residence home && home != null)
            return TryGoHome(stay, home);
        if (Sight.IsVisible(StreetAt(stay.Shelter.Arc), camera))
            return false;
        stay.Release();
        return true;
    }

    bool IsSeen(Bunker bunker, Camera camera)
    {
        for (int side = -1; side <= 1; side++)
            if (Sight.IsVisible(frame.ToWorld(new PlanetCoord(bunker.Arc + side * Bunker.Width / 2, -Bunker.Depth)), camera))
                return true;
        return false;
    }

    static bool TryGoHome(SeekShelter stay, Building_Normal_Residence home)
    {
        if (!home.IsOperational || home.IsOnFire)
            return false;
        var person = stay.Self;
        stay.LeaveAt(home.transform.position);
        person.CurrentAction = new HomeVisit((Citizens.Citizen_Civilian)person, home);
        person.CurrentAction.ExecuteAction();
        return true;
    }
}
