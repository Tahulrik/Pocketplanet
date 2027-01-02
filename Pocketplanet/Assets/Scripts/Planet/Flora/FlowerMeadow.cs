using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // Decoration only: flowers never occupy ground, and give way wherever anything stands.
    public class FlowerMeadow : MonoBehaviour, IWorldMoodEffect
    {
        const int SortingOrder = -3;
        const float Clearance = 0.12f;
        static readonly Color Stem = new Color(0.16f, 0.62f, 0.24f);
        static readonly Color Heart = new Color(1f, 0.86f, 0.3f);
        static readonly Color[] Petals =
        {
            new Color(1f, 0.45f, 0.66f), new Color(1f, 0.98f, 0.94f), new Color(0.95f, 0.3f, 0.32f),
            new Color(0.72f, 0.5f, 0.98f), new Color(1f, 0.7f, 0.25f)
        };

        [SerializeField] int seed = 7;

        readonly List<(Flower Flower, float Distance)> free = new List<(Flower, float)>();
        List<Flower> flowers;
        EffectMesh mesh;
        IPlanet planet;
        WorldMoodController controller;
        float mood;
        bool groundChanged = true;
        bool dirty;

        void Start()
        {
            if (PlanetHost.Active == null)
            {
                enabled = false;
                return;
            }
            planet = PlanetHost.Active.Planet;
            flowers = FlowerField.Scatter(planet.Surface.Profile, planet.Biomes, seed, Petals.Length);
            mesh = EffectMesh.Create(transform, "Flowers", SortingOrder);
            foreach (var row in SurfaceRows.FrontToBack)
            {
                planet.Surface.Row(row).Changed += OnGroundChanged;
                planet.Surface.Overlays(row).Changed += OnGroundChanged;
            }
            controller = PlanetHost.Active.GetComponent<WorldMoodController>();
            if (controller != null)
                controller.Register(this);
        }

        void OnDestroy()
        {
            if (controller != null)
                controller.Unregister(this);
            if (planet == null)
                return;
            foreach (var row in SurfaceRows.FrontToBack)
            {
                planet.Surface.Row(row).Changed -= OnGroundChanged;
                planet.Surface.Overlays(row).Changed -= OnGroundChanged;
            }
        }

        public void Apply(float worldMood)
        {
            dirty |= Mathf.Max(mood, worldMood) >= FlowerField.FirstMood;
            mood = worldMood;
        }

        void OnGroundChanged()
        {
            groundChanged = true;
            dirty |= mood >= FlowerField.FirstMood;
        }

        void LateUpdate()
        {
            if (!dirty)
                return;
            dirty = false;
            if (groundChanged)
                SurveyGround();
            foreach (var (flower, distance) in free)
                Draw(flower, FlowerField.Bloom(distance, mood, planet.Frame.Circumference));
            mesh.Present();
        }

        void SurveyGround()
        {
            groundChanged = false;
            free.Clear();
            var buildings = BuildingArcs();
            if (buildings.Count == 0)
                return;
            float circumference = planet.Frame.Circumference;
            foreach (var flower in flowers)
            {
                if (!planet.Surface.IsBareInAllRows(ArcRange.Centered(flower.Arc, Clearance, circumference)))
                    continue;
                float nearest = float.PositiveInfinity;
                foreach (float arc in buildings)
                    nearest = Mathf.Min(nearest, ArcRange.Distance(arc, flower.Arc, circumference));
                free.Add((flower, nearest));
            }
        }

        List<float> BuildingArcs()
        {
            var arcs = new List<float>();
            var everywhere = new ArcRange(0, planet.Frame.Circumference, planet.Frame.Circumference);
            foreach (var row in SurfaceRows.FrontToBack)
                foreach (var (occupant, range) in planet.Surface.Row(row).OccupantsIn(everywhere))
                    if (occupant.Kind == OccupantKind.Building)
                        arcs.Add(range.Center);
            return arcs;
        }

        void Draw(Flower flower, float bloom)
        {
            if (bloom <= 0f)
                return;
            var up = planet.Frame.Outward(flower.Arc);
            var right = new Vector2(up.y, -up.x);
            var ground = up * planet.Frame.Radius;
            float height = flower.Height * bloom;
            float petal = height * 0.3f;
            var head = ground + up * (height - petal);
            Block(ground + up * (height * 0.35f), right, up, petal * 0.35f, height * 0.7f, Stem);
            Block(head, right, up, petal * 2.4f, petal, Petals[flower.Color]);
            Block(head, right, up, petal, petal * 2.4f, Petals[flower.Color]);
            Block(head, right, up, petal * 0.8f, petal * 0.8f, Heart);
        }

        void Block(Vector2 center, Vector2 right, Vector2 up, float width, float height, Color color)
        {
            var x = right * (width * 0.5f);
            var y = up * (height * 0.5f);
            mesh.Quad(center - x - y, center + x - y, center + x + y, center - x + y, color);
        }
    }
}
