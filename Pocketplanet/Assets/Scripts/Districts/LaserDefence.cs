using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The lasers of the space stations. They take a meteor before the silos do, so that missiles are saved.</summary>
internal sealed class LaserDefence
{
    const float Range = 14f;
    /// <summary>A meteor has to be in sight at least until it is this low.</summary>
    const float LowestShot = 5f;

    readonly PlanetFrame frame;
    readonly SpaceStations stations;
    readonly List<Falling> falling = new();
    readonly List<LaserBeam> beams = new();

    internal LaserDefence(PlanetFrame frame, SpaceStations stations)
    {
        this.frame = frame;
        this.stations = stations;
        MeteorHandler.MeteorFired += Notice;
    }

    void Notice(GameObject meteor) => falling.Add(new Falling(meteor.GetComponent<MeteorImpact>()));

    /// <summary>Whether a charged laser will burn this meteor.</summary>
    internal bool Answers(MeteorImpact meteor)
    {
        foreach (var station in stations.All)
            if (station.Works && station.Modules.Claims(meteor))
                return true;
        foreach (var station in stations.All)
            if (station.Works && WillSee(station.Position, meteor.transform.position) && station.Modules.TryClaim(meteor))
                return true;
        return false;
    }

    internal void Tick(float seconds)
    {
        for (int i = beams.Count - 1; i >= 0; i--)
            if (!beams[i].Fade(seconds))
                beams.RemoveAt(i);
        falling.RemoveAll(one => one.IsOver);
        foreach (var one in falling)
            Follow(one);
        if (falling.Count > 0)
            foreach (var station in stations.All)
                if (station.Works)
                    Shoot(station);
    }

    // When the laser is lost before it has fired, the silos get their turn.
    void Follow(Falling one)
    {
        if (MissileBehaviour.IsChased(one.Meteor))
            return;
        bool wasOurs = one.IsOurs;
        one.IsOurs = Answers(one.Meteor);
        if (wasOurs && !one.IsOurs)
            MissileDefence.Answer(one.Meteor);
    }

    void Shoot(SpaceStation station)
    {
        for (int dock = 0; dock < StationPlan.Places; dock++)
        {
            if (station.Modules.LaserAt(dock) is not { IsReady: true, Target: { } target } laser || target == null || target.isDestroyed)
                continue;
            var muzzle = station.DockPoint(dock);
            if (!Sees(muzzle, target.transform.position))
                continue;
            Fire(laser, muzzle, target.transform.position);
            target.ShootDown();
        }
    }

    internal bool BurnDebris(Vector2 point)
    {
        for (int i = 0; i < stations.All.Count; i++)
        {
            var station = stations.All[i];
            if (!station.Works)
                continue;
            for (int dock = 1; dock < StationPlan.Places; dock++)
            {
                if (station.Modules.LaserAt(dock) is not { IsFree: true } laser)
                    continue;
                var muzzle = station.DockPoint(dock);
                if (!Sees(muzzle, point))
                    continue;
                Fire(laser, muzzle, point);
                return true;
            }
        }
        return false;
    }

    void Fire(StationLaser laser, Vector2 muzzle, Vector2 point)
    {
        beams.Add(new LaserBeam(muzzle, point));
        AudioManager.Active?.At(Cue.Launch, muzzle, .3f);
        laser.Discharge();
    }

    bool WillSee(Vector2 place, Vector2 meteor)
    {
        var fromCentre = meteor - frame.Center;
        float height = Mathf.Min(fromCentre.magnitude, frame.Radius + LowestShot);
        return Sees(place, frame.Center + fromCentre.normalized * height);
    }

    bool Sees(Vector2 place, Vector2 meteor)
    {
        var way = meteor - place;
        if (way.sqrMagnitude > Range * Range)
            return false;
        float share = Mathf.Clamp01(Vector2.Dot(frame.Center - place, way) / Mathf.Max(way.sqrMagnitude, 1e-6f));
        return (place + way * share - frame.Center).magnitude >= frame.Radius;
    }

    internal void Dispose()
    {
        MeteorHandler.MeteorFired -= Notice;
        foreach (var beam in beams)
            beam.Remove();
        beams.Clear();
    }

    sealed class Falling
    {
        internal Falling(MeteorImpact meteor) => Meteor = meteor;

        internal MeteorImpact Meteor { get; }
        internal bool IsOurs { get; set; }
        internal bool IsOver => Meteor == null || Meteor.isDestroyed;
    }
}
