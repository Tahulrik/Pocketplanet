using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A dark cloud that throws lightning at aircraft near it, and otherwise at the ground.</summary>
internal sealed class Thunderstorm : MonoBehaviour
{
    internal const float Seconds = 40f;
    const float FadeSeconds = 5f;
    const float BesideTheCloud = 2f;
    const float FireChance = .25f;
    const float RoofHeight = .8f;
    const float BoltWidth = .1f;
    static readonly Vector2 BetweenBolts = new(3f, 6f);

    PlanetFrame frame;
    CloudFormation cloud;
    float untilBolt = FadeSeconds;
    float age;

    internal static Thunderstorm Gather(CloudSky sky, PlanetFrame frame, float arc)
    {
        if (sky.GatherStorm(arc, Seconds) is not { } cloud)
            return null;
        var storm = cloud.gameObject.AddComponent<Thunderstorm>();
        storm.frame = frame;
        storm.cloud = cloud;
        return storm;
    }

    void Update()
    {
        age += Time.deltaTime;
        if (CityInterior.IsOpen)
            return;
        untilBolt -= Time.deltaTime;
        if (untilBolt > 0f || age > Seconds - FadeSeconds)
            return;
        untilBolt = Random.Range(BetweenBolts.x, BetweenBolts.y);
        ThrowBolt();
    }

    void ThrowBolt()
    {
        if (AirTraffic.Near(frame, cloud.Arc, cloud.Width / 2f + BesideTheCloud) is { InTheAir: { } place } aircraft)
        {
            Flash(frame.ToCoord(place).Arc, place);
            aircraft.Strike();
            return;
        }
        float arc = cloud.Arc + Random.Range(-.5f, .5f) * cloud.Width;
        var building = BuildingAt(arc);
        Flash(arc, frame.ToWorld(new PlanetCoord(arc, building != null ? RoofHeight : 0f)));
        if (building != null && Random.value < FireChance)
            building.StartFire();
    }

    void Flash(float above, Vector2 target)
    {
        float aside = Mathf.Clamp(ArcRange.SignedDelta(cloud.Arc, above, frame.Circumference), -cloud.Width / 2.5f, cloud.Width / 2.5f);
        LightningBolt.Show(frame.ToWorld(new PlanetCoord(cloud.Arc + aside, cloud.Height)), target, frame.Outward(cloud.Arc));
        AudioManager.Active?.At(Cue.Impact, target, .35f);
    }

    Building BuildingAt(float arc)
    {
        var middle = frame.ToWorld(new PlanetCoord(arc, RoofHeight / 2f));
        foreach (var hit in Physics2D.OverlapBoxAll(middle, new Vector2(BoltWidth, RoofHeight), frame.UprightRotation(arc).eulerAngles.z))
            if (hit.GetComponentInParent<Building>() is { } building)
                return building;
        return null;
    }
}
