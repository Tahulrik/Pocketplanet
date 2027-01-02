/// <summary>A building that can turn up by itself, and what the player is told about it.</summary>
internal sealed class Arrival
{
    internal string Prefab { get; }
    internal string Title { get; }
    internal string Detail { get; }

    internal System.Action<Buildings.Building> Configure { get; }

    internal Arrival(string prefab, string title, string detail, System.Action<Buildings.Building> configure = null)
    {
        Prefab = prefab;
        Title = title;
        Detail = detail;
        Configure = configure;
    }

    internal string Path => "Buildings/Landmarks/" + Prefab;
}
