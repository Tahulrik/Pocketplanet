using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The one layer below land that bunkers, vaults and tunnels share.</summary>
internal sealed class BuriedGround
{
    readonly IPlanet planet;
    readonly OccupancyTrack track;

    internal BuriedGround(IPlanet planet)
    {
        this.planet = planet;
        track = planet.Underground.Track(0);
    }

    internal bool Vacant(float arc)
    {
        var range = RangeAt(arc);
        if (!track.IsFree(range))
            return false;
        foreach (var sample in planet.Surface.Profile.SamplesIn(range))
            if (sample.Terrain != TerrainKind.Land)
                return false;
        return true;
    }

    internal T Dig<T>(string name, float arc) where T : BuriedBuilding
    {
        if (!Vacant(arc))
            return null;
        var room = new GameObject(name).AddComponent<T>();
        room.transform.position = planet.Frame.ToWorld(new PlanetCoord(arc, 0));
        room.Initialize(arc);
        if (track.TryAdd(room, RangeAt(arc)))
            return room;
        Object.Destroy(room.gameObject);
        return null;
    }

    internal void Fill(BuriedBuilding room)
    {
        track.Remove(room);
        if (room != null)
            Object.Destroy(room.gameObject);
    }

    ArcRange RangeAt(float arc) => ArcRange.Centered(arc, BuriedBuilding.Width, planet.Frame.Circumference);
}
