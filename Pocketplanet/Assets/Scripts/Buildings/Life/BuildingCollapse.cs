using UnityEngine;

namespace Buildings
{
    // A demolished building comes down floor by floor: each floor drops faster than the last and jolts the rest when it lands.
    [DisallowMultipleComponent]
    internal sealed class BuildingCollapse : MonoBehaviour
    {
        const float GiveWaySeconds = .25f;
        const float SecondsPerRootHeight = 1.25f;
        const float FloorHeight = .2f;
        const int FewestFloors = 4;
        const int MostFloors = 8;
        const float LargestLean = 5f;
        const float Jolt = 2.5f;
        const float JoltSeconds = .18f;

        Transform wall;
        Vector3 standing;
        CollapseRubble rubble;
        float height;
        float fallSeconds;
        float lean;
        float age;
        float landedAt;
        int floors;
        int landed;

        public static void Begin(Building building)
        {
            var facade = building.Facade;
            if (building.TryGetComponent<Animator>(out var animator))
                animator.enabled = false;
            foreach (var body in building.GetComponentsInChildren<Collider>())
                body.enabled = false;
            var collapse = building.gameObject.AddComponent<BuildingCollapse>();
            collapse.wall = facade.transform;
            collapse.standing = facade.transform.localPosition;
            collapse.height = HeightOf(facade.transform);
            collapse.floors = Mathf.Clamp(Mathf.RoundToInt(collapse.height / FloorHeight), FewestFloors, MostFloors);
            collapse.fallSeconds = SecondsPerRootHeight * Mathf.Sqrt(collapse.height);
            collapse.lean = Random.value < .5f ? -LargestLean : LargestLean;
            collapse.rubble = CollapseRubble.Create(building.transform, facade);
        }

        // Signs and other things on the roof go down with the wall.
        static float HeightOf(Transform wall)
        {
            float top = 0f;
            foreach (var part in wall.GetComponentsInChildren<SpriteRenderer>())
                if (part.sprite != null)
                    top = Mathf.Max(top, wall.parent.InverseTransformPoint(part.transform.TransformPoint(part.sprite.bounds.max)).y);
            return top;
        }

        void Update()
        {
            age += Time.deltaTime;
            float progress = Mathf.Clamp01((age - GiveWaySeconds) / fallSeconds);
            // Free fall: the n-th floor lands at the square root of its share of the height.
            int down = Mathf.Min(floors, Mathf.FloorToInt(progress * progress * floors + .0001f));
            while (landed < down)
                Land();
            float fallen = (down + DropOfNextFloor(progress, down)) / floors;
            wall.localPosition = standing + Vector3.down * (fallen * height);
            wall.localRotation = Quaternion.Euler(0f, 0f, lean * fallen + Shake());
            if (progress < 1f)
                return;
            var ruins = wall.parent != transform ? wall.parent : wall;
            ruins.gameObject.SetActive(false);
            enabled = false;
        }

        float DropOfNextFloor(float progress, int down)
        {
            if (down >= floors)
                return 0f;
            float share = Mathf.InverseLerp(Mathf.Sqrt((float)down / floors), Mathf.Sqrt((down + 1f) / floors), progress);
            return share * share;
        }

        void Land()
        {
            landed++;
            landedAt = age;
            rubble.Throw(height * (1f - (float)landed / floors));
        }

        float Shake()
        {
            if (landed == 0)
                return Mathf.Sin(age * 70f) * .8f * Mathf.Clamp01(age / GiveWaySeconds);
            float since = (age - landedAt) / JoltSeconds;
            float side = landed % 2 == 0 ? 1f : -1f;
            return since >= 1f ? 0f : side * Jolt * Mathf.Sin(since * Mathf.PI) * (1f - since);
        }
    }
}
