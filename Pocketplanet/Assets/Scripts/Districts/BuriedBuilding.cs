using System;
using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A room under the street, placed wherever the ground is free.</summary>
internal abstract partial class BuriedBuilding : Damageable, IPlanetOccupant, ILandmark, IBuried
{
    internal const float Width = 1.08f;
    internal const float Depth = .57f;
    const float ArtWidth = .93f;
    const float ArtHeight = .56f;

    public PlanetCoord Foot => new(Arc, ArtHeight / 2 - Depth - Size.y);
    public Vector2 Size => new(ArtWidth, ArtHeight + (Level - 1) * BuriedFloor.Height);
    /// <summary>What every level above the first digs below the room.</summary>
    internal static Vector2 FloorSize => new(ArtWidth, BuriedFloor.Height);
    internal static float DepthOfFloor(int level) => Depth + ArtHeight / 2 + (level - 1.5f) * BuriedFloor.Height;
    public abstract int ActionState { get; }
    public string Id => GetEntityId().ToString();
    public OccupantKind Kind => OccupantKind.Building;
    public IReadOnlyCollection<string> Tags => Array.Empty<string>();
    internal float Arc { get; private set; }
    internal bool Standing => !HasCollapsed && !IsUnderConstruction;
    internal event Action<BuriedBuilding> Collapsed;
    internal event Action Restored;

    internal void Initialize(float arc)
    {
        Arc = arc;
        Health = MaxHealth;
    }

    protected override void Start() { }

    public override void TakeDamage(float amount)
    {
        if (!Standing || amount <= 0 || GodMode.Protects(this))
            return;
        Health = Mathf.Max(0, Health - amount);
        if (Standing)
            return;
        LoseLevels();
        Collapsed?.Invoke(this);
    }

    internal bool Repair()
    {
        if (Health >= MaxHealth)
            return false;
        if (HasCollapsed)
            LoseFurnishings();
        Health = MaxHealth;
        Restored?.Invoke();
        return true;
    }

    protected virtual void LoseFurnishings() { }
}
