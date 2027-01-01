using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The earth behind everything underground. It follows the same mood as the surface: lava when bad, crystals when good.</summary>
internal sealed class Subsoil : IWorldMoodEffect
{
    const int Size = 768;
    const int Seed = 32;
    static readonly int PatternId = Shader.PropertyToID("_Pattern");
    static readonly int PaletteId = Shader.PropertyToID("_Palette");
    static readonly int MoodId = Shader.PropertyToID("_Mood");

    readonly Material material;
    readonly Texture2D pattern;
    readonly Texture2D palette;
    readonly WorldMoodController mood;

    internal Subsoil(Image earth, WorldMoodController mood)
    {
        this.mood = mood;
        pattern = CreatePattern();
        palette = SubsoilPalette.BuildTexture();
        material = new Material(Resources.Load<Material>("PlanetSubsoil"));
        material.SetTexture(PatternId, pattern);
        material.SetTexture(PaletteId, palette);
        earth.material = material;
        if (mood != null)
            mood.Register(this);
    }

    public void Apply(float value) => material.SetFloat(MoodId, value);

    internal void Dispose()
    {
        if (mood != null)
            mood.Unregister(this);
        Object.Destroy(material);
        Object.Destroy(pattern);
        Object.Destroy(palette);
    }

    static Texture2D CreatePattern()
    {
        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, name = "Subsoil" };
        texture.SetPixels32(SubsoilPattern.Generate(Size, Seed).Pack());
        texture.Apply(false, true);
        return texture;
    }
}
