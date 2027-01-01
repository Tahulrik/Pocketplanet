using UnityEngine;

/// <summary>The points as gold, moving slowly to what the player has. The bank's vault fills first, then the others as they were built.</summary>
internal sealed class GoldPile
{
    const float PointsPerSecond = 2f;

    readonly GameHandler game;
    readonly VaultYard yard;
    float shown = -1;

    internal GoldPile(GameHandler game, VaultYard yard)
    {
        this.game = game;
        this.yard = yard;
    }

    internal int Bars => Mathf.RoundToInt(shown);
    /// <summary>A bigger bank has the same shelves, so its bars are worth more.</summary>
    internal int BarsInBank => Mathf.CeilToInt(Mathf.Clamp01(Bars / (float)game.Treasury.BaseRoom) * Treasury.BankRoom);

    internal void Move(float seconds)
    {
        int capacity = game.Treasury.Capacity;
        float target = Mathf.Min(game.gamePoints, capacity);
        shown = shown < 0 ? target : Mathf.Min(capacity, Mathf.MoveTowards(shown, target, PointsPerSecond * seconds));
    }

    internal int BarsIn(Vault vault) =>
        vault.Standing ? Mathf.Clamp(Bars - game.Treasury.BaseRoom - yard.StandingBefore(vault) * Treasury.VaultRoom, 0, Treasury.VaultRoom) : 0;
}
