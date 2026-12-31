using UnityEngine;

namespace Buildings
{
    // Smokes while somebody is home.
    internal sealed class Chimney : RooftopPiece
    {
        const float PuffsPerSecond = 1.6f;
        const float Top = 0.1f;

        static readonly Color Brick = new Color32(94, 108, 138, 255);
        static readonly Color Shade = new Color32(66, 78, 108, 255);
        static readonly Color Cap = new Color32(42, 50, 78, 255);
        static readonly Color Smoke = new(0.93f, 0.95f, 1f, 0.8f);

        ParticleSystem smoke;

        protected override void Assemble(SpriteRenderer facade)
        {
            Block("Bricks", new Vector2(0f, 0.01f), new Vector2(0.06f, 0.14f), Brick);
            Block("Shade", new Vector2(0.02f, 0.01f), new Vector2(0.02f, 0.14f), Shade);
            Block("Cap", new Vector2(0f, 0.09f), new Vector2(0.08f, 0.02f), Cap);
            smoke = CreateSmoke(facade);
        }

        protected override void Animate()
        {
            var main = smoke.main;
            main.startColor = Smoke * Tint;
            var emission = smoke.emission;
            emission.enabled = BuildingLife.IsOccupied(Owner);
        }

        ParticleSystem CreateSmoke(SpriteRenderer facade)
        {
            var node = new GameObject("Smoke");
            node.layer = gameObject.layer;
            node.transform.SetParent(transform, false);
            node.transform.localPosition = Vector3.up * Top;
            var system = node.AddComponent<ParticleSystem>();

            var main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 3f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.05f);
            main.maxParticles = 12;

            var emission = system.emission;
            emission.rateOverTime = PuffsPerSecond;
            var shape = system.shape;
            shape.enabled = false;

            var drift = system.velocityOverLifetime;
            drift.enabled = true;
            drift.space = ParticleSystemSimulationSpace.Local;
            drift.x = new ParticleSystem.MinMaxCurve(0.02f, 0.07f);
            drift.y = new ParticleSystem.MinMaxCurve(0.1f, 0.15f);
            drift.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var growth = system.sizeOverLifetime;
            growth.enabled = true;
            growth.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.7f, 1f, 2f));

            var fade = system.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.5f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var drawn = node.GetComponent<ParticleSystemRenderer>();
            drawn.sharedMaterial = facade.sharedMaterial;
            drawn.sortingLayerID = facade.sortingLayerID;
            drawn.sortingOrder = OrderBehind(facade);
            return system;
        }
    }
}
