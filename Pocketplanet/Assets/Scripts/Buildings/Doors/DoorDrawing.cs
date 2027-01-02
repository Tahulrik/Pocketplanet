using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // The dark hall behind a door and its leaves, cut from the door that is painted on the facade.
    internal sealed class DoorDrawing
    {
        const float Frame = .01f;
        const int HallOrder = 3, LeafOrder = 5, GlassOrder = 6;
        static readonly Color DarkHall = new Color32(24, 29, 52, 255);
        static readonly Color LitHall = new Color32(128, 84, 62, 255);

        readonly SpriteRenderer facade;
        readonly EffectMesh hall;
        readonly PictureMesh wood;
        readonly PictureMesh glass;

        /// <summary>Somebody in the doorway stands in front of the hall and behind the leaves.</summary>
        public const int VisitorOrder = 4;

        public DoorDrawing(SpriteRenderer facade)
        {
            this.facade = facade;
            hall = EffectMesh.Create(facade.transform, "Door hall", facade.sortingOrder + HallOrder);
            hall.gameObject.layer = facade.gameObject.layer;
            wood = PictureMesh.Create(facade, "Door leaves", facade.sharedMaterial, facade.sortingOrder + LeafOrder);
            glass = PictureMesh.Create(facade, "Door glass", Resources.Load<Material>("WindowGlass"), facade.sortingOrder + GlassOrder);
        }

        public void Draw(FacadeMap map, float openness, bool lit)
        {
            var inside = Shrink(map.Door);
            DrawHall(inside, lit);
            wood.Use(facade.sprite);
            glass.Use(facade.sprite);
            float width = inside.width / map.DoorLeaves;
            for (int i = 0; i < map.DoorLeaves; i++)
                DrawLeaf(new Rect(inside.x + i * width, inside.y, width, inside.height), i > 0, map.Glass[0], openness, lit);
            Present();
        }

        public void Clear() => Present();

        void DrawHall(Rect inside, bool lit)
        {
            Vector2 corner = facade.sprite.bounds.min;
            var min = corner + inside.min;
            var max = corner + inside.max;
            var color = (lit ? LitHall : DarkHall) * facade.color;
            hall.Quad(min, new Vector2(max.x, min.y), max, new Vector2(min.x, max.y), color);
        }

        void DrawLeaf(Rect leaf, bool hingedRight, Rect pane, float openness, bool lit)
        {
            var shape = new LeafShape(leaf, hingedRight, openness);
            wood.Add(leaf, shape, facade.color);
            var tint = facade.color;
            tint.a = lit ? 1f : 0f;
            glass.Add(Rect.MinMaxRect(leaf.xMin, Mathf.Max(leaf.yMin, pane.yMin), leaf.xMax, leaf.yMax), shape, tint);
        }

        void Present()
        {
            hall.Present();
            wood.Present();
            glass.Present();
        }

        static Rect Shrink(Rect door) =>
            Rect.MinMaxRect(door.xMin + Frame, door.yMin + Frame, door.xMax - Frame, door.yMax - Frame);
    }
}
