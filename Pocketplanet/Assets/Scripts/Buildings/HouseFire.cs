using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal sealed class HouseFire : MonoBehaviour
    {
        const float SpreadSeconds = 18f;
        readonly SmokePlume plume = new();
        Building house;
        EffectMesh mesh;
        MeshRenderer flames;
        WindowFire[] windows;
        FacadeOpenings openings;
        float age;
        float nextFrame;
        float lastDraw;

        public static HouseFire Create(Building house, SpriteRenderer facade)
        {
            var mesh = EffectMesh.Create(facade.transform, "Flames", facade.sortingOrder + 4);
            var fire = mesh.gameObject.AddComponent<HouseFire>();
            fire.house = house;
            fire.mesh = mesh;
            var bounds = facade.localBounds;
            mesh.transform.localPosition = bounds.min;
            mesh.gameObject.layer = facade.gameObject.layer;
            fire.openings = house.Openings;
            fire.windows = WindowFire.Plan(fire.openings.Map, bounds.size.y, facade.transform.position.x);
            fire.flames = mesh.GetComponent<MeshRenderer>();
            // Include the smoke's full drift even while only the first window is burning.
            fire.flames.localBounds = new Bounds(bounds.size / 2 + new Vector3(.3f, .8f),
                bounds.size + new Vector3(1.2f, 2.1f, .1f));
            return fire;
        }

        public void Ignite()
        {
            enabled = true;
            age = 0;
            lastDraw = nextFrame = Time.time;
        }

        public void Extinguish()
        {
            nextFrame = Time.time;
        }

        void LateUpdate()
        {
            if (Time.time < nextFrame)
                return;
            float dt = Time.time - lastDraw;
            lastDraw = Time.time;
            nextFrame = Time.time + 1f / 24;
            bool draw = age == 0 || flames.isVisible || !house.IsOnFire;
            plume.Advance(dt);
            if (house.IsOnFire)
                Burn(dt, draw);
            else if (plume.Empty)
                enabled = false;
            if (!draw)
                return;
            plume.Draw(mesh);
            mesh.Present();
        }

        void Burn(float dt, bool draw)
        {
            age += dt;
            float fuel = Mathf.Clamp01(house.CurrentFireHealth / Mathf.Max(1f, house.MaxFireHealth));
            float spread = Mathf.InverseLerp(2f, SpreadSeconds, age) * fuel;
            float heat = Mathf.Sqrt(fuel);
            int source = 0;
            float highest = 0;
            float smokeHeight = 0;
            for (int i = 0; i < windows.Length; i++)
            {
                ref readonly var window = ref windows[i];
                if (i < openings.Map.Windows.Count)
                    window.Damage(openings, i, age, spread);
                if (!window.Active(spread))
                    continue;

                float height = window.Height(age, spread, heat);
                if (draw)
                    window.Draw(mesh, age, spread, heat, height);

                float tip = window.Sill + height;
                if (tip > highest)
                {
                    highest = tip;
                    source = i;
                    smokeHeight = height;
                }
            }
            windows[source].Smoke(plume, dt, spread, heat, smokeHeight);
        }
    }
}
