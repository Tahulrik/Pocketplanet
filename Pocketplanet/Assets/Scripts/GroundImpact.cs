using PocketPlanet.Planet;
using UnityEngine;

internal sealed class GroundImpact : MonoBehaviour
{
    EffectMesh mesh;
    float radius;
    float age;
    Pose contact;

    public static void Play(Transform ground, float radius)
    {
        if (!ground.TryGetComponent(out GroundImpact burst))
        {
            burst = ground.gameObject.AddComponent<GroundImpact>();
            burst.mesh = EffectMesh.Create(ground, "Ground impact", 6);
        }
        burst.contact = new Pose(ground.position, ground.rotation);
        burst.radius = radius;
        burst.age = 0;
        burst.enabled = true;
    }

    void LateUpdate()
    {
        age += Time.deltaTime;
        float t = age / .66f;
        if (t >= 1)
        {
            mesh.Present();
            enabled = false;
            return;
        }
        mesh.transform.SetPositionAndRotation(contact.position, contact.rotation);
        for (int side = -1; side <= 1; side += 2)
        {
            Front(side, t);
            for (int i = 0; i < 10; i++)
                Debris(side, i, t);
        }
        mesh.Present();
    }

    void Front(int side, float t)
    {
        float reach = 1 - (1 - t) * (1 - t);
        float x = side * reach;
        mesh.Block(new Vector2(x, .025f) * radius, radius * .55f * (1 - t), radius * .045f,
            new Color(1f, .93f, .68f, 1f - t));
        for (int i = 0; i < 6; i++)
        {
            float size = (.14f + i * .026f) * (1 - t * t);
            var pos = new Vector2(x * (.38f + .13f * i), .035f + t * (.1f + .04f * (i % 3)));
            mesh.Block(pos * radius, size * radius, size * radius * .58f, new Color(.78f, .57f, .44f, .85f - .85f * t));
            mesh.Block((pos + Vector2.up * (.35f * size)) * radius, size * radius * .63f, size * radius * .26f,
                new Color(.99f, .84f, .64f, .9f - .9f * t));
        }
    }

    void Debris(int side, int i, float t)
    {
        float seed = i * 4.7f + side;
        float flight = t * (1.3f + .5f * Mathf.Cos(seed));
        if (flight >= 1)
            return;
        var pos = new Vector2(side * (.12f + (.65f + .28f * Mathf.Cos(i * 2)) * flight),
            flight * (1 - flight) * (1.1f + .83f * Mathf.Sin(seed)));
        float size = radius * (.041f + .021f * Mathf.Sin(i)) * (1 - flight);
        var color = i % 3 == 0 ? new Color32(255, 213, 109, 255) : new Color32(116, 77, 65, 255);
        mesh.Block(pos * radius, size, size, color);
    }
}
