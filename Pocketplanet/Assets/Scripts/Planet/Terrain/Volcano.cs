using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>A mountain that erupts when the mood is at its very worst. It stays asleep while anything stands on it.</summary>
    public sealed class Volcano : MonoBehaviour, IWorldMoodEffect
    {
        const int SortingOrder = -3;
        const float FirstDoom = 0.8f;
        static readonly int LavaMapId = Shader.PropertyToID("_LavaMap");
        static readonly int EruptionId = Shader.PropertyToID("_Eruption");

        MountainFeature mountain;
        SpriteRenderer body;
        OccupancyTrack slopes;
        WorldMoodController controller;
        Material material;
        Texture2D lavaMap;
        EffectMesh plume;
        float eruption;
        bool drawn;

        internal void Awaken(MountainFeature feature, SpriteRenderer sprite)
        {
            mountain = feature;
            body = sprite;
            lavaMap = VolcanoLava.Generate(Mathf.RoundToInt(feature.Range.Center * 100f)).BuildTexture();
            material = new Material(Resources.Load<Material>("Volcano"));
            material.SetTexture(LavaMapId, lavaMap);
            plume = EffectMesh.Create(PlanetHost.Active.transform, "Plume of " + feature.Id, SortingOrder);
            slopes = PlanetHost.Active.Planet.Surface.Slopes(feature.Row);
            slopes.Changed += Refresh;
            controller = PlanetHost.Active.GetComponent<WorldMoodController>();
            if (controller != null)
                controller.Register(this);
            Refresh();
        }

        /// <summary>Whether something in the city keeps all of them quiet.</summary>
        public static bool AllRest { get; set; }

        public bool IsAwake => eruption > 0f && !AllRest && slopes.IsFree(mountain.Range);

        public void Apply(float mood)
        {
            eruption = Mathf.InverseLerp(FirstDoom, 1f, -mood);
            material.SetFloat(EruptionId, eruption);
            Refresh();
        }

        void Refresh() => body.sharedMaterial = IsAwake ? material : Foliage.Material;

        void LateUpdate()
        {
            bool awake = IsAwake;
            if (!awake && !drawn)
                return;
            if (awake != drawn)
                Refresh();
            if (awake)
                DrawPlume(eruption);
            plume.Present();
            drawn = awake;
        }

        void DrawPlume(float strength)
        {
            var bounds = body.sprite.bounds;
            float craterTop = bounds.max.y - bounds.size.y * VolcanoLava.CraterDepth / VolcanoLava.Rows;
            Vector2 crater = body.transform.TransformPoint(new Vector3(bounds.center.x, craterTop, 0f));
            float width = body.transform.lossyScale.x * bounds.size.x * VolcanoLava.CraterShare;
            int seed = Mathf.RoundToInt(mountain.Range.Center * 10f);
            var tint = RowDepth.Tint(mountain.Row);
            LavaPlume.Smoke(plume, crater, body.transform.up, width, strength, seed, tint);
            LavaPlume.Embers(plume, crater, body.transform.up, width, strength, seed, tint);
        }

        void OnDestroy()
        {
            if (controller != null)
                controller.Unregister(this);
            if (slopes != null)
                slopes.Changed -= Refresh;
            if (plume != null)
                Destroy(plume.gameObject);
            Destroy(material);
            Destroy(lavaMap);
        }
    }
}
