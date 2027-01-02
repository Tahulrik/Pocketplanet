using UnityEngine;

/// <summary>The view that shows a stretch of curved ground with its buildings, clear of the menus above and below.</summary>
internal readonly struct OverviewFit
{
    const float SideMargin = 1f;
    const float AboveStreet = 3.5f;
    const float BelowStreet = 1.2f;
    const float ShareWithoutMenus = .62f;

    public readonly float Ortho;
    public readonly float Height;

    OverviewFit(float ortho, float height)
    {
        Ortho = ortho;
        Height = height;
    }

    public static OverviewFit Around(float reach, float radius, float aspect)
    {
        float angle = Mathf.Min(reach / radius, Mathf.PI / 2f);
        float halfWidth = radius * Mathf.Sin(angle) + SideMargin;
        float lowest = -radius * (1f - Mathf.Cos(angle)) - BelowStreet;
        // A camera below the street opens the underground.
        float height = Mathf.Max(0f, (AboveStreet + lowest) / 2f);
        float halfHeight = Mathf.Max(AboveStreet - height, height - lowest);
        return new OverviewFit(Mathf.Max(halfWidth / aspect, halfHeight / ShareWithoutMenus), height);
    }
}
