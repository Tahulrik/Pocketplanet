using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Blocky smoke that stays behind an aircraft, drifts up and fades.</summary>
internal sealed class SmokeTrail : MonoBehaviour
{
    const int Order = 6;
    const int Most = 48;
    const float SecondsBetween = .05f;
    const float Lifetime = 1.6f;
    const float Rise = .35f;
    const float FlameShare = .3f;
    const float LitShare = .6f;
    static readonly Color Dark = new(.19f, .17f, .24f);
    static readonly Color Pale = new(.63f, .66f, .73f);
    static readonly Color Flame = new(.94f, .42f, .16f);
    static readonly Color Ember = new(1f, .84f, .36f);

    struct Puff
    {
        public Vector2 Place;
        public float Age;
        public float Size;
        public bool Burns;
    }

    readonly Puff[] puffs = new Puff[Most];
    PlanetFrame frame;
    EffectMesh mesh;
    float untilNext;
    int count;

    internal static SmokeTrail Create(Transform parent, PlanetFrame frame)
    {
        var trail = new GameObject("Smoke trail").AddComponent<SmokeTrail>();
        trail.transform.SetParent(parent, false);
        trail.frame = frame;
        trail.mesh = EffectMesh.Create(trail.transform, "Smoke", Order);
        return trail;
    }

    /// <summary>To be called every frame while it smokes.</summary>
    internal void Emit(Vector2 place, bool burns)
    {
        untilNext -= Time.deltaTime;
        if (untilNext > 0f || count == Most)
            return;
        untilNext = SecondsBetween;
        puffs[count++] = new Puff
        {
            Place = place + Random.insideUnitCircle * .06f,
            Size = Random.Range(.09f, .15f) * (burns ? 1.5f : 1f),
            Burns = burns
        };
    }

    void LateUpdate()
    {
        mesh.GetComponent<Renderer>().enabled = !PlanetDistricts.IsUnderground;
        for (int i = count - 1; i >= 0; i--)
        {
            puffs[i].Age += Time.deltaTime / Lifetime;
            if (puffs[i].Age >= 1f)
                puffs[i] = puffs[--count];
        }
        for (int i = 0; i < count; i++)
            Draw(puffs[i]);
        mesh.Present();
    }

    void Draw(Puff puff)
    {
        var up = (puff.Place - frame.Center).normalized;
        bool isFlame = puff.Burns && puff.Age < FlameShare;
        var shade = isFlame ? Flame : Color.Lerp(Dark, Pale, puff.Age);
        var light = isFlame ? Ember : Color.Lerp(shade, Pale, .35f);
        shade.a = light.a = 1f - puff.Age;
        float size = puff.Size * (1f + puff.Age);
        var centre = puff.Place + up * (Rise * puff.Age);
        Blocks.Square(mesh, centre, up, size, shade);
        Blocks.Square(mesh, centre + (up + Vector2.Perpendicular(up)) * (size * (1f - LitShare) / 2f), up, size * LitShare, light);
    }
}
