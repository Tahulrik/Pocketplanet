using UnityEngine;

internal static class VaultArt
{
    const int PixelsPerUnit = 160;
    static Sprite room, cellar, stacks, bars;

    internal static Sprite Room => room != null ? room : room = Load("Room");
    internal static Sprite Cellar => cellar != null ? cellar : cellar = Load("Cellar");
    internal static Sprite Stacks => stacks != null ? stacks : stacks = Load("Stacks");
    internal static Sprite Bars => bars != null ? bars : bars = Load("Bars");

    static Sprite Load(string name)
    {
        var picture = Resources.Load<Texture2D>("Vaults/" + name);
        return Sprite.Create(picture, new Rect(0, 0, picture.width, picture.height), Vector2.one * .5f, PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }
}
