using UnityEngine;

namespace PocketPlanet.Planet
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class PlanetView : MonoBehaviour
    {
        static readonly int BiomeMapId = Shader.PropertyToID("_BiomeMap");
        static readonly int PaletteId = Shader.PropertyToID("_Palette");
        static readonly int BiomeCountId = Shader.PropertyToID("_BiomeCount");
        static readonly int MoodId = Shader.PropertyToID("_Mood");
        static readonly int RoadMapId = Shader.PropertyToID("_RoadMap");
        static readonly int SnowMapId = Shader.PropertyToID("_SnowMap");
        static readonly int StreetMapId = Shader.PropertyToID("_StreetMap");
        static readonly int CracksId = Shader.PropertyToID("_Cracks");
        static readonly int DoomId = Shader.PropertyToID("_Doom");
        static readonly int RadiusId = Shader.PropertyToID("_PlanetRadius");

        [SerializeField] Material material;

        MaterialPropertyBlock properties;
        Texture2D biomeMap;
        Texture2D palette;
        Texture2D roadTexture;
        Texture2D snowTexture;
        Texture2D streetTexture;
        RoadMap roads;
        Mesh quad;

        MeshRenderer Renderer => GetComponent<MeshRenderer>();

        public void Render(IPlanet planet)
        {
            BindRoads(planet);
            BindSnow(planet);
            BindStreet(planet);
            Replace(ref biomeMap, BiomePalette.BuildBiomeMap(planet.BlockMap));
            BuildQuad(planet.Frame.Radius, planet.BlockMap.Size * planet.BlockMap.BlockSize);
            Renderer.sharedMaterial = material;
            Properties.SetTexture(BiomeMapId, biomeMap);
            RefreshPalette(planet.Biomes);
        }

        void BindRoads(IPlanet planet)
        {
            roads?.Dispose();
            roads = new RoadMap(planet.Surface);
            Replace(ref roadTexture, RimTexture(planet, "RoadMap"));
            BindRoadTexture();
            Properties.SetFloat(RadiusId, planet.Frame.Radius);
            RefreshRoads();
        }

        void OnEnable()
        {
            BuildRowSelection.ActiveRowChanged += ChangeRow;
            if (roadTexture != null)
                ChangeRow(BuildRowSelection.ActiveRow ?? SurfaceRow.Front);
        }

        void OnDisable() => BuildRowSelection.ActiveRowChanged -= ChangeRow;

        void ChangeRow(SurfaceRow row)
        {
            if (roadTexture == null)
                return;
            BindRoadTexture();
            Apply();
        }

        void BindRoadTexture() => Properties.SetTexture(RoadMapId, RoadLayer.Visible ? roadTexture : Texture2D.blackTexture);

        void BindSnow(IPlanet planet)
        {
            Replace(ref snowTexture, RimTexture(planet, "SnowMap"));
            snowTexture.SetPixelData(new ColdAir(planet.Surface.Profile, planet.Biomes).ToBytes(), 0);
            snowTexture.Apply();
            Properties.SetTexture(SnowMapId, snowTexture);
        }

        void BindStreet(IPlanet planet)
        {
            Replace(ref streetTexture, RimTexture(planet, "StreetMap", TextureFormat.RG16));
            streetTexture.filterMode = FilterMode.Bilinear;
            Properties.SetTexture(StreetMapId, streetTexture);
            var ordinary = new byte[planet.Surface.Profile.SampleCount];
            System.Array.Fill(ordinary, StreetBlend.Ordinary);
            ShowStreet(ordinary, ordinary);
        }

        /// <summary>Wealth in red and happiness in green at every sample of the rim, for bridges too.</summary>
        public Texture StreetMap => streetTexture;

        public void ShowStreet(byte[] wealth, byte[] happiness)
        {
            var texels = new byte[wealth.Length * 2];
            for (int i = 0; i < wealth.Length; i++)
            {
                texels[i * 2] = wealth[i];
                texels[i * 2 + 1] = happiness[i];
            }
            streetTexture.SetPixelData(texels, 0);
            streetTexture.Apply();
        }

        static Texture2D RimTexture(IPlanet planet, string label, TextureFormat format = TextureFormat.R8) =>
            new Texture2D(planet.Surface.Profile.SampleCount, 1, format, false)
            {
                name = label, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat
            };

        void LateUpdate() => RefreshRoads();

        void RefreshRoads()
        {
            if (roads == null || !roads.Refresh(out var samples))
                return;
            roadTexture.SetPixelData(samples, 0);
            roadTexture.Apply();
        }

        public void RefreshPalette(BiomeTable biomes)
        {
            Replace(ref palette, BiomePalette.BuildTexture(biomes));
            Properties.SetTexture(PaletteId, palette);
            Properties.SetFloat(BiomeCountId, biomes.Count);
            Apply();
        }

        public void SetMood(float mood)
        {
            Properties.SetFloat(MoodId, mood < 0f ? -Withering.Dryness(mood) : Mathf.Min(mood, 1f));
            Properties.SetFloat(DoomId, Mathf.Clamp01(-mood));
            Apply();
        }

        public void ShowCracks(Texture2D cracks)
        {
            Properties.SetTexture(CracksId, cracks);
            Apply();
        }

        MaterialPropertyBlock Properties => properties ??= new MaterialPropertyBlock();

        void Apply() => Renderer.SetPropertyBlock(Properties);

        // The block grid extends slightly past the circle: uv0 maps the quad onto the grid,
        // uv1 runs -1..1 across the planet diameter for the circle mask.
        void BuildQuad(float radius, float gridExtent)
        {
            if (quad == null)
                quad = new Mesh { name = "PlanetQuad", hideFlags = HideFlags.DontSave };
            var corners = new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(-1f, 1f), new Vector2(1f, 1f) };
            var vertices = new Vector3[4];
            var gridUv = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                var position = corners[i] * radius;
                vertices[i] = position;
                gridUv[i] = (position + Vector2.one * gridExtent / 2f) / gridExtent;
            }
            quad.Clear();
            quad.vertices = vertices;
            quad.uv = gridUv;
            quad.uv2 = corners;
            quad.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            quad.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = quad;
        }

        static void Replace(ref Texture2D field, Texture2D value)
        {
            if (field != null)
                DestroyImmediate(field);
            value.hideFlags = HideFlags.DontSave;
            field = value;
        }

        void OnDestroy()
        {
            roads?.Dispose();
            if (roadTexture != null) DestroyImmediate(roadTexture);
            if (snowTexture != null) DestroyImmediate(snowTexture);
            if (streetTexture != null) DestroyImmediate(streetTexture);
            if (biomeMap != null) DestroyImmediate(biomeMap);
            if (palette != null) DestroyImmediate(palette);
            if (quad != null) DestroyImmediate(quad);
        }
    }
}
