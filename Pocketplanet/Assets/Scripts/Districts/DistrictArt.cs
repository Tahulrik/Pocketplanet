using UnityEngine;

internal static class DistrictArt
{
    static readonly Sprite[] sprites = new Sprite[16];

    internal static Sprite Tile(int index)
    {
        if (sprites[index] == null)
        {
            var atlas = Resources.Load<Texture2D>("Districts");
            var rect = new Rect(index % 4 * 160, (3 - index / 4) * 96, 160, 96);
            sprites[index] = Sprite.Create(atlas, rect, Vector2.one * .5f, 160, 0, SpriteMeshType.FullRect);
        }
        return sprites[index];
    }
}
