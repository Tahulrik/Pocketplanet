using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // Homes and shops breathe while somebody is inside. Public buildings are always staffed.
    [DisallowMultipleComponent]
    public sealed class BuildingLife : MonoBehaviour
    {
        const float Rise = 0.012f;
        const float Pinch = 0.005f;
        const float BreathsPerSecond = 0.4f;
        const float WakeSeconds = 1.5f;

        Building building;
        Transform graphics;
        Vector3 restScale;
        GameObject rooftop;
        float phase;
        float liveliness;

        public static void Begin(Building building)
        {
            var graphics = building.transform.Find("Graphics");
            var facade = graphics != null ? graphics.Find("Building") : null;
            if (building.GetComponent<BuildingLife>() != null || facade == null
                || !facade.TryGetComponent<SpriteRenderer>(out var wall) || !IsLively(building, wall))
                return;
            var life = building.gameObject.AddComponent<BuildingLife>();
            life.building = building;
            life.graphics = graphics;
            life.restScale = graphics.localScale;
            life.phase = Random.value * 2f * Mathf.PI;
            life.rooftop = Rooftop.Furnish(building, wall);
            if (building is Building_Normal_Service and not Building_Normal_Service_Bank)
                SignLights.Mount(wall, building.GetComponent<RowDepthStyle>());
        }

        static bool IsLively(Building building, SpriteRenderer wall) =>
            building is Building_Normal_Residence or Building_Normal_Service or Building_PublicService
                && building is not Building_PublicService_MissileSilo
            || wall.sprite != null && wall.sprite.name == SmokeStacks.Artwork;

        public static bool IsOccupied(Building building) =>
            building is Building_PublicService || building.PeopleInside.Count > 0;

        void OnEnable() => Building.OnDestroyed += CollapseWith;

        void OnDisable() => Building.OnDestroyed -= CollapseWith;

        void LateUpdate()
        {
            liveliness = Mathf.MoveTowards(liveliness, IsOccupied(building) ? 1f : 0f, Time.deltaTime / WakeSeconds);
            var breath = liveliness * Mathf.Sin(Time.time * BreathsPerSecond * 2f * Mathf.PI + phase);
            graphics.localScale = Vector3.Scale(restScale, new Vector3(1f - Pinch * breath, 1f + Rise * breath, 1f));
        }

        void CollapseWith(GameObject destroyed)
        {
            if (destroyed != gameObject)
                return;
            graphics.localScale = restScale;
            if (rooftop != null)
                Destroy(rooftop);
            enabled = false;
        }
    }
}
