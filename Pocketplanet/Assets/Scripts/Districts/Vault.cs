using System;
using Buildings;

internal sealed class Vault : BuriedBuilding
{
    internal const int Price = 5;

    protected override float BuildSeconds => WorkTimes.Vault;
    public override int ActionState => HashCode.Combine(Standing, Health < MaxHealth, Level, CanGrow);
    /// <summary>How many points fit in.</summary>
    internal int Room => RoomAt(Level);
    internal static int RoomAt(int level) => LevelRules.At(BuriedRules.VaultRoom, level);
    internal override string NextBenefit => $"Room for {RoomAt(Level + 1) - Room} more points on a new floor";
}
