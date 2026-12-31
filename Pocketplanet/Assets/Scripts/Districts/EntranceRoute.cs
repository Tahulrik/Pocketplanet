using System.Collections.Generic;
using Buildings;

/// <summary>One finished entrance and the bunkers people can get to from it, nearest first.</summary>
internal sealed class EntranceRoute
{
    internal BunkerEntrance Entrance { get; }
    internal float Arc { get; }
    internal bool Open { get; }
    /// <summary>The bunkers its own stairs and corridors lead to.</summary>
    internal IReadOnlyList<Bunker> Leads { get; }
    /// <summary>Those, and every bunker joined to them by open tunnels.</summary>
    internal IReadOnlyList<Bunker> Reached { get; }

    internal EntranceRoute(BunkerEntrance entrance, float arc, IReadOnlyList<Bunker> leads, IReadOnlyList<Bunker> reached)
    {
        Entrance = entrance;
        Arc = arc;
        Open = entrance.Open;
        Leads = leads;
        Reached = reached;
    }

    internal bool Reaches(Bunker bunker)
    {
        for (int i = 0; i < Reached.Count; i++)
            if (Reached[i] == bunker)
                return true;
        return false;
    }
}
