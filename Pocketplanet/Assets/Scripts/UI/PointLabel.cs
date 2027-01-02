using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A text that draws the coin of the build points over each PointSign.Mark.</summary>
internal sealed class PointLabel : Text
{
    const float LineHeight = 1.15f;
    const float CoinSize = .92f;
    static Sprite coin;

    readonly List<Image> coins = new();

    internal static Sprite Coin => coin != null ? coin : coin = BuildingIcons.Menu("Points");

    int Marks => text.Count(letter => letter == PointSign.Mark);

    public override string text
    {
        get => base.text;
        set
        {
            base.text = value;
            while (coins.Count < Marks)
                coins.Add(CreateCoin());
            ShowCoins();
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        ShowCoins();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        foreach (var image in coins)
            if (image != null)
                image.enabled = false;
    }

    void ShowCoins()
    {
        int needed = isActiveAndEnabled ? Marks : 0;
        for (int i = 0; i < coins.Count; i++)
            coins[i].enabled = i < needed;
    }

    Image CreateCoin()
    {
        var image = OverlayFactory.CreateImage(transform, "Points", Coin, Vector2.one, Color.white);
        image.raycastTarget = false;
        return image;
    }

    protected override void OnPopulateMesh(VertexHelper toFill)
    {
        base.OnPopulateMesh(toFill);
        if (coins.Count > 0)
            PlaceCoins();
    }

    // Only moves and scales them: a new size would ask for another rebuild in the middle of this one.
    void PlaceCoins()
    {
        var letters = cachedTextGenerator.characters;
        float unit = 1f / pixelsPerUnit;
        float size = resizeTextForBestFit ? cachedTextGenerator.fontSizeUsedForBestFit * unit : fontSize;
        for (int i = 0, next = 0; i < text.Length && next < coins.Count; i++)
        {
            if (text[i] != PointSign.Mark)
                continue;
            var place = coins[next++].rectTransform;
            bool visible = i < letters.Count;
            place.localScale = visible ? Vector3.one * (size * CoinSize) : Vector3.zero;
            if (visible)
                place.localPosition = new Vector3((letters[i].cursorPos.x + letters[i].charWidth * .5f) * unit,
                    letters[i].cursorPos.y * unit - size * LineHeight * .5f);
        }
    }
}
