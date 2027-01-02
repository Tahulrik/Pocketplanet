using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    public class CloudSky : MonoBehaviour
    {
        [Header("Clouds")]
        [SerializeField, Min(0)] int maxFormations = 16;
        [SerializeField, Min(0), Tooltip("Clouds already in the sky when the game starts.")]
        int startingFormations = 12;
        [SerializeField] Vector2 spawnInterval = new Vector2(1.5f, 4f);
        [SerializeField] Vector2 lifetime = new Vector2(30f, 70f);
        [SerializeField, Min(0f), Tooltip("Seconds for all puffs of a cloud to grow in (and shrink out).")]
        float growSeconds = 4f;
        [SerializeField, Tooltip("Height above the surface, in world units.")]
        Vector2 heightRange = new Vector2(2.6f, 6.2f);
        [SerializeField, Tooltip("Arc units per second. All clouds share one wind direction.")]
        Vector2 driftSpeed = new Vector2(0.025f, 0.2f);
        [SerializeField] Vector2 scaleRange = new Vector2(0.8f, 2.8f);
        [SerializeField, Range(0f, 1f)] float groupChance = 0.35f;
        [SerializeField] Vector2Int groupSize = new Vector2Int(2, 5);
        [SerializeField] int sortingOrder = 30;

        [Header("Rain")]
        [SerializeField, Min(0f), Tooltip("Narrower clouds never rain. A single puff is at most about 2.4 wide.")]
        float minRainCloudWidth = 2.4f;
        [SerializeField, Range(0f, 1f), Tooltip("Chance that a cloud wide enough to rain does.")]
        float rainChance = 0.35f;
        [SerializeField, Range(0f, 1f), Tooltip("Extra rain chance at full doom mood.")]
        float doomRainBonus = 0.4f;
        [SerializeField] WorldMoodController mood;
        [SerializeField, Min(1f)] float dropsPerUnit = 18f;
        [SerializeField] float dropSpeed = 4.5f;
        [SerializeField] Vector2 dropSize = new Vector2(0.02f, 0.16f);
        [SerializeField] Color dropColor = new Color(0.62f, 0.78f, 0.95f, 0.7f);

        const float SettleSeconds = 0.75f;
        const float StormHeight = 4f;
        static readonly Color StormColor = new Color(0.36f, 0.38f, 0.48f);

        readonly List<(CloudFormation Cloud, SkyState State)> formations = new List<(CloudFormation, SkyState)>();
        System.Random rng;
        PlanetFrame frame;
        ColdAir air;
        float wind;
        float nextSpawn;
        SkyState state = SkyState.Normal;

        public float RainbowChance => Look.RainbowChance;

        public IEnumerable<CloudFormation> Formations
        {
            get
            {
                foreach (var formation in formations)
                    if (formation.Cloud != null)
                        yield return formation.Cloud;
            }
        }

        // The first sky waits for the city's mood, so the game opens under the right clouds.
        IEnumerator Start()
        {
            if (PlanetHost.Active == null)
            {
                enabled = false;
                yield break;
            }
            var planet = PlanetHost.Active.Planet;
            frame = planet.Frame;
            air = new ColdAir(planet.Surface.Profile, planet.Biomes);
            rng = new System.Random(Random.Range(int.MinValue, int.MaxValue));
            wind = rng.Next(2) == 0 ? 1f : -1f;
            nextSpawn = float.PositiveInfinity;
            yield return new WaitForSeconds(SettleSeconds);
            state = SkyStates.Next(state, WorldMood);
            FillSky();
            ScheduleNextSpawn();
        }

        // Spreads the starting clouds evenly around the planet at staggered ages,
        // so any part of the sky has clouds and they don't all fade out together.
        void FillSky()
        {
            var count = Mathf.Min(startingFormations, maxFormations);
            for (int i = 0; i < count; i++)
            {
                var arc = (i + (float)rng.NextDouble()) / count * frame.Circumference;
                var lifeShare = Range(new Vector2(0.05f, 0.85f));
                Spawn(arc, lifeShare);
            }
        }

        void Update()
        {
            if (Time.time < nextSpawn)
                return;
            state = SkyStates.Next(state, WorldMood);
            formations.RemoveAll(f => f.Cloud == null);
            if (CloudsOfThisState() < maxFormations + Look.ExtraFormations)
                Spawn(Range(new Vector2(0f, frame.Circumference)), 0f);
            ScheduleNextSpawn();
        }

        void Spawn(float arc, float lifeAlreadyLived)
        {
            var shape = CloudShape.Create(rng, ShapeSettings());
            var life = Range(lifetime);
            var flight = new CloudFlight(
                arc,
                Range(heightRange),
                wind * Range(driftSpeed),
                life,
                growSeconds,
                life * lifeAlreadyLived);

            var raining = shape.Width >= minRainCloudWidth && rng.NextDouble() < CurrentRainChance();
            var look = Look;
            Show(shape, flight, raining ? look.Raining : look.Dry, raining);
        }

        CloudFormation Show(CloudShape shape, CloudFlight flight, Color color, bool raining)
        {
            var formation = new GameObject("CloudFormation").AddComponent<CloudFormation>();
            formation.transform.SetParent(transform, false);
            formation.Begin(frame, shape, flight, color, sortingOrder);
            if (raining)
                StartRain(formation, shape);
            formations.Add((formation, state));
            return formation;
        }

        /// <summary>A wide, dark rain cloud at this place. Null as long as there is no sky yet.</summary>
        public CloudFormation GatherStorm(float arc, float seconds)
        {
            if (rng == null)
                return null;
            var settings = ShapeSettings();
            settings.GroupChance = 1f;
            settings.MinScale = settings.MaxScale;
            settings.MinGroupSize = settings.MaxGroupSize;
            var flight = new CloudFlight(arc, StormHeight, wind * driftSpeed.y, seconds, growSeconds, 0f);
            return Show(CloudShape.Create(rng, settings), flight, StormColor, raining: true);
        }

        // Clouds left over from another state don't hold back the new ones.
        int CloudsOfThisState()
        {
            int count = 0;
            foreach (var formation in formations)
                if (formation.State == state)
                    count++;
            return count;
        }

        void StartRain(CloudFormation formation, CloudShape shape)
        {
            var dropCount = Mathf.CeilToInt(shape.Width * dropsPerUnit);
            formation.StartRain().Begin(frame, air, formation.Height, formation.Bottom, shape.Width * .8f,
                dropCount, dropSpeed, dropColor, dropSize, sortingOrder - 1);
        }

        float CurrentRainChance()
        {
            return Mathf.Clamp01(rainChance + doomRainBonus * Mathf.Max(0f, -WorldMood));
        }

        float WorldMood => mood != null ? mood.TargetMood : 0f;

        CloudLook Look => CloudLook.For(state);

        CloudShapeSettings ShapeSettings() => new CloudShapeSettings
        {
            MinScale = scaleRange.x,
            MaxScale = scaleRange.y,
            GroupChance = groupChance,
            MinGroupSize = groupSize.x,
            MaxGroupSize = groupSize.y
        };

        void ScheduleNextSpawn() => nextSpawn = Time.time + Range(spawnInterval) * Look.SpawnDelay;

        float Range(Vector2 range) => Mathf.Lerp(range.x, range.y, (float)rng.NextDouble());
    }
}
