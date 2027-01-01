using System;
using Buildings;
using UnityEngine;

/// <summary>Powers the buildings around it for a while when the city has lost its power plant.</summary>
internal sealed partial class Generator : BuriedBuilding
{
    internal const int Price = 2;
    internal const float Reach = 6;
    internal const float FullTank = 90;

    protected override float BuildSeconds => WorkTimes.Generator;
    public override int ActionState => HashCode.Combine(Standing, Health < MaxHealth);
    internal float Fuel { get; private set; } = FullTank;
    internal bool CanSupply => Standing && Fuel > 0;

    internal void AddFuel(float seconds)
    {
        if (Standing)
            Fuel = Mathf.Clamp(Fuel + seconds, 0, FullTank);
    }

    protected override void LoseFurnishings() => Fuel = FullTank;
}
