using PocketPlanet.Planet;
using UnityEngine;

internal sealed class BlockzillaBreath : MonoBehaviour
{
    EffectMesh mesh;
    float age;

    public static void Play(Transform mouth)
    {
        if (!mouth.TryGetComponent(out BlockzillaBreath breath))
        {
            breath = mouth.gameObject.AddComponent<BlockzillaBreath>();
            breath.mesh = EffectMesh.Create(mouth, "Breath", 5);
        }
        breath.age = 0;
        breath.enabled = true;
    }

    void Update()
    {
        age += Time.deltaTime;
        float t = age / .48f;
        if (t >= 1)
        {
            mesh.Present();
            enabled = false;
            return;
        }

        for (int i = 0; i < 24; i++)
        {
            float u = i / 24f;
            float pulse = Mathf.Clamp01(1f - Mathf.Abs(t - .18f - .62f * u) * 4f);
            if (pulse == 0)
                continue;
            float height = (.11f + .2f * u) * pulse;
            var point = new Vector2(-1.54f * u, -.16f * u + .027f * Mathf.Sin(i * 1.24f + 32 * t));
            mesh.Block(point, .088f, height * 1.6f, new Color(.17f, .37f, 1f, .36f));
            mesh.Block(point, .068f, height, new Color32(49, 201, 255, 255));
            mesh.Block(point, .068f, height * .48f, new Color32(218, 255, 252, 255));
            float offset = Mathf.Sin(i * 2.8f) * (.12f + .3f * u);
            mesh.Block(point + Vector2.up * offset, .035f, .035f, new Color(.49f, .96f, 1f, pulse));
        }
        mesh.Present();
    }
}
