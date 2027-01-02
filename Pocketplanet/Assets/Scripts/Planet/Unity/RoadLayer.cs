using UnityEngine;
using UnityEngine.Pool;

namespace PocketPlanet.Planet
{
    [DisallowMultipleComponent]
    public sealed class RoadLayer : MonoBehaviour
    {
        public static bool Visible => BuildRowSelection.IsInteractive(SurfaceRow.Front);

        public static void Attach(GameObject target)
        {
            if (target.TryGetComponent<RoadLayer>(out var layer))
                layer.Refresh();
            else
                target.AddComponent<RoadLayer>();
        }

        void OnEnable()
        {
            BuildRowSelection.ActiveRowChanged += OnRowChanged;
            Refresh();
        }

        void OnDisable() => BuildRowSelection.ActiveRowChanged -= OnRowChanged;
        void OnRowChanged(SurfaceRow row) => Refresh();
        void Refresh() => HideRenderers(gameObject, !Visible);

        public static void HideRenderers(GameObject root, bool hidden)
        {
            using var lease = ListPool<Renderer>.Get(out var renderers);
            root.GetComponentsInChildren(true, renderers);
            foreach (var renderer in renderers)
                renderer.forceRenderingOff = hidden;
        }
    }
}
