using PocketPlanet.Planet;
using UnityEngine;

/// <summary>An aircraft hits the ground: it explodes and sets the buildings around it on fire.</summary>
internal static class CrashSite
{
    const float Reach = .8f;
    const float Damage = 6f;

    internal static void Burn(Vector2 place) => Explode(place, Reach, Damage);

    internal static void Debris(Vector2 place) => Explode(place, .5f, 3f);

    static void Explode(Vector2 place, float reach, float damage)
    {
        AudioManager.Active?.At(Cue.Impact, place, .46f);
        var blast = Object.Instantiate(Resources.Load<ParticleSystem>("Particles/Destruction"), place, Quaternion.identity);
        blast.Play();
        Object.Destroy(blast.gameObject, blast.main.duration + blast.main.startLifetime.constantMax);
        AreaHit.DownToTheGround(place, reach, damage, ignites: true);
    }
}
