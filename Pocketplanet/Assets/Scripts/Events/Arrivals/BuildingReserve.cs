using System;
using System.Collections.Generic;

/// <summary>Special buildings that came when there was no space. They wait in the Build menu until the player has a place for them.</summary>
internal sealed class BuildingReserve
{
    readonly Dictionary<string, int> waiting = new();

    internal event Action Changed;

    internal IEnumerable<KeyValuePair<string, int>> All => waiting;

    internal int CountOf(string prefab) => waiting.TryGetValue(prefab, out int count) ? count : 0;

    internal void Add(string prefab, int count = 1)
    {
        if (count <= 0)
            return;
        waiting[prefab] = CountOf(prefab) + count;
        Changed?.Invoke();
    }

    /// <summary>Uses one up, if there is one.</summary>
    internal void Take(string prefab)
    {
        int left = CountOf(prefab) - 1;
        if (left < 0)
            return;
        if (left == 0)
            waiting.Remove(prefab);
        else
            waiting[prefab] = left;
        Changed?.Invoke();
    }
}
