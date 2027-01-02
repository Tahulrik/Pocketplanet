using UnityEngine;
using UnityEngine.UI;

/// <summary>The points the player has, with the most there is room for on a line of its own.</summary>
internal sealed class PointsCounter
{
    const int AmountSize = 60;
    const int LimitSize = 32;
    const int SmallestSize = 20;
    const float AmountHeight = 66f;
    const float AmountLift = 18f;
    const float LimitDrop = -46f;

    readonly Text amount;
    readonly Text limit;

    internal PointsCounter(Text amount)
    {
        this.amount = amount;
        var place = amount.rectTransform;
        place.sizeDelta = new Vector2(place.sizeDelta.x, AmountHeight);
        place.anchoredPosition += Vector2.up * AmountLift;
        Fit(amount, AmountSize);
        amount.color = HudFrame.Ink;
        limit = HouseWidgets.Label(place, "", LimitSize, HudFrame.Slate, LimitDrop);
        limit.name = "Most points";
        Fit(limit, LimitSize);
    }

    static void Fit(Text text, int size)
    {
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = SmallestSize;
        text.resizeTextMaxSize = size;
    }

    internal void Show(int points, int most)
    {
        amount.text = points.ToString();
        limit.text = $"max {most}";
    }

    internal void ShowUnlimited()
    {
        amount.text = "∞";
        limit.text = "no max";
    }
}
