using UnityEngine;

/// <summary>Picks how Blockzilla strikes next.</summary>
internal sealed class BlockzillaAttacks
{
    const float Blend = .1f;
    static readonly int[] Moves =
    {
        Animator.StringToHash("Blockzilla_Attack"),
        Animator.StringToHash("Blockzilla_Slam"),
        Animator.StringToHash("Blockzilla_TailSweep"),
        Animator.StringToHash("Blockzilla_Fireballs")
    };

    readonly Animator body;
    readonly ShuffledOrder order = new(Moves.Length);

    public BlockzillaAttacks(Animator body) => this.body = body;

    public void Strike() => body.CrossFadeInFixedTime(Moves[order.Next()], Blend);
}
