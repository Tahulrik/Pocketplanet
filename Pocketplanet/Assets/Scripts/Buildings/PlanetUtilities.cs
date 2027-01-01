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

        /// <summary>The level of the best plant that works, or 0 without one.</summary>
        internal int BestLevel(UtilityKind service)
        {
            int best = 0;
            foreach (var plant in plants)
                if (plant.Service == service && plant.Growth.Level > best && plant.IsOperational)
                    best = plant.Growth.Level;
            return best;
        }

        /// <summary>Whether the city gets this service without anybody at work.</summary>
        internal bool RunsAlone(UtilityKind service)
        {
            foreach (var plant in plants)
                if (plant.Service == service && plant.RunsAlone && plant.IsOperational)
                    return true;
            return false;
        }

        /// <summary>Whether the city would keep this service without the plant.</summary>
        internal bool HasOtherWorkers(UtilityPlant plant)
        {
            foreach (var other in plants)
                if (other != plant && other.Service == plant.Service && other.IsOperational && (other.RunsAlone || other.Staff is { AnyoneHired: true }))
                    return true;
            return false;
        }

        /// <summary>A service is out although its plant stands.</summary>
        internal bool LacksStaff => LacksStaffFor(UtilityKind.Power) || LacksStaffFor(UtilityKind.Water);

        /// <summary>Everything would work if somebody went to work.</summary>
        internal bool LacksOnlyStaff => LacksStaff
            && (Has(UtilityKind.Power) || LacksStaffFor(UtilityKind.Power) || Backup is { Any: true })
            && (Has(UtilityKind.Water) || LacksStaffFor(UtilityKind.Water));

        bool LacksStaffFor(UtilityKind service)
        {
            if (Has(service))
                return false;
            bool stands = false;
            foreach (var plant in plants)
            {
                if (plant.Service != service || !plant.Ready || plant.Staff is { IsClosed: true })
                    continue;
                stands = true;
            }
            return stands;
        }

        public void Register(UtilityPlant plant) => plants.Add(plant);
        public void Unregister(UtilityPlant plant) => plants.Remove(plant);
    }
}
