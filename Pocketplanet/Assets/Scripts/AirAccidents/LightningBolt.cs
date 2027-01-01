using PocketPlanet.Planet;
using UnityEngine;

/// <summary>One jagged bolt that flickers and is gone.</summary>
internal sealed class LightningBolt : MonoBehaviour
{
    const int Order = 31;
    const float Lifetime = .4f;
    const float StepLength = .28f;
    const float Sway = .22f;
    const float Thickness = .09f;
    static readonly Color Core = new(1f, .98f, .8f);
    static readonly Color Glow = new(.62f, .7f, 1f, .45f);

    Vector2[] points;
    EffectMesh mesh;
    float age;

    internal static void Show(Vector2 from, Vector2 to)
    {
        var bolt = new GameObject("Lightning").AddComponent<LightningBolt>();
        bolt.mesh = EffectMesh.Create(bolt.transform, "Bolt", Order);
        bolt.points = Jagged(from, to);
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
        Draw(Glow, Thickness * 3f, strength);
        Draw(Core, Thickness, strength);
        mesh.Present();
    }

    void Draw(Color color, float width, float strength)
    {
        color.a *= strength;
        for (int i = 1; i < points.Length; i++)
        {
            var side = Vector2.Perpendicular((points[i] - points[i - 1]).normalized) * (width / 2f);
            mesh.Quad(points[i - 1] - side, points[i - 1] + side, points[i] + side, points[i] - side, color);
        }
    }
}
