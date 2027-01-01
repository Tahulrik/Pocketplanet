using UnityEngine;

/// <summary>Deals out every number below a count once in a random order, then again, never the same one twice in a row.</summary>
internal sealed class ShuffledOrder
{
    readonly int[] order;
    int next;

    public ShuffledOrder(int count)
    {
        order = new int[count];
        for (int i = 0; i < count; i++)
            order[i] = i;
        Deal(count);
    }

    public int Next()
    {
        if (next == order.Length)
            Deal(order.Length - 1);
        return order[next++];
    }

    // The last one dealt stays out of the running for the first place.
    void Deal(int candidates)
    {
        next = 0;
        Swap(0, Random.Range(0, candidates));
        for (int i = order.Length - 1; i > 1; i--)
            Swap(i, Random.Range(1, i + 1));
    }

    void Swap(int a, int b) => (order[a], order[b]) = (order[b], order[a]);
}
