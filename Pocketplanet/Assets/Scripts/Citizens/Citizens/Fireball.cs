using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A lump of fire that Blockzilla spits in an arc and that bursts where it lands.</summary>
internal sealed class Fireball : MonoBehaviour
{
    const float FlightSeconds = .6f;
    const float BurstSeconds = .4f;
    const float ArcHeight = .55f;
    const float Size = .26f;
    const float BlastReach = .7f;
    const int TailPieces = 9;
    const float TailSeconds = .22f;
    static readonly Color Red = new Color32(232, 62, 40, 255);
    static readonly Color Orange = new Color32(255, 146, 48, 255);
    static readonly Color Yellow = new Color32(255, 233, 138, 255);

    EffectMesh mesh;
    Vector2 mouth;
    float age;
    bool landed;

    /// <summary>The distance is along the ground, positive to the right of the thrower.</summary>
    public static void Spit(Vector3 mouth, Transform thrower, float distance)
    {
        var centre = LegacyPlanetApi.PlanetObject.transform.position;
        float turn = -distance / Vector3.Distance(thrower.position, centre) * Mathf.Rad2Deg;
        var spin = Quaternion.AngleAxis(turn, Vector3.forward);
        var ball = new GameObject("Fireball").AddComponent<Fireball>();
        ball.transform.SetPositionAndRotation(centre + spin * (thrower.position - centre), spin * thrower.rotation);
        ball.mouth = ball.transform.InverseTransformPoint(mouth);
        ball.mesh = EffectMesh.Create(ball.transform, "Fire", 6);
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age < FlightSeconds)
            Fly();
        else if (age < FlightSeconds + BurstSeconds)
            Burst((age - FlightSeconds) / BurstSeconds);
        else
            Destroy(gameObject);
        mesh.Present();
    }

    void Fly()
    {
        for (int i = TailPieces; i > 0; i--)
        {
            float earlier = age - TailSeconds * i / TailPieces;
            if (earlier < 0f)
                continue;
            float size = Size * (1f - i / (TailPieces + 1f));
            mesh.Block(At(earlier), size, size, i % 2 == 0 ? Red : Orange);
        }
        var place = At(age);
        mesh.Block(place, Size, Size, Red);
        mesh.Block(place, Size * .72f, Size * .72f, Orange);
        mesh.Block(place, Size * .4f, Size * .4f, Yellow);
    }

    Vector2 At(float time)
    {
        float t = time / FlightSeconds;
        return Vector2.Lerp(mouth, Vector2.zero, t) + Vector2.up * (4f * ArcHeight * t * (1f - t));
    }

    void Burst(float t)
    {
        if (!landed)
            Land();
        float left = 1f - t;
        for (int i = 0; i < 11; i++)
        {
            float angle = Mathf.PI * i / 10f;
            var place = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 1.15f) * (.2f + .5f * t);
            float size = .24f * left * (1f + .3f * (i % 2));
            mesh.Block(place, size, size, i % 2 == 0 ? Red : Orange);
        }
        mesh.Block(Vector2.up * .12f, .6f * left, .5f * left, Orange);
        mesh.Block(Vector2.up * .12f, .34f * left, .3f * left, Yellow);
    }

    void Land()
    {
        landed = true;
        KnockDown.Around(transform.position, BlastReach);
        AreaHit.OnBuildings(transform.position, BlastReach, BlockzillaRules.Fireball, ignites: true);
        AudioManager.Active?.At(Cue.Impact, transform.position, .2f);
    }
}
