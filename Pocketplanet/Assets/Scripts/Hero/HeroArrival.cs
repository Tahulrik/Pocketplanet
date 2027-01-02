using System.Collections.Generic;
using UnityEngine;

/// <summary>Brings Blockman and Blockwoman, and keeps both roles filled from then on. They are the greatest reward in the game.</summary>
internal sealed class HeroArrival : MonoBehaviour, IHappinessEvent
{
    const float CheckSeconds = 5f;

    /// <summary>Tests switch it off, so that nobody turns up in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    float untilCheck = CheckSeconds;

    public bool HasHappened { get; private set; }

    public bool TryBegin()
    {
        if (HasHappened)
            return false;
        Begin();
        return true;
    }

    public void Begin()
    {
        HasHappened = true;
        FillRoles();
    }

    void Update()
    {
        if (!IsOn || !HasHappened || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += CheckSeconds;
        FillRoles();
    }

    internal void Save(Saving.SavedValues to) => to.Set("earned", HasHappened);

    internal void Load(Saving.SavedValues from)
    {
        if (from.Flag("earned"))
            Begin();
    }

    static void FillRoles()
    {
        var arrived = new List<HeroIdentity>();
        while (HeroIdentity.Choose() is { } hero)
            arrived.Add(hero);
        if (arrived.Count > 0 && !Saving.CitySaver.IsLoading)
        {
            EventJingles.Play(Jingle.Hero);
            ArrivalNotice.Show(null, arrived.Count == 1 ? arrived[0].Title + " is among us" : "Two heroes are among us",
                "Watch who changes during a disaster");
        }
    }
}
