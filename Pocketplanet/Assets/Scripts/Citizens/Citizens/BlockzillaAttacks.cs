using UnityEngine;

/// <summary>Picks how Blockzilla strikes next: every attack once in a random order, and never the same one twice in a row.</summary>
internal sealed class BlockzillaAttacks
{
    const float Blend = .1f;

    readonly Animator body;
    readonly int[] moves =
    {
        Animator.StringToHash("Blockzilla_Attack"),
        Animator.StringToHash("Blockzilla_Slam"),
        Animator.StringToHash("Blockzilla_TailSweep"),
        Animator.StringToHash("Blockzilla_Fireballs")
    };
    int next;

    public BlockzillaAttacks(Animator body)
    {
        this.body = body;
        Swap(0, Random.Range(0, moves.Length));
        Shuffle();
    }

    public void Strike()
    {
        body.CrossFadeInFixedTime(moves[next], Blend);
        if (++next < moves.Length)
            return;
        next = 0;
        Swap(0, Random.Range(0, moves.Length - 1));
        Shuffle();
    }

    void Shuffle()
    {
        for (int i = moves.Length - 1; i > 1; i--)
            Swap(i, Random.Range(1, i + 1));
    }

    void Swap(int a, int b) => (moves[a], moves[b]) = (moves[b], moves[a]);
}
