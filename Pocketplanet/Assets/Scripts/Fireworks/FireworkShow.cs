using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A series of fireworks over one place, which makes the people around it happy. In a bad one, strays set buildings on fire.</summary>
internal sealed class FireworkShow : MonoBehaviour
{
    internal const float Reach = 4f;
    internal const int Strays = 2;
    const int Rockets = 24;
    const int Order = 31;
    const float LaunchSpread = 1.5f;
    const float BurstSpread = 2.2f;
    const float RoofHeight = .5f;
    static readonly Vector2 BetweenRockets = new(.5f, 1.1f);
    static readonly Vector2 BurstHeight = new(1.9f, 3.3f);

    readonly List<Firework> inFlight = new();
    readonly List<Building> nearby = new();
    PlanetFrame frame;
    EffectMesh mesh;
    Renderer picture;
    float arc;
    bool goesWrong;
    bool wasEnjoyed;
    int launched;
    float untilLaunch;

    internal static FireworkShow Begin(PlanetFrame frame, float arc, bool goesWrong)
    {
        var show = new GameObject("Fireworks").AddComponent<FireworkShow>();
        show.frame = frame;
        show.arc = arc;
        show.goesWrong = goesWrong;
        show.mesh = EffectMesh.Create(show.transform, "Rockets", Order);
        show.picture = show.mesh.GetComponent<Renderer>();
        return show;
    }

    void Update()
    {
        if (CityInterior.IsOpen)
            return;
        untilLaunch -= Time.deltaTime;
        if (launched < Rockets && untilLaunch <= 0f)
        {
            untilLaunch = Random.Range(BetweenRockets.x, BetweenRockets.y);
            Launch();
        }
        if (launched == Rockets && inFlight.Count == 0)
        {
            Destroy(gameObject);
            return;
        }
        Draw();
    }

    void Draw()
    {
        picture.enabled = !PlanetDistricts.IsUnderground;
        foreach (var firework in inFlight)
        {
            firework.Advance(Time.deltaTime);
            firework.Draw(mesh);
        }
        inFlight.RemoveAll(firework => firework.IsOver);
        mesh.Present();
    }

    void Launch()
    {
        launched++;
        var start = Place(LaunchSpread, 0f);
        if (IsStray && Target() is { } building)
            inFlight.Add(Firework.Stray(start, RoofOf(building), frame.Outward(arc), () => Hit(building)));
        else
            inFlight.Add(Firework.Over(start, Place(BurstSpread, Random.Range(BurstHeight.x, BurstHeight.y)), frame.Outward(arc), Burst));
    }

    // Spread over the show, so that one fire follows the other.
    bool IsStray => goesWrong && launched % (Rockets / (Strays + 1)) == 0 && launched < Rockets;

    Vector2 Place(float spread, float height) => frame.ToWorld(new PlanetCoord(arc + Random.Range(-spread, spread), height));

    Vector2 RoofOf(Building building) => frame.ToWorld(new PlanetCoord(frame.ToCoord(building.transform.position).Arc, RoofHeight));

    Building Target()
    {
        nearby.Clear();
        foreach (var building in FindObjectsByType<Building>())
            if (building.Burns && !building.IsOnFire && !building.IsAbandoned && IsNear(building))
                nearby.Add(building);
        return nearby.Count == 0 ? null : nearby[Random.Range(0, nearby.Count)];
    }

    void Hit(Building building)
    {
        if (building == null)
            return;
        AudioManager.Active?.At(Cue.Impact, building.transform.position, .3f);
        building.StartFire();
    }

    void Burst(Vector2 place)
    {
        AudioManager.Active?.At(Cue.Impact, place, .14f, pitch: 1.7f);
        if (wasEnjoyed)
            return;
        wasEnjoyed = true;
        CheerUp();
    }

    void CheerUp()
    {
        foreach (var person in WorldObjects.People)
            if (person is Citizen_Civilian && person != null && person.mood != null
                && person.stats.CurrentStatus != Status.Incapacitated && IsNear(person))
                person.mood.Enjoy(BuffKind.Fireworks, "", HappinessRules.Fireworks);
    }

    bool IsNear(Component thing) =>
        ((Vector2)thing.transform.position - frame.ToWorld(new PlanetCoord(arc, 0f))).sqrMagnitude <= Reach * Reach;
}
