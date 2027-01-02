using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Lightning that gathers in Blockzilla's mouth and then tears out in a long, forked beam.</summary>
internal sealed class BlockzillaBreath : MonoBehaviour
{
    const float ChargeSeconds = .4f;
    const float BeamSeconds = .8f;
    public const float Reach = 2.7f;
    const float Drop = .2f;
    const float FlickersPerSecond = 24f;
    const int Joints = 14;
    const int Bolts = 4;
    static readonly Color Glow = new(.17f, .37f, 1f, .32f);
    static readonly Color Blue = new Color32(49, 201, 255, 255);
    static readonly Color White = new Color32(228, 255, 253, 255);

    EffectMesh mesh;
    float age;
    bool firing;

    public static void Charge(Transform mouth) => On(mouth).Begin(false);

    public static void Fire(Transform mouth) => On(mouth).Begin(true);

    static BlockzillaBreath On(Transform mouth)
    {
        if (mouth.TryGetComponent(out BlockzillaBreath breath))
            return breath;
        breath = mouth.gameObject.AddComponent<BlockzillaBreath>();
        breath.mesh = EffectMesh.Create(mouth, "Breath", 5);
        return breath;
    }

    void Begin(bool fire)
    {
        firing = fire;
        age = 0;
        enabled = true;
    }

    void Update()
    {
        age += Time.deltaTime;
        float t = age / (firing ? BeamSeconds : ChargeSeconds);
        if (t >= 1f)
            enabled = false;
        else if (firing)
            Beam(t);
        else
            Gather(t);
        mesh.Present();
    }

    void OnDisable() => mesh.Present();

    void Gather(float t)
    {
        for (int i = 0; i < 14; i++)
        {
            float pull = Mathf.Repeat(t * 1.6f + i * .37f, 1f);
            var direction = Direction(i * 2.4f);
            mesh.Block(direction * (.55f * (1f - pull)), .05f, .05f, Color.Lerp(Blue, White, pull));
        }
        Orb(Vector2.zero, .34f * t);
    }

    void Beam(float t)
    {
        float length = Reach * Mathf.Clamp01(t / .18f);
        float strength = Mathf.Clamp01((1f - t) / .25f);
        int flicker = (int)(age * FlickersPerSecond);

        Core(length, .42f * strength, Glow);
        Core(length, .24f * strength, Blue);
        Core(length, .11f * strength, White);
        for (int i = 0; i < Bolts; i++)
            Bolt(i, flicker, length, strength);
        Orb(Vector2.zero, .32f * strength);
        Burst(Along(length), flicker, strength);
    }

    void Core(float length, float thickness, Color color)
    {
        for (int i = 0; i < Joints; i++)
        {
            float from = length * i / Joints;
            float to = length * (i + 1) / Joints;
            var wide = Vector2.up * (thickness * Widening(from));
            var wider = Vector2.up * (thickness * Widening(to));
            mesh.Quad(Along(from) - wide, Along(to) - wider, Along(to) + wider, Along(from) + wide, color);
        }
    }

    static float Widening(float distance) => .55f + .75f * distance / Reach;

    void Bolt(int index, int flicker, float length, float strength)
    {
        var from = Vector2.zero;
        for (int i = 1; i <= Joints; i++)
        {
            float distance = length * i / Joints;
            float stray = Noise(index * 31 + i * 7 + flicker * 13) * (.18f + .34f * distance / Reach);
            var to = Along(distance) + Vector2.up * stray;
            Spark(from, to, .035f * strength, Blue);
            Spark(from, to, .015f * strength, White);
            if ((i + index + flicker) % 5 == 0)
                Spark(to, to + new Vector2(-.16f, stray * 1.1f), .018f * strength, White);
            from = to;
        }
    }

    void Spark(Vector2 from, Vector2 to, float thickness, Color color)
    {
        var side = Vector2.Perpendicular((to - from).normalized) * thickness;
        mesh.Quad(from - side, to - side, to + side, from + side, color);
    }

    void Burst(Vector2 place, int flicker, float strength)
    {
        Orb(place, .44f * strength);
        for (int i = 0; i < 9; i++)
        {
            var direction = Direction(i * .7f + flicker * 1.9f);
            Spark(place, place + direction * (.5f * strength * (1f + .4f * Noise(i + flicker))), .022f * strength, i % 2 == 0 ? White : Blue);
        }
    }

    void Orb(Vector2 place, float size)
    {
        mesh.Block(place, size * 1.7f, size * 1.7f, Glow);
        mesh.Block(place, size * 1.15f, size * 1.15f, Blue);
        mesh.Block(place, size * .65f, size * .65f, White);
    }

    static Vector2 Along(float distance) => new(-distance, -Drop * distance / Reach);

    static Vector2 Direction(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));

    static float Noise(int seed) => Mathf.Repeat(Mathf.Sin(seed * 12.9898f) * 43758.5453f, 2f) - 1f;
}
