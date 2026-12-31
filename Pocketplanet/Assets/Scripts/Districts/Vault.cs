using System;

internal sealed class Vault : BuriedBuilding
{
    internal const int Price = 5;

    public override int ActionState => HashCode.Combine(Standing, Health < MaxHealth);
}
