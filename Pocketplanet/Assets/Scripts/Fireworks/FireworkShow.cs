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
    const int Rockets = 30;
    const int Finale = 9;
    const int BehindTheHouses = -10;
    const int InFront = 31;
    const float LaunchSpread = 1.5f;
    const float BurstSpread = 2.6f;
    const float RoofHeight = .5f;
    static readonly Vector2 BetweenRockets = new(.45f, 1.1f);
    static readonly Vector2 InTheFinale = new(.1f, .25f);
    static readonly Vector2 BurstHeight = new(2.3f, 3.9f);

    readonly List<Firework> inFlight = new();
    readonly List<Building> nearby = new();
    PlanetFrame frame;
    EffectMesh tails;
    EffectMesh bursts;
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
        show.tails = EffectMesh.Create(show.transform, "Rockets", BehindTheHouses);
        show.bursts = EffectMesh.Create(show.transform, "Bursts", InFront);
        return show;
    }

    void Update()
    {
        if (CityInterior.IsOpen)
            return;
        untilLaunch -= Time.deltaTime;
        if (launched < Rockets && untilLaunch <= 0f)
        {
            Launch();
            var pause = launched >= Rockets - Finale ? InTheFinale : BetweenRockets;
            untilLaunch = Random.Range(pause.x, pause.y);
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
        tails.gameObject.SetActive(!PlanetDistricts.IsUnderground);
        bursts.gameObject.SetActive(!PlanetDistricts.IsUnderground);
        foreach (var firework in inFlight)
        {
            firework.Advance(Time.deltaTime);
            firework.Draw(tails, bursts);
        }
        inFlight.RemoveAll(firework => firework.IsOver);
        tails.Present();
        bursts.Present();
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
