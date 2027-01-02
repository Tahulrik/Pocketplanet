using UnityEngine;

/// <summary>Picks how Blockman flies at his opponent next. Every move lands a punch each time it crosses the opponent's middle.</summary>
internal sealed class BlockmanAttacks
{
    const float Blend = .12f;
    static readonly Move[] Moves =
    {
        new("Citizen_Executing Action", circles: true),
        new("Blockman_Tornado", circles: true),
        new("Blockman_Meteor", circles: false),
        new("Blockman_Uppercut", circles: false),
        new("Blockman_Flurry", circles: false)
    };

    readonly Animator body;
    readonly BlockmanDepth depth;
    readonly ShuffledOrder order = new(Moves.Length);

    public BlockmanAttacks(Animator body, BlockmanDepth depth)
    {
        this.body = body;
        this.depth = depth;
    }

    public void Strike()
    {
        var move = Moves[order.Next()];
        depth.Circles = move.Circles;
        body.CrossFadeInFixedTime(move.State, Blend, 0, 0f);
    }

    readonly struct Move
    {
        public readonly int State;
        public readonly bool Circles;

        public Move(string state, bool circles)
        {
            State = Animator.StringToHash(state);
            Circles = circles;
        }
    }
}
