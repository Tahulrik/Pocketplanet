using UnityEngine;

namespace Buildings
{
    // Blocky puffs that rise, drift downwind and fade. Drawn with particles so they never count as part of the building's outline.
    internal sealed class Smoke
    {
        static readonly Color Vapour = new(0.93f, 0.95f, 1f, 0.8f);

        readonly ParticleSystem system;

        public Smoke(Transform stack, Vector2 mouth, SpriteRenderer facade, int order, float scale, float puffsPerSecond)
        {
            var node = new GameObject("Smoke");
            node.layer = facade.gameObject.layer;
            node.transform.SetParent(stack, false);
            node.transform.localPosition = mouth;
            system = node.AddComponent<ParticleSystem>();
            Shape(scale, puffsPerSecond);
            Fade();

            var drawn = node.GetComponent<ParticleSystemRenderer>();
            drawn.sharedMaterial = facade.sharedMaterial;
            drawn.sortingLayerID = facade.sortingLayerID;
            drawn.sortingOrder = order;
        }

        public void Update(bool burning, Color tint)
        {
            var main = system.main;
            main.startColor = Vapour * tint;
            var emission = system.emission;
            emission.enabled = burning;
        }

        void Shape(float scale, float puffsPerSecond)
        {
            var main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 3f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f * scale, 0.05f * scale);
            main.maxParticles = Mathf.CeilToInt(puffsPerSecond * 4f);

            var emission = system.emission;
            emission.rateOverTime = puffsPerSecond;
            var shape = system.shape;
            shape.enabled = false;

            var drift = system.velocityOverLifetime;
            drift.enabled = true;
            drift.space = ParticleSystemSimulationSpace.Local;
            drift.x = new ParticleSystem.MinMaxCurve(0.02f * scale, 0.07f * scale);
            drift.y = new ParticleSystem.MinMaxCurve(0.1f * scale, 0.15f * scale);
            drift.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var growth = system.sizeOverLifetime;
            growth.enabled = true;
            growth.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.7f, 1f, 2f));
        }

        void Fade()
        {
            var fade = system.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.5f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
        }
    }
}
