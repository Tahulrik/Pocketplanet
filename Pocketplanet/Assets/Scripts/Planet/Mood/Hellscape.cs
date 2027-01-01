using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Everything that turns the land bad together: withered plants and lava in the ground.</summary>
    public sealed class Hellscape : MonoBehaviour
    {
        void Awake()
        {
            gameObject.AddComponent<Foliage>();
            gameObject.AddComponent<SurfaceCracks>();
        }
    }
}
