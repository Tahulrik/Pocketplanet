using System.Collections.Generic;

/// <summary>All buried buildings of one kind.</summary>
internal class BuriedYard<T> where T : BuriedBuilding
{
    readonly BuriedGround ground;
    readonly string title;
    readonly List<T> rooms = new();

    internal BuriedYard(BuriedGround ground, string title)
    {
        this.ground = ground;
        this.title = title;
    }

    internal IReadOnlyList<T> All => rooms;

    internal T Build(float arc)
    {
        var room = ground.Dig<T>(title, arc);
        if (room != null)
            rooms.Add(room);
        return room;
    }

    internal void Remove(T room)
    {
        if (rooms.Remove(room))
            ground.Fill(room);
    }

    internal void Dispose()
    {
        while (rooms.Count > 0)
            Remove(rooms[rooms.Count - 1]);
    }
}
