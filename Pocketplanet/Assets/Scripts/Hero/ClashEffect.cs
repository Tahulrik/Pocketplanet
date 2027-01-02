using PocketPlanet.Planet;
using UnityEngine;

internal sealed class ClashEffect : MonoBehaviour
{
    const float Duration = .44f;
    static readonly Color32 Cyan = new(97, 235, 255, 255);
    static readonly Color32 Red = new(255, 95, 78, 255);
    static readonly Color32 Gold = new(255, 202, 71, 255);
    EffectMesh sparks;
    Outcome outcome;
    float age;
    float direction;

    internal static void Show(Outcome result, Vector3 attacker, Vector3 defender, Vector3 up)
    {
        bool counter = result == Outcome.Counter;
        Vector3 point = counter ? attacker : defender;
        var flash = new GameObject(result.ToString()).AddComponent<ClashEffect>();
        flash.transform.SetPositionAndRotation(point, Quaternion.LookRotation(Vector3.forward, up));
        flash.direction = Mathf.Sign(Vector3.Dot(defender - attacker, flash.transform.right));
        flash.outcome = result;
        flash.sparks = EffectMesh.Create(flash.transform, "Contact", 4050);
        flash.Draw(0);
        Cue cue = result switch { Outcome.Block => Cue.Charge, Outcome.Counter => Cue.Impact, _ => Cue.Strike };
        AudioManager.Active?.At(cue, point, .36f, .05f, result == Outcome.Block ? 1.7f : 1f);
        if (counter)
            AudioManager.Active?.At(Cue.Swipe, point, .29f, .05f);
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= Duration)
            Destroy(gameObject);
        else
            Draw(age / Duration);
    }

    void Draw(float t)
    {
        float size = .05f * (1 - t);
        if (outcome == Outcome.Block)
        {
            for (int i = -4; i <= 4; i++)
            {
                var place = new Vector2(direction * (.012f * i * i - .19f - .05f * t), i * .052f);
                sparks.Block(place, size * 1.7f, .054f, Cyan);
                sparks.Block(place, size * .72f, .05f, Color.white);
            }
        }
        else
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4;
                Vector2 ray = new(Mathf.Cos(angle), Mathf.Sin(angle));
                float radius = (.085f + .24f * t) * (i % 2 == 0 ? 1 : .72f);
                sparks.Block(ray * radius, size, size, outcome == Outcome.Counter ? Red : Gold);
                sparks.Block(ray * (radius - size), size, size, Color.white);
            }
            if (outcome == Outcome.Counter)
                for (int i = -2; i <= 2; i++)
                    sparks.Block(new Vector2(direction * (.05f * Mathf.Abs(i) - .32f * t), i * .05f), .08f, .05f, Red);
        }
        sparks.Present();
    }
}
