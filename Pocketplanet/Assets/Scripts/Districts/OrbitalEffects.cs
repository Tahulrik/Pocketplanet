using PocketPlanet.Planet;
using UnityEngine;

internal sealed class OrbitalEffects
{
    static readonly Color Ember = new(1f, .29f, .13f);
    static readonly Color Gold = new(1f, .7f, .15f);
    static readonly Color Hot = new(1f, .98f, .76f);
    static readonly Color Metal = new(.7f, .82f, .95f);
    static readonly Color Panel = new(.2f, .36f, .8f);

    readonly EffectMesh mesh;
    readonly Renderer renderer;

    internal OrbitalEffects(string name = "Orbital hazard")
    {
        mesh = EffectMesh.Create(null, name, 162);
        renderer = mesh.GetComponent<Renderer>();
    }

    internal void Warning(Vector2 point, Vector2 up, float age)
    {
        float gap = 1.15f + .15f * Mathf.Cos(age * 9f);
        for (int i = 0; i < 4; i++)
        {
            Blocks.Box(mesh, point + up * gap, up, .38f, .08f, Ember);
            Blocks.Box(mesh, point + up * (gap - .08f), up, .16f, .08f, Hot);
            up = Vector2.Perpendicular(up);
        }
    }

    internal void Flare(Vector2 target, Vector2 up, float progress)
    {
        var side = Vector2.Perpendicular(up);
        var front = target + up * (5f * (1f - progress * progress));
        for (int i = -10; i <= 10; i++)
        {
            float wave = Mathf.Sin(30 * progress + i * .8f);
            var edge = front + side * (.24f * i) + up * (.009f * i * i + .13f * wave);
            float length = .95f + .38f * Mathf.Cos(i * 5 + progress * 17);
            Blocks.Box(mesh, edge + up * length, up, .24f, 2 * length, new Color(1f, .22f, .06f, .34f));
            Blocks.Box(mesh, edge + up * .19f, up, .24f, .4f, Ember);
            Blocks.Box(mesh, edge + up * .08f, up, .24f, .2f, Gold);
            Blocks.Box(mesh, edge, up, .24f, .08f, Hot);
        }
    }

    internal void Debris(Vector2 point, Vector2 trail, float age)
    {
        var up = Vector2.Perpendicular(trail);
        for (int i = 1; i <= 9; i++)
        {
            var offset = trail * (.18f * i) + up * (.04f * i * Mathf.Sin(i * 7f + age * 4f));
            Blocks.Square(mesh, point + offset, up, .16f - .012f * i, i % 2 == 0 ? Gold : Metal);
        }
        var spin = new Vector2(Mathf.Cos(age * 5), Mathf.Sin(age * 5));
        var across = Vector2.Perpendicular(spin);
        Blocks.Box(mesh, point, spin, .78f, .1f, Ember);
        Blocks.Box(mesh, point, spin, .52f, .4f, Metal);
        for (int i = -1; i <= 1; i++)
            Blocks.Box(mesh, point + across * (i * .15f), spin, .12f, .28f, Panel);
        Blocks.Square(mesh, point - across * .36f, spin, .14f, Hot);
    }

    internal void Scatter(Vector2 origin, Vector2 up, float progress)
    {
        var side = Vector2.Perpendicular(up);
        for (int i = 0; i < 12; i++)
        {
            float spin = i * 2.4f + progress * (i % 2 == 0 ? 6f : -8f);
            var axis = new Vector2(Mathf.Sin(spin), Mathf.Cos(spin));
            var velocity = side * Mathf.Cos(i * 2.4f) + up * Mathf.Sin(i * 2.4f);
            var point = origin + velocity * ((1.6f + i % 3 * .55f) * progress) - up * (2 * progress * progress);
            float size = .19f * (1 - progress);
            var color = Color.Lerp(i % 3 == 0 ? Panel : Metal, Ember, progress);
            Blocks.Box(mesh, point, axis, size, size * 1.65f, color);
            Blocks.Box(mesh, point + axis * size * .5f, axis, size, size * .42f, Hot);
        }
    }

    internal void Burst(Vector2 point, float progress)
    {
        float fade = 1f - progress;
        Blocks.Square(mesh, point, Vector2.up, 1.1f * fade * fade, Hot);
        for (int i = 0; i < 22; i++)
        {
            var direction = new Vector2(Mathf.Cos(i * 2.4f), Mathf.Sin(i * 2.4f));
            var offset = direction * ((1.1f + .33f * (i % 4)) * (1 - fade * fade));
            Blocks.Square(mesh, point + offset, direction, .22f * fade, i % 3 == 0 ? Ember : Gold);
        }
        Present();
    }

    internal void Present()
    {
        renderer.enabled = !PlanetDistricts.IsUnderground;
        mesh.Present();
    }

    internal void Dispose()
    {
        if (mesh != null)
            Object.Destroy(mesh.gameObject);
    }
}
