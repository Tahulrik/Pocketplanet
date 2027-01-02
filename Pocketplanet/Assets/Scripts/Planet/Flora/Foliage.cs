using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Withers everything drawn with the Foliage material: green turns brown, leaves drop, and the rest chars.</summary>
    public sealed class Foliage : MonoBehaviour, IWorldMoodEffect
    {
        static readonly int DrynessId = Shader.PropertyToID("_FoliageDryness");
        static readonly int CharringId = Shader.PropertyToID("_FoliageCharring");

        WorldMoodController controller;

        public static Material Material => Resources.Load<Material>("Foliage");

        void Start()
        {
            controller = PlanetHost.Active != null ? PlanetHost.Active.GetComponent<WorldMoodController>() : null;
            if (controller != null)
                controller.Register(this);
        }

        public void Apply(float mood)
        {
            Shader.SetGlobalFloat(DrynessId, Withering.Dryness(mood));
            Shader.SetGlobalFloat(CharringId, Withering.Charring(mood));
        }

        void OnDestroy()
        {
            if (controller != null)
                controller.Unregister(this);
            Apply(0f);
        }
    }
}
