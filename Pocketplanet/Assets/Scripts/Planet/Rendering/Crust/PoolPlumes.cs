using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Embers above the lava pools on the planet's face.</summary>
    [RequireComponent(typeof(PlanetCrust))]
    public sealed class PoolPlumes : MonoBehaviour, IWorldMoodEffect
    {
        const int SortingOrder = -1;
        const float DoomToFullHeat = 0.3f;

        PlanetCrust crust;
        EffectMesh mesh;
        WorldMoodController controller;
        float doom;
        bool drawn;

        void Start()
        {
            if (PlanetHost.Active == null)
            {
                enabled = false;
                return;
            }
            crust = GetComponent<PlanetCrust>();
            mesh = EffectMesh.Create(PlanetHost.Active.transform, "PoolPlumes", SortingOrder);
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
        }

        public void Apply(float mood) => doom = Mathf.Max(0f, -mood);

        void LateUpdate()
        {
            bool quiet = doom <= 0f;
            if (quiet && !drawn)
                return;
            if (!quiet)
                for (int i = 0; i < crust.Pools.Count; i++)
                    Draw(crust.Pools[i], i * 101);
            mesh.Present();
            drawn = !quiet;
        }

        void Draw(LavaPool pool, int seed)
        {
            float heat = Mathf.Clamp01((doom + pool.Earliness - 1f) / DoomToFullHeat);
            if (heat <= 0f)
                return;
            var up = pool.Center.normalized;
            LavaPlume.Embers(mesh, pool.Center, up, pool.Radius * heat, 0.8f, Mathf.CeilToInt(8 * heat), seed, Time.time);
        }
    }
}
