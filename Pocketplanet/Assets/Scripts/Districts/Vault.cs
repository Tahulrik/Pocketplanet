using System;
using Buildings;

internal sealed class Vault : BuriedBuilding
{
    internal const int Price = 5;

    protected override float BuildSeconds => WorkTimes.Vault;
    public override int ActionState => HashCode.Combine(Standing, Health < MaxHealth);
}
