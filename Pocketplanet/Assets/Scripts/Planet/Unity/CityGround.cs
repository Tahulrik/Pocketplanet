using UnityEngine;

namespace PocketPlanet.Planet
{
    // Room for a young city. Mountains keep away from it, and because it never changes they stand where saved cities expect them.
    [RequireComponent(typeof(PlanetFootprint))]
    public sealed class CityGround : MonoBehaviour, IStandsOnRim { }
}
