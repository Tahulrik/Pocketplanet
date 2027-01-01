using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Uncovers the underground as the camera sinks below the street, or while something for down there is held.</summary>
[DefaultExecutionOrder(200)]
internal sealed class UndergroundView : MonoBehaviour
{
    const float StreetHeight = -.05f;
    const float FullDepth = -.35f;
    const float RevealSpeed = 4;
    const float Soil = -.065f;
    const float TapMargin = .08f;

    PlanetDistricts city;
    UndergroundMap map;
    WorldTapSelector selector;
    float reveal;

    /// <summary>The camera's height above the street, 0 when it looks at the whole planet.</summary>
    internal float Height { get; private set; }
    /// <summary>How far the camera has sunk into the ground, from 0 to 1.</summary>
    internal float Sunk { get; private set; }

    internal void Bind(PlanetDistricts owner)
    {
        city = owner;
        map = new UndergroundMap(transform, owner);
    }

    void LateUpdate()
    {
        var rig = CameraRig.Controller;
        var camera = Camera.main;
        if (map == null || rig == null || camera == null)
            return;
        // Zooming in starts at the planet's centre, which is no dive into the ground. Neither is a pull that has not broken through.
        float height = Mathf.Max(city.Planet.Frame.ToCoord(camera.transform.position).Height - rig.SurfaceGive, Mathf.Min(rig.PannedHeight, 0));
        float step = RevealSpeed * Time.unscaledDeltaTime;
        Height = rig.IsZoomedIn ? height : 0;
        Sunk = Mathf.MoveTowards(Sunk, Mathf.InverseLerp(StreetHeight, FullDepth, Height), step);
        var held = ObjectSpawner.Active;
        reveal = Mathf.MoveTowards(reveal, held != null && BelongsBelow(held.prefab) ? 1 : 0, step);
        map.Fade(Mathf.Max(Sunk, reveal));
        if (!map.Visible)
            return;
        selector ??= FindAnyObjectByType<WorldTapSelector>();
        map.Draw(selector != null ? selector.Selection.Current : null, held, height - Reach(camera) < -SubwayMap.Top);
    }

    static float Reach(Camera camera) => camera.orthographicSize * Mathf.Max(1, camera.aspect);

    static bool BelongsBelow(GameObject prefab) =>
        prefab.TryGetComponent<BuriedBuilding>(out _) || prefab.TryGetComponent<BunkerEntrance>(out _) || prefab.TryGetComponent<IDeepFoundation>(out _);

    internal bool Covers(Vector2 point) => map != null && map.Opacity > .5f && city.Planet.Frame.ToCoord(point).Height < Soil;

    internal GameObject Pick(Vector2 point)
    {
        var place = city.Planet.Frame.ToCoord(point);
        if (place.Height < -SubwayMap.Top)
        {
            var train = Train.At(place, city.Subway, city.Planet.Frame);
            return train != null ? train.gameObject : null;
        }
        foreach (var bunker in city.Network.Shelters)
            if (place.Height > bunker.Foot.Height - TapMargin && city.Network.Distance(bunker.Arc, place.Arc) < Bunker.Width / 2)
            {
                var person = map.Hit(bunker, Camera.main.WorldToScreenPoint(point), Camera.main);
                return person != null && person.Self != null ? person.Self.gameObject : bunker.gameObject;
            }
        var room = RoomAt(place, city.Vaults.All) ?? RoomAt(place, city.Generators.All);
        if (room != null)
            return room.gameObject;
        foreach (var tunnel in city.Network.Tunnels)
            if (tunnel.Passage.Gap.Contains(place.Arc) && Mathf.Abs(place.Height + Tunnel.Depth) < Tunnel.Height / 2 + TapMargin)
                return tunnel.gameObject;
        return null;
    }

    BuriedBuilding RoomAt(PlanetCoord place, IReadOnlyList<BuriedBuilding> rooms)
    {
        foreach (var room in rooms)
            if (place.Height > room.Foot.Height - TapMargin && city.Network.Distance(room.Arc, place.Arc) < BuriedBuilding.Width / 2)
                return room;
        return null;
    }

    void OnDestroy() => map?.Dispose();
}
