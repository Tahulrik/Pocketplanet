using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal enum WindowState { Intact, Cracked, Broken }

    internal sealed class FacadeOpenings : MonoBehaviour
    {
        WindowState[] windows;
        EffectMesh mesh;
        SpriteRenderer facade;

        public FacadeMap Map { get; private set; }
        public bool Closed { get; private set; }

        public static FacadeOpenings Create(SpriteRenderer facade)
        {
            var map = FacadeMap.For(facade.sprite.name);
            if (map == null)
            {
                Debug.LogError($"Missing openings for {facade.sprite.name}", facade);
                return null;
            }

            var mesh = EffectMesh.Create(facade.transform, "Openings", facade.sortingOrder + 2);
            mesh.transform.localPosition = facade.localBounds.min;
            mesh.gameObject.layer = facade.gameObject.layer;
            var openings = mesh.gameObject.AddComponent<FacadeOpenings>();
            openings.Map = map;
            openings.facade = facade;
            openings.mesh = mesh;
            openings.windows = new WindowState[map.Windows.Count];
            openings.enabled = false;
            return openings;
        }

        public WindowState GetWindow(int index) => windows[index];

        public void SetWindow(int index, WindowState state)
        {
            if (windows[index] == state)
                return;
            windows[index] = state;
            enabled = true;
        }

        public void Mend()
        {
            for (int i = 0; i < windows.Length; i++)
                SetWindow(i, WindowState.Intact);
        }

        public void Close()
        {
            Closed = true;
            enabled = true;
        }

        void Awake() => BuildRowSelection.ActiveRowChanged += OnRowChanged;
        void OnDestroy() => BuildRowSelection.ActiveRowChanged -= OnRowChanged;
        void OnRowChanged(SurfaceRow row) => enabled = true;

        void LateUpdate()
        {
            var damage = new WindowDamage(mesh, facade.color);
            for (int i = 0; i < windows.Length; i++)
            {
                var rect = Map.Windows[i];
                if (Closed)
                    damage.Shade(rect);
                if (windows[i] != WindowState.Intact)
                    damage.Draw(rect, windows[i], i);
            }
            if (Closed)
                damage.Shade(Map.Door);
            mesh.Present();
            enabled = false;
        }
    }
}
