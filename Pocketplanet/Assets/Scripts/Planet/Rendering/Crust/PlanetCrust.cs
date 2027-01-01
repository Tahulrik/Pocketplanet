using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Breaks the planet's face open into scorched rock and lava as the mood drops. Only looks: it blocks nothing.</summary>
    public sealed class PlanetCrust : MonoBehaviour, IWorldMoodEffect
    {
        const int Size = 640;
        const int Seed = 51;
        const int SortingOrder = -2;
        const float FirstDoom = 0.05f;
        static readonly int PatternId = Shader.PropertyToID("_Pattern");
        static readonly int RoadMapId = Shader.PropertyToID("_RoadMap");
        static readonly int RadiusId = Shader.PropertyToID("_PlanetRadius");
        static readonly int MoodId = Shader.PropertyToID("_Mood");

        WorldMoodController controller;
        PlanetView view;
        Task<CrustPattern> generation;
        Texture2D texture;
        Material material;
        Mesh quad;
        MeshRenderer face;

        /// <summary>Empty until the pattern is ready.</summary>
        public IReadOnlyList<LavaPool> Pools { get; private set; } = new LavaPool[0];

        void Start()
        {
            if (PlanetHost.Active == null)
            {
                enabled = false;
                return;
            }
            var planet = PlanetHost.Active.Planet;
            view = PlanetHost.Active.GetComponentInChildren<PlanetView>();
            controller = PlanetHost.Active.GetComponent<WorldMoodController>();
            CreateFace(planet.Frame.Radius);
            BlockMap map = planet.BlockMap;
            BiomeTable biomes = planet.Biomes;
            float radius = planet.Frame.Radius;
            generation = Task.Run(() => CrustPattern.Generate(Size, radius, position => GroundAt(map, biomes, position), Seed));
        }

        static CrustGround GroundAt(BlockMap map, BiomeTable biomes, Vector2 position)
        {
            if (!map.TryGetBlock(position, out int x, out int y) || map[x, y] == BlockMap.Empty)
                return CrustGround.None;
            return biomes.IsLand(map[x, y]) ? CrustGround.Land : CrustGround.Sea;
        }

        void CreateFace(float radius)
        {
            material = new Material(Resources.Load<Material>("PlanetCrust"));
            material.SetFloat(RadiusId, radius);
            quad = new Mesh
            {
                name = "PlanetCrust",
                vertices = new[] { new Vector3(-radius, -radius), new Vector3(radius, -radius), new Vector3(-radius, radius), new Vector3(radius, radius) },
                uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one },
                triangles = new[] { 0, 2, 1, 2, 3, 1 }
            };
            var node = new GameObject("PlanetCrust");
            node.transform.SetParent(PlanetHost.Active.transform, false);
            node.AddComponent<MeshFilter>().sharedMesh = quad;
            face = node.AddComponent<MeshRenderer>();
            face.sharedMaterial = material;
            face.sortingOrder = SortingOrder;
            face.enabled = false;
        }

        void Update()
        {
            if (generation != null && generation.IsCompleted)
                Show(generation.Result);
            if (face.enabled && view != null)
                material.SetTexture(RoadMapId, view.RoadTexture);
        }

        void Show(CrustPattern pattern)
        {
            generation = null;
            texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, name = "PlanetCrust" };
            texture.SetPixels32(pattern.Pack());
            texture.Apply(false, true);
            material.SetTexture(PatternId, texture);
            Pools = pattern.Pools;
            if (controller != null)
                controller.Register(this);
        }

        public void Apply(float mood)
        {
            face.enabled = mood <= -FirstDoom;
            material.SetFloat(MoodId, mood);
        }

        void OnDestroy()
        {
            if (controller != null)
                controller.Unregister(this);
            if (face != null)
                Destroy(face.gameObject);
            Destroy(material);
            Destroy(texture);
            Destroy(quad);
        }
    }
}
