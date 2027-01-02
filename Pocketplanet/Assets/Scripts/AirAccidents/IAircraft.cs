using UnityEngine;

/// <summary>Something that flies over the city and can be hit there.</summary>
internal interface IAircraft
{
    /// <summary>Where it can be hit, or null on the ground and while it is already falling.</summary>
    Vector2? InTheAir { get; }

    /// <summary>Lightning or birds: it may survive that.</summary>
    void Strike();

    /// <summary>It crashes.</summary>
    void BringDown();
}
