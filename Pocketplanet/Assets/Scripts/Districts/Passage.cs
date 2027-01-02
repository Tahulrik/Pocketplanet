using System;
using System.Collections.Generic;
using PocketPlanet.Planet;

internal sealed class Passage : IPlanetOccupant
{
    internal Bunker A { get; }
    internal Bunker B { get; }
    internal ArcRange Gap { get; }
    internal bool Open { get; set; } = true;
    public string Id => A.Id + "-" + B.Id;
    public OccupantKind Kind => OccupantKind.Prop;
    public IReadOnlyCollection<string> Tags => Array.Empty<string>();

    internal Passage(Bunker a, Bunker b, ArcRange gap)
    {
        A = a;
        B = b;
        Gap = gap;
    }

    internal Bunker Other(Bunker from) => A == from ? B : B == from ? A : null;
}
