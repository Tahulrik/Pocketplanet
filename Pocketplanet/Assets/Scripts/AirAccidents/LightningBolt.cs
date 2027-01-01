using PocketPlanet.Planet;
using UnityEngine;

/// <summary>One bolt of upright steps that flickers and is gone.</summary>
internal sealed class LightningBolt : MonoBehaviour
{
    const int Order = 31;
    const float Lifetime = .4f;
    const float StepLength = .28f;
    const float Sway = .22f;
    const float Thickness = .09f;
    static readonly Color Core = new(1f, .98f, .8f);
    static readonly Color Glow = new(.42f, .5f, .86f);

    Vector2[] points;
    Vector2 up;
    EffectMesh mesh;
    float age;

    internal static void Show(Vector2 from, Vector2 to, Vector2 up)
    {
        var bolt = new GameObject("Lightning").AddComponent<LightningBolt>();
        bolt.mesh = EffectMesh.Create(bolt.transform, "Bolt", Order);
        bolt.points = Jagged(from, to);
        bolt.up = up;
    }

    static Vector2[] Jagged(Vector2 from, Vector2 to)
    {
        var points = new Vector2[Mathf.Max(3, Mathf.CeilToInt(Vector2.Distance(from, to) / StepLength) + 1)];
        var aside = Vector2.Perpendicular((to - from).normalized);
        for (int i = 0; i < points.Length; i++)
        {
            bool isEnd = i == 0 || i == points.Length - 1;
            points[i] = Vector2.Lerp(from, to, (float)i / (points.Length - 1)) + (isEnd ? Vector2.zero : aside * Random.Range(-Sway, Sway));
        }
        return points;
    }

    void Update()
    {
        age += Time.deltaTime / Lifetime;
        if (age >= 1f)
        {
            Destroy(gameObject);
            return;
        }
        // Twice: a bright stroke, a dark moment, and a weaker one.
        float strength = age < .35f ? 1f : age < .5f ? 0f : 1f - age;
        mesh.GetComponent<Renderer>().enabled = !PlanetDistricts.IsUnderground;
        Draw(Glow, Thickness * 2.2f, strength);
        Draw(Core, Thickness, strength);
        mesh.Present();
    }

    void Draw(Color color, float width, float strength)
    {
        color.a *= strength;
        for (int i = 1; i < points.Length; i++)
        {
            var drop = Vector2.Dot(points[i] - points[i - 1], up) * up;
            var corner = points[i - 1] + drop;
            Blocks.Box(mesh, points[i - 1] + drop / 2f, up, width, drop.magnitude + width, color);
            Blocks.Box(mesh, (corner + points[i]) / 2f, up, Vector2.Distance(corner, points[i]) + width, width, color);
        }
    }
}
