using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // Lights the windows of a building one by one around sunset and lets them go out around sunrise.
    // Without power every window is dark.
    [DisallowMultipleComponent]
    internal sealed class WindowLights : MonoBehaviour
    {
        const float CheckSeconds = .25f;

        Building building;
        SpriteRenderer facade;
        Daylight daylight;
        GlassMesh glass;
        Sprite art;
        LightHours[] hours;
        bool[] lit;
        Color tint;
        float nextCheck;

        /// <summary>Counts like the windows of the facade. The door comes before them.</summary>
        public bool IsLit(int window) => lit != null && window + 1 < lit.Length && lit[window + 1];

        /// <summary>The glass of the door is the first pane.</summary>
        public bool DoorIsLit => lit is { Length: > 0 } && lit[0];

        public static void Follow(Building building)
        {
            var facade = building.Facade;
            if (facade == null || facade.sprite == null || FacadeMap.For(facade.sprite.name) == null)
                return;
            var lights = building.gameObject.AddComponent<WindowLights>();
            lights.building = building;
            lights.facade = facade;
            lights.daylight = Daylight.For(PlanetHost.Active);
            lights.glass = GlassMesh.Create(facade);
        }

        void LateUpdate()
        {
            if (building.IsAbandoned)
            {
                Destroy(glass.gameObject);
                enabled = false;
                return;
            }
            bool repaint = facade.sprite != art || facade.color != tint;
            if (!repaint && Time.time < nextCheck)
                return;
            if (facade.sprite != art)
                Fit();
            nextCheck = Time.time + CheckSeconds;
            tint = facade.color;
            if (Switch() || repaint)
                glass.Paint(lit, tint);
        }

        void Fit()
        {
            art = facade.sprite;
            var panes = FacadeMap.For(art.name)?.Glass ?? System.Array.Empty<Rect>();
            hours = LightHours.Plan(panes.Count, Seed());
            lit = new bool[panes.Count];
            glass.Cut(art, panes);
        }

        int Seed()
        {
            var plot = Vector2Int.RoundToInt(transform.position * 1000);
            return plot.x * 397 ^ plot.y;
        }

        bool Switch()
        {
            bool powered = building.HasLight;
            float hour = daylight.HourAt(transform.position);
            bool changed = false;
            for (int i = 0; i < lit.Length; i++)
            {
                bool on = powered && hours[i].Include(hour);
                changed |= on != lit[i];
                lit[i] = on;
            }
            return changed;
        }
    }
}
