using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class PlanetDistricts : MonoBehaviour
{
    internal static PlanetDistricts Current { get; private set; }
    internal static float OrbitProgress => Current != null ? Mathf.InverseLerp(SkyHeight, SpaceHeight, Current.Below.Height) : 0;
    internal static float DepthProgress => Current != null ? Current.Below.Sunk : 0;
    internal static bool IsUnderground => DepthProgress > .5f;
    const float SkyHeight = 4;
    const float SpaceHeight = 7;
    const float DeepestView = -1.7f;
    const float ViewAboveOrbit = .5f;
    internal BuriedGround Ground { get; private set; }
    internal ShelterNetwork Network { get; private set; }
    internal VaultYard Vaults { get; private set; }
    internal GeneratorYard Generators { get; private set; }
    internal Building_Normal_Service_Bank Bank => GameHandler.Instance.Treasury.Bank;
    internal GoldPile Gold { get; private set; }
    internal EntranceRoutes Entrances { get; private set; }
    internal Evacuation Emergency { get; private set; }
    internal Transit Transit { get; private set; }
    internal Subway Subway => Transit?.Subway;
    internal OrbitFleet Orbit { get; private set; }
    internal IPlanet Planet { get; private set; }
    internal UndergroundView Below { get; private set; }

    DeadEndSigns deadEnds;

    void Start()
    {
        var host = PlanetHost.Active;
        if (host == null || GameHandler.Instance == null)
            return;
        Planet = host.Planet;
        if (Planet.Underground.Bands.Count == 0 || Planet.Air.Bands.Count == 0)
            return;
        Ground = new BuriedGround(Planet);
        Network = new ShelterNetwork(Planet, Ground);
        Vaults = new VaultYard(Ground);
        Generators = new GeneratorYard(Ground, Planet.Frame, PlanetUtilities.For(host));
        Gold = new GoldPile(GameHandler.Instance, Vaults);
        Entrances = new EntranceRoutes(Network, Planet.Underground.Track(0));
        deadEnds = new DeadEndSigns(Entrances);
        Emergency = new Evacuation(Network, Entrances, Planet.Frame);
        Transit = new Transit(Planet, Emergency);
        Orbit = new OrbitFleet(Planet);
        Below = gameObject.AddComponent<UndergroundView>();
        Below.Bind(this);
        GameHandler.Instance.CameraController.SetHeightLimits(DeepestView, Orbit.Altitude + ViewAboveOrbit);
        Current = this;
        foreach (var silo in FindObjectsByType<Building_PublicService_MissileSilo>())
            Orbit.Register(silo);
        MeteorHandler.MeteorFired += Warn;
        Building.FireStarted += WarnOfFire;
        EventHandler.BlockzillaSpawned += Monster;
    }

    void Warn(GameObject source) => Emergency.Alert(18);
    void WarnOfFire(GameObject source) => Emergency.AlertOfFire(18);
    void Monster() => Emergency.Alert(36);

    internal void Impact(Vector2 point, float radius, float damage)
    {
        var position = Planet.Frame.ToCoord(point);
        if (position.Height > radius + 1)
            return;
        Emergency.Alert(18);
        Shake(Network.Shelters, position.Arc, radius, damage);
        Shake(Vaults.All, position.Arc, radius, damage);
        Shake(Generators.All, position.Arc, radius, damage);
    }

    void Shake(IReadOnlyList<BuriedBuilding> rooms, float arc, float radius, float damage)
    {
        foreach (var room in rooms)
            if (Network.Distance(room.Arc, arc) < radius + BuriedBuilding.Width / 2)
                room.TakeDamage(damage);
    }

    internal BuriedBuilding Dig(BuriedBuilding kind, float arc) => kind switch
    {
        Vault => Vaults.Build(arc),
        Generator => Generators.Build(arc),
        _ => Network.Build(arc)
    };

    void Update()
    {
        if (Current != this)
            return;
        if (WorldObjects.BuildingsOnFire.Count > 0)
            Emergency.AlertOfFire(3);
        Entrances.Refresh();
        Emergency.Tick();
        Transit.Tick(Time.deltaTime);
        Orbit.Move(Time.deltaTime);
        Gold.Move(Time.deltaTime);
        Generators.Tick(Time.deltaTime);
    }

    internal void FaceStation() => CameraRig.Controller.FocusOn(Orbit.Stations.Shown.Position);

    void OnDestroy()
    {
        if (Current != this)
            return;
        Current = null;
        MeteorHandler.MeteorFired -= Warn;
        Building.FireStarted -= WarnOfFire;
        EventHandler.BlockzillaSpawned -= Monster;
        deadEnds.Dispose();
        Entrances.Dispose();
        Network.Dispose();
        Vaults.Dispose();
        Generators.Dispose();
        Orbit.Dispose();
    }
}
