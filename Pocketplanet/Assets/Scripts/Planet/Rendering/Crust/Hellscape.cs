using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Everything that turns the land bad together: withered plants, lava in the ground, vents on the rim and embers.</summary>
    public sealed class Hellscape : MonoBehaviour
    {
        void Awake()
        {
            gameObject.AddComponent<Foliage>();
            gameObject.AddComponent<PlanetCrust>();
            gameObject.AddComponent<PoolPlumes>();
            gameObject.AddComponent<VentRange>();
        }
    }
}
