using Military;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The plane of one pair of airports, for everything that can happen to it in the air.</summary>
internal sealed class Airliner : MonoBehaviour, IAircraft
{
    const float CrashChance = .25f;
    const float MonsterReach = 4f;

    PairRoute route;
    PlanetFrame frame;
    SmokeTrail smoke;

    internal static void Launch(PairRoute route, PlanetFrame frame)
    {
        var airliner = new GameObject("Airliner").AddComponent<Airliner>();
        airliner.route = route;
        airliner.frame = frame;
        airliner.smoke = SmokeTrail.Create(airliner.transform, frame);
    }

    public Vector2? InTheAir => route?.Underway;
    internal bool IsInTrouble => route != null && (route.Fall != null || route.Trouble != null && InTheAir != null);

    /// <summary>How long it still flies, or 0 on the ground.</summary>
    internal float SecondsLeft => InTheAir == null ? 0f : route.SecondsLeft;
    internal Vector2 PlaceIn(float seconds) => route.PlaceIn(seconds);

    public void Strike()
    {
        if (route.Trouble != null || Random.value < CrashChance)
            BringDown();
        else
            Damage();
    }

    internal void Damage()
    {
        if (InTheAir is not { } place)
            return;
        AudioManager.Active?.At(Cue.Impact, place, .2f);
        route.Damage();
    }

    public void BringDown()
    {
        if (InTheAir is not { } place)
            return;
        AudioManager.Active?.At(Cue.Impact, place, .3f);
        route.BringDown();
    }

    void OnEnable() => AirTraffic.Enter(this);
    void OnDisable() => AirTraffic.Leave(this);

    void Update()
    {
        if (route.IsOver)
        {
            Destroy(gameObject);
            return;
        }
        if (InTheAir is { } place && IsGrabbed(place))
            BringDown();
        if (route.Fall is { } fall)
            smoke.Emit(fall.Place, burns: true);
        else if (route.Trouble != null && route.Place is { } wing)
            smoke.Emit(wing, burns: false);
    }

    static bool IsGrabbed(Vector2 place)
    {
        foreach (var monster in Threats.Loose)
            if (Threats.IsLoose(monster) && Vector2.Distance(monster.transform.position, place) < MonsterReach)
                foreach (var body in monster.GetComponentsInChildren<Collider2D>())
                    if (body.OverlapPoint(place))
                        return true;
        return false;
    }
}
