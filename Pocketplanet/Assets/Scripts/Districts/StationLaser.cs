using UnityEngine;

/// <summary>The charge of one defense laser, and the meteor it waits for.</summary>
internal sealed class StationLaser
{
    internal const float RechargeSeconds = 120f;

    internal StationLaser(float charge) => Charge = charge;

    /// <summary>From 0 to 1.</summary>
    internal float Charge { get; private set; }
    internal MeteorImpact Target { get; set; }
    internal bool IsReady => Charge >= 1f;
    internal bool IsFree => IsReady && (Target == null || Target.isDestroyed);
    internal int SecondsLeft => Mathf.CeilToInt((1f - Charge) * RechargeSeconds);

    internal void Recharge(float seconds) => Charge = Mathf.Min(1f, Charge + seconds / RechargeSeconds);

    internal void Discharge()
    {
        Charge = 0f;
        Target = null;
    }
}
