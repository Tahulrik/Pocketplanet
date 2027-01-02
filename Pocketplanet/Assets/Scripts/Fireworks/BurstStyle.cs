using UnityEngine;

/// <summary>How one kind of firework opens, hangs and fades. Lengths are shares of its size, times are seconds.</summary>
internal sealed class BurstStyle
{
    static readonly Color White = new(1f, .97f, .88f);
    static readonly Color Gold = new(1f, .76f, .3f);
    static readonly Color Ember = new(.95f, .42f, .16f);
    static readonly Color Red = new(1f, .25f, .27f);
    static readonly Color Pink = new(1f, .45f, .75f);
    static readonly Color Violet = new(.68f, .42f, 1f);
    static readonly Color Blue = new(.3f, .6f, 1f);
    static readonly Color Cyan = new(.4f, .95f, 1f);
    static readonly Color Green = new(.38f, .95f, .42f);
    static readonly (Color, Color)[] Pairs =
    {
        (Red, Gold), (Blue, Cyan), (Green, Gold), (Violet, Pink), (Pink, Gold), (Cyan, Violet), (Gold, Red)
    };

    internal int Sparks { get; private set; }
    internal float Seconds { get; private set; }
    /// <summary>How soon the air stops the sparks.</summary>
    internal float Drag { get; private set; }
    internal float Fall { get; private set; }
    internal float TrailSeconds { get; private set; }
    internal int TrailSteps { get; private set; }
    internal float SparkSize { get; private set; } = .05f;
    /// <summary>From this share of its life on, the sparks flicker.</summary>
    internal float FlickersFrom { get; private set; } = 1f;
    /// <summary>The share of sparks that form a tilted ring around the ball.</summary>
    internal float RingShare { get; private set; }
    /// <summary>The share of sparks that form a smaller ball inside, in the second colour.</summary>
    internal float CoreShare { get; private set; }
    internal Color First { get; private set; }
    internal Color Last { get; private set; }

    /// <summary>A full ball with a smaller one of another colour inside.</summary>
    static BurstStyle Peony() => new()
        { Sparks = 130, Seconds = 2f, Drag = 3.2f, Fall = .3f, TrailSeconds = .22f, TrailSteps = 5, SparkSize = .06f, CoreShare = .35f };

    /// <summary>A ball of long streaks.</summary>
    static BurstStyle Chrysanthemum() => new() { Sparks = 54, Seconds = 2.3f, Drag = 2.5f, Fall = .4f, TrailSeconds = .5f, TrailSteps = 10, FlickersFrom = .7f };

    /// <summary>Gold that hangs in the air and rains down.</summary>
    static BurstStyle Willow() => new()
        { Sparks = 42, Seconds = 3.4f, Drag = 2.1f, Fall = .75f, TrailSeconds = .95f, TrailSteps = 14, SparkSize = .045f, FlickersFrom = .5f, First = Gold, Last = Ember };

    /// <summary>A few thick arms that bend down.</summary>
    static BurstStyle Palm() => new() { Sparks = 13, Seconds = 2.3f, Drag = 2.2f, Fall = .8f, TrailSeconds = .7f, TrailSteps = 14, SparkSize = .09f };

    /// <summary>A small ball in a tilted ring.</summary>
    static BurstStyle Saturn() => new() { Sparks = 84, Seconds = 2f, Drag = 3.2f, Fall = .25f, TrailSeconds = .18f, TrailSteps = 4, SparkSize = .06f, RingShare = .45f };

    /// <summary>A ball that ends in white glitter.</summary>
    static BurstStyle Crackle() => new()
        { Sparks = 130, Seconds = 2.3f, Drag = 3f, Fall = .35f, TrailSeconds = .14f, TrailSteps = 3, SparkSize = .06f, FlickersFrom = .35f, Last = White };

    static readonly System.Func<BurstStyle>[] Kinds = { Peony, Chrysanthemum, Willow, Palm, Saturn, Crackle };

    internal static BurstStyle Any() => Kinds[Random.Range(0, Kinds.Length)]().Coloured();

    internal static BurstStyle Small() => Peony().Coloured();

    BurstStyle Coloured()
    {
        var (first, last) = Pairs[Random.Range(0, Pairs.Length)];
        First = First == default ? first : First;
        Last = Last == default ? last : Last;
        return this;
    }
}
