using UnityEngine;
using UnityEngine.UI;

/// <summary>A low floor below a buried room, which comes with a level.</summary>
internal sealed class BuriedFloor
{
    internal const float Height = PixelHeight * Scale / Units;
    const float Units = 1000;
    const float Scale = 5.8125f;
    const float PixelHeight = 34;
    const float RoomHeight = 560;

    readonly Image image;

    /// <param name="level">The level that brings it.</param>
    internal BuriedFloor(RectTransform room, Sprite art, int level) =>
        image = HouseWidgets.Panel(room, "Floor", 0, -RoomHeight / 2 - (level - 1.5f) * Height * Units,
            art.rect.width * Scale, art.rect.height * Scale, Color.white, art);

    /// <summary>Something in it that fills up from the left, such as gold.</summary>
    internal Image Fill(Sprite art, Vector2 centre)
    {
        var fill = HouseWidgets.Panel(image.rectTransform, "Fill", centre.x * Scale, centre.y * Scale,
            art.rect.width * Scale, art.rect.height * Scale, Color.white, art);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        return fill;
    }

    internal RectTransform Root => image.rectTransform;
}
