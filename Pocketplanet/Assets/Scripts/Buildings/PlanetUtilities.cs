using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    public enum UtilityKind { Power, Water }

    [DisallowMultipleComponent]
    public sealed class PlanetUtilities : MonoBehaviour
    {
        readonly HashSet<UtilityPlant> plants = new HashSet<UtilityPlant>();

        public static PlanetUtilities For(PlanetHost planet)
        {
            return planet.TryGetComponent(out PlanetUtilities grid)
                ? grid : planet.gameObject.AddComponent<PlanetUtilities>();
        }

        internal IBackupPower Backup { private get; set; }
        public bool OnBackup => !Has(UtilityKind.Power) && Has(UtilityKind.Water) && Backup != null && Backup.Any;

        public bool Supplies(Vector2 place) => Has(UtilityKind.Water) && HasPower(place);

        // Generators save their fuel while there is no water.
        public bool HasPower(Vector2 place) => Has(UtilityKind.Power)
            || Has(UtilityKind.Water) && Backup != null && Backup.Supplies(place);

        public bool Has(UtilityKind service)
        {
            foreach (var plant in plants)
                if (plant.Service == service && plant.IsOperational)
                    return true;
            return false;
        }

        internal IEnumerable<UtilityPlant> Plants => plants;

        public void Register(UtilityPlant plant) => plants.Add(plant);
        public void Unregister(UtilityPlant plant) => plants.Remove(plant);
    }
}
