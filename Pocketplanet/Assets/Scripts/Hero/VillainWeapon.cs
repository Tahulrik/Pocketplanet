using PocketPlanet.Planet;
using UnityEngine;

internal sealed class VillainWeapon
{
    readonly Transform body;
    readonly EffectMesh rays;
    float until;
    Vector3 hit;

    internal VillainWeapon(Transform body)
    {
        this.body = body;
        rays = EffectMesh.Create(body, "Pulse cannon", 4011);
    }

    internal void Fire(Vector3 point)
    {
        hit = point;
        until = Time.time + .28f;
        CityAudio.Current?.At(CityCue.Rifle, body.position, .2f, .55f);
    }

    internal void Draw(VillainDuel duel)
    {
        float plume = .035f + .012f * Mathf.Sin(Time.time * 32);
        for (int side = -1; side <= 1; side += 2)
            rays.Block(new Vector2(side * .024f, -.072f - plume / 2), .016f, plume, new Color32(143, 251, 153, 230));
        if (duel.InRange && duel.Rival != null)
        {
            Score(Vector2.up * .16f, duel.VillainHits, new Color32(178, 255, 91, 255));
            Vector2 hero = body.InverseTransformPoint(duel.Rival.transform.position);
            Score(hero + Vector2.up * .23f, duel.HeroHits, new Color32(255, 192, 65, 255));
        }
        if (Time.time < until)
        {
            Vector2 end = body.InverseTransformPoint(hit);
            Vector2 start = new(.046f * Mathf.Sign(end.x), -.032f);
            Vector2 normal = Vector2.Perpendicular((end - start).normalized) * .022f;
            rays.Quad(start - normal, start + normal, end + normal, end - normal, new Color32(157, 251, 48, 225));
            normal *= .35f;
            rays.Quad(start - normal, start + normal, end + normal, end - normal, new Color32(248, 255, 201, 255));
        }
        rays.Present();
    }

    void Score(Vector2 place, int points, Color32 color)
    {
        for (int i = 0; i < VillainDuel.ToWin; i++)
        {
            var centre = place + Vector2.right * ((i - 1) * .062f);
            rays.Block(centre, .058f, .053f, new Color32(34, 37, 61, 255));
            if (i < points)
                rays.Block(centre, .042f, .037f, color);
        }
    }
}
