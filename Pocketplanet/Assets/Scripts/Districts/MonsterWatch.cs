using UnityEngine;

/// <summary>Knows whether Blockzilla reaches something in the air.</summary>
internal sealed class MonsterWatch
{
    const float LookoutSeconds = 1f;
    BlockZillaBehaviour monster;
    Collider2D[] body;
    float nextLookout;

    internal bool Grabs(Vector2 place)
    {
        if (Time.time >= nextLookout)
        {
            nextLookout = Time.time + LookoutSeconds;
            monster = Object.FindAnyObjectByType<BlockZillaBehaviour>();
            body = monster != null ? monster.GetComponentsInChildren<Collider2D>() : null;
        }
        if (monster == null || !monster.IsThreat)
            return false;
        foreach (var part in body)
            if (part != null && part.OverlapPoint(place))
                return true;
        return false;
    }

    internal static void Explode(Vector2 place)
    {
        AudioManager.Active?.At(Cue.Impact, place, .46f);
        var blast = Object.Instantiate(Resources.Load<ParticleSystem>("Particles/Destruction"), place, Quaternion.identity);
        blast.Play();
        Object.Destroy(blast.gameObject, blast.main.duration + blast.main.startLifetime.constantMax);
    }
}
