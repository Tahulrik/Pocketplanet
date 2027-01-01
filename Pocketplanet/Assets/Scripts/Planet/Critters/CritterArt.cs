using UnityEngine;

namespace PocketPlanet.Planet
{
    // All animals share one picture, so a whole flock is drawn in a few batches. AgentScripts/make-critter-art.py draws it.
    internal static class CritterArt
    {
        const int Cell = 16;
        const int Poses = 6;
        const float PixelsPerUnit = 90f;
        static readonly Vector2 Feet = new Vector2(0.4f, 0f);
        static Sprite[] sprites;

        public static Sprite Get(int row, CritterPose pose)
        {
            if (sprites == null || sprites[0] == null)
                sprites = Cut(Resources.Load<Texture2D>("Critters"));
            return sprites[row * Poses + (int)pose];
        }

        static Sprite[] Cut(Texture2D picture)
        {
            int rows = picture.height / Cell;
            var cut = new Sprite[rows * Poses];
            for (int i = 0; i < cut.Length; i++)
            {
                var cell = new Rect(i % Poses * Cell, picture.height - (i / Poses + 1) * Cell, Cell, Cell);
                cut[i] = Sprite.Create(picture, cell, Feet, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            return cut;
        }
    }
}
