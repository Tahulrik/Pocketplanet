using UnityEngine;

namespace Buildings
{
    /// <summary>Opens the door of a building for as long as somebody holds it.</summary>
    [DisallowMultipleComponent]
    internal sealed class FrontDoor : MonoBehaviour
    {
        const float SwingSeconds = .3f;
        const float PassableOpenness = .7f;

        SpriteRenderer facade;
        WindowLights lights;
        DoorDrawing drawing;
        float openness;
        int holders;

        public Transform Wall => facade.transform;
        public int VisitorOrder => facade.sortingOrder + DoorDrawing.VisitorOrder;
        public bool IsPassable => openness >= PassableOpenness;
        FacadeMap Map => FacadeMap.For(facade.sprite.name);

        /// <summary>The middle of the doorstep, in the space of the wall.</summary>
        public Vector2 Step => (Vector2)facade.sprite.bounds.min + new Vector2(Map.Door.center.x, Map.Door.yMin);

        /// <summary>The door people can be seen using, if the building shows one.</summary>
        public static FrontDoor Seen(Building building)
        {
            if (building == null || building.IsAbandoned || HouseInterior.Observed == building)
                return null;
            var facade = building.Facade;
            if (facade == null || !facade.isVisible || facade.sprite == null || FacadeMap.For(facade.sprite.name) is not { DoorLeaves: > 0 })
                return null;
            return facade.TryGetComponent<FrontDoor>(out var door) ? door : Hang(building, facade);
        }

        static FrontDoor Hang(Building building, SpriteRenderer facade)
        {
            var door = facade.gameObject.AddComponent<FrontDoor>();
            door.facade = facade;
            door.lights = building.GetComponent<WindowLights>();
            door.drawing = new DoorDrawing(facade);
            return door;
        }

        public void Hold()
        {
            if (holders == 0 && openness == 0)
                CityAudio.Current?.At(CityCue.Door, transform.position, .13f, 4);
            holders++;
            enabled = true;
        }

        public void Release() => holders--;

        void LateUpdate()
        {
            openness = Mathf.MoveTowards(openness, holders > 0 ? 1f : 0f, Time.deltaTime / SwingSeconds);
            if (openness == 0f && holders <= 0)
            {
                drawing.Clear();
                enabled = false;
                return;
            }
            if (Map is { DoorLeaves: > 0 } map)
                drawing.Draw(map, Mathf.SmoothStep(0f, 1f, openness), lights != null && lights.DoorIsLit);
        }
    }
}
