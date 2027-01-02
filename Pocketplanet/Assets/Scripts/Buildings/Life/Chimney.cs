using UnityEngine;

namespace Buildings
{
    // Smokes while somebody is home.
    internal sealed class Chimney : RooftopPiece
    {
        static readonly Color Brick = new Color32(94, 108, 138, 255);
        static readonly Color Shade = new Color32(66, 78, 108, 255);
        static readonly Color Cap = new Color32(42, 50, 78, 255);

        Smoke smoke;

        protected override void Assemble(SpriteRenderer facade)
        {
            Block("Bricks", new Vector2(0f, 0.01f), new Vector2(0.06f, 0.14f), Brick);
            Block("Shade", new Vector2(0.02f, 0.01f), new Vector2(0.02f, 0.14f), Shade);
            Block("Cap", new Vector2(0f, 0.09f), new Vector2(0.08f, 0.02f), Cap);
            smoke = new Smoke(transform, Vector2.up * 0.1f, facade, OrderBehind(facade), 1f, 1.6f);
        }

        protected override void Animate() => smoke.Update(BuildingLife.IsOccupied(Owner), Tint);
    }
}
