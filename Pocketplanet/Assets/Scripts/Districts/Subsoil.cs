using UnityEngine;

internal static class Subsoil
{
    static Sprite soil;

    internal static Sprite Disc
    {
        get
        {
            if (soil == null)
                soil = Generate();
            return soil;
        }
    }

    static Sprite Generate()
    {
        const int size = 768;
        var pixels = new Color32[size * size];
        var random = new System.Random(32);
        var colors = new Color32[] {
            new(117,79,59,255), new(95,63,53,255), new(75,49,47,255),
            new(61,42,45,255), new(48,35,43,255), new(37,31,43,255)
        };
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x - size / 2f, dy = y - size / 2f;
            float depth = size / 2f - Mathf.Sqrt(dx * dx + dy * dy);
            if (depth < 0)
                continue;
            int band = depth < 5 ? 0 : depth < 12 ? 1 : depth < 29 ? 2 : depth < 55 ? 3 : depth < 89 ? 4 : 5;
            var color = colors[band];
            int shade = random.Next(16);
            int add = shade == 0 ? 13 : shade == 1 ? -11 : 0;
            pixels[y * size + x] = new Color32((byte)(color.r + add), (byte)(color.g + add), (byte)(color.b + add), 255);
        }
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0,0,size,size), Vector2.one * .5f, size, 0, SpriteMeshType.FullRect);
    }
}
