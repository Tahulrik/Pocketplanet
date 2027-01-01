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
        float halfHeight = (AboveStreet - lowest) / 2f;
        return new OverviewFit(Mathf.Max(halfWidth / aspect, halfHeight / ShareWithoutMenus), (AboveStreet + lowest) / 2f);
    }
}
