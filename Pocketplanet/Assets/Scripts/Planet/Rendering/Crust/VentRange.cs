using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // Decoration only: vents never occupy ground, and give way wherever anything stands.
    public sealed class VentRange : MonoBehaviour, IWorldMoodEffect
    {
        const int Seed = 23;
        const int SortingOrder = -3;
        const int Steps = 5;
        const float TopShare = 0.35f;
        static readonly Color Rock = new Color(0.29f, 0.21f, 0.21f);
        static readonly Color LitRock = new Color(0.42f, 0.31f, 0.28f);
        static readonly Color Lava = new Color(0.96f, 0.3f, 0.02f);
        static readonly Color HotLava = new Color(1f, 0.66f, 0.12f);

        readonly List<Vent> free = new List<Vent>();
        List<Vent> vents;
        EffectMesh mesh;
        IPlanet planet;
        WorldMoodController controller;
        float doom;
        bool groundChanged = true;
        bool drawn;

        void Start()
        {
            if (PlanetHost.Active == null)
            {
                enabled = false;
                return;
            }
            planet = PlanetHost.Active.Planet;
            vents = Vent.Scatter(planet.Surface.Profile, Seed);
            mesh = EffectMesh.Create(PlanetHost.Active.transform, "Vents", SortingOrder);
            foreach (var row in SurfaceRows.FrontToBack)
                planet.Surface.Row(row).Changed += OnGroundChanged;
            controller = PlanetHost.Active.GetComponent<WorldMoodController>();
            if (controller != null)
                controller.Register(this);
        }

        void OnDestroy()
        {
            if (controller != null)
                controller.Unregister(this);
            if (mesh != null)
                Destroy(mesh.gameObject);
            if (planet == null)
                return;
            foreach (var row in SurfaceRows.FrontToBack)
                planet.Surface.Row(row).Changed -= OnGroundChanged;
        }

        public void Apply(float mood) => doom = Mathf.Max(0f, -mood);

        void OnGroundChanged() => groundChanged = true;

        void LateUpdate()
        {
            bool quiet = doom <= 0f;
            if (quiet && !drawn)
                return;
            if (groundChanged)
                SurveyGround();
            if (!quiet)
                foreach (var vent in free)
                    Draw(vent, vent.Risen(doom));
            mesh.Present();
            drawn = !quiet;
        }

        void SurveyGround()
        {
            groundChanged = false;
            free.Clear();
            foreach (var vent in vents)
                if (planet.Surface.IsFreeInAllRows(ArcRange.Centered(vent.Arc, vent.Width, planet.Frame.Circumference)))
                    free.Add(vent);
        }

        void Draw(Vent vent, float risen)
        {
            if (risen <= 0f)
                return;
            var up = planet.Frame.Outward(vent.Arc);
            var right = new Vector2(up.y, -up.x);
            var foot = up * (planet.Frame.Radius - 0.04f);
            float step = vent.Height * risen / Steps;
            for (int i = 0; i < Steps; i++)
            {
                float width = vent.Width * Mathf.Lerp(1f, TopShare, i / (Steps - 1f));
                var middle = foot + up * (step * (i + 0.5f));
                Block(middle, right, up, width, step, Rock);
                Block(middle - right * (width * 0.36f), right, up, width * 0.28f, step, LitRock);
                float stream = (vent.Seed % 3 - 1) * width * 0.2f;
                if (i >= Steps - 1 - Mathf.FloorToInt(risen * Steps * 0.8f))
                    Block(middle + right * stream, right, up, vent.Width * 0.1f, step, Lava);
            }
            var crater = foot + up * (step * Steps - 0.02f);
            float glow = 0.5f + 0.5f * Mathf.Sin(Time.time * 2f + vent.Seed);
            Block(crater, right, up, vent.Width * TopShare * 0.6f, 0.05f, Color.Lerp(Lava, HotLava, glow));
            LavaPlume.Puffs(mesh, crater, up, 0.16f * risen, 0.5f + vent.Height * 2f, 4, vent.Seed, Time.time);
            LavaPlume.Embers(mesh, crater, up, vent.Width * TopShare, 0.25f + vent.Height, Mathf.CeilToInt(5 * risen), vent.Seed, Time.time);
        }

        void Block(Vector2 center, Vector2 right, Vector2 up, float width, float height, Color color)
        {
            var x = right * (width * 0.5f);
            var y = up * (height * 0.5f);
            mesh.Quad(center - x - y, center + x - y, center + x + y, center - x + y, color);
        }
    }
}
