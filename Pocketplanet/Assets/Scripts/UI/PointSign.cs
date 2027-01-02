/// <summary>Stands for the build points in a text. Every PointLabel draws the coin there.</summary>
internal static class PointSign
{
    /// <summary>A space as wide as the letters are high, so the coin fits in it.</summary>
    internal const char Mark = '\u2003';

    internal static string Amount(int points) => $"{points}{Mark}";

    internal static string Change(int points) => $"{points:+0;-0}{Mark}";
}
