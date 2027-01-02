using UnityEngine;

namespace Buildings
{
    /// <summary>Puts smoke, flags and the like on a building. The building itself never moves or stretches, selected or not.</summary>
    [DisallowMultipleComponent]
    public sealed class BuildingLife : MonoBehaviour
    {
        GameObject rooftop;

        public static void Begin(Building building)
        {
            var facade = building.transform.Find("Graphics/Building");
            if (building.GetComponent<BuildingLife>() != null || facade == null
                || !facade.TryGetComponent<SpriteRenderer>(out var wall) || !IsLively(building, wall))
                return;
            var life = building.gameObject.AddComponent<BuildingLife>();
            life.rooftop = Rooftop.Furnish(building, wall);
        }

        // A new picture has its roof somewhere else.
        public static void RefitRoof(Building building)
        {
            BuildingPlaque.Fit(building);
            if (!building.TryGetComponent<BuildingLife>(out var life))
                return;
            if (life.rooftop != null)
                Destroy(life.rooftop);
            life.rooftop = Rooftop.Furnish(building, building.Facade);
        }

        static bool IsLively(Building building, SpriteRenderer wall) =>
            building is Building_Normal_Residence or Building_Normal_Service or Building_PublicService
                && building is not Building_PublicService_MissileSilo
            || SmokeStacks.AreOn(wall.sprite);

        public static bool IsOccupied(Building building) =>
            building is Building_PublicService && (building.Posts == 0 || building is Building_PublicService_MissileSilo || !Citizens.Jobs.LabourMarket.StaffNeeded || building.Staff is { AnyoneAtWork: true })
            || building.PeopleInside.Count > 0;

        void OnEnable() => Building.OnDestroyed += CollapseWith;

        void OnDisable() => Building.OnDestroyed -= CollapseWith;

        void CollapseWith(GameObject destroyed)
        {
            if (destroyed != gameObject)
                return;
            if (rooftop != null)
                Destroy(rooftop);
        }
    }
}
