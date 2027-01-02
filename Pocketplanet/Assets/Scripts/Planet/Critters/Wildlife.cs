using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // Decoration only: animals that show up while the city is happy. Nothing can select, hit or save them.
    public class Wildlife : MonoBehaviour, IWorldMoodEffect
    {
        const float SwimDepth = 0.028f;
        const float Ripple = 0.006f;
        const float PavementDepth = 0.035f;
        // Same layer order as the buildings of a row, but a hair closer, for birds that fly past them.
        const float Nearer = -0.01f;

        [SerializeField] int seed = 11;

        readonly List<SpriteRenderer> pictures = new List<SpriteRenderer>();
        WorldMoodController controller;
        CritterGround ground;
        PlanetFrame frame;
        float mood;
        int used;

        public CritterFlock Flock { get; private set; }

        void Start()
        {
            if (PlanetHost.Active == null)
            {
                enabled = false;
                return;
            }
            var planet = PlanetHost.Active.Planet;
            frame = planet.Frame;
            ground = new CritterGround(planet.Surface, planet.Biomes);
            Flock = new CritterFlock(ground, seed);
            controller = PlanetHost.Active.GetComponent<WorldMoodController>();
            if (controller != null)
                controller.Register(this);
        }

        void OnDestroy()
        {
            if (controller != null)
                controller.Unregister(this);
        }

        public void Apply(float worldMood) => mood = worldMood;

        void LateUpdate()
        {
            if (Flock == null)
                return;
            Flock.Tick(Time.deltaTime, mood);
            used = 0;
            foreach (var critter in Flock.Critters)
                Draw(critter);
            for (int i = used; i < pictures.Count; i++)
                pictures[i].enabled = false;
        }

        void Draw(Critter critter)
        {
            foreach (var chick in critter.Young)
                Draw(critter, critter.Kind.YoungArt, chick.Pose, chick.Arc, chick.Heading, critter.Height, 0f);
            Draw(critter, critter.Kind.Art, critter.Pose, critter.Arc, critter.Heading, critter.Height, critter.Lean);
        }

        void Draw(Critter critter, int art, CritterPose pose, float arc, int heading, float height, float lean)
        {
            if (!critter.IsFlying && ground.IsWater(arc))
                height += Ripple * Mathf.Sin(Time.time * 2f + arc * 9f) - SwimDepth;
            else if (!critter.Row.HasValue)
                height -= PavementDepth;
            var picture = NextPicture();
            picture.sprite = CritterArt.Get(art, pose);
            picture.flipX = heading > 0;
            picture.sortingOrder = critter.Row is { } layer ? RowDepth.SortingOrder(layer, RowDepthKind.Building) : RowDepth.AcrossLayers;
            var tint = critter.Row is { } shaded ? RowDepth.Tint(shaded) : Color.white;
            tint.a = critter.Visibility;
            picture.color = tint;
            var spot = (Vector3)frame.ToWorld(new PlanetCoord(arc, height));
            spot.z = Nearer;
            picture.transform.SetPositionAndRotation(spot, frame.UprightRotation(arc) * Quaternion.Euler(0f, 0f, lean));
            picture.transform.localScale = Vector3.one * (critter.Row is { } scaled ? RowDepth.Scale(scaled) : 1f);
        }

        SpriteRenderer NextPicture()
        {
            if (used == pictures.Count)
            {
                var picture = new GameObject("Critter").AddComponent<SpriteRenderer>();
                picture.transform.SetParent(transform, false);
                pictures.Add(picture);
            }
            var next = pictures[used++];
            next.enabled = true;
            return next;
        }
    }
}
