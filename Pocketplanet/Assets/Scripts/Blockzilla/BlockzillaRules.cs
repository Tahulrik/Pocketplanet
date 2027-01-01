/// <summary>Everything to tune about what Blockzilla breaks. Most buildings have 50 to 100 health, Blockman has 100.</summary>
internal static class BlockzillaRules
{
	internal const float StepOnBuilding = 2f;
	internal const float Slam = 16f;
	internal const float TailSweep = 12f;
	internal const float Lightning = 12f;
	internal const float Fireball = 8f;

	internal const float WeakestHit = 14f;
	internal const float HardestHit = 33f;
	internal const float SecondsUntilHit = .6f;

	/// <summary>How far from a house he stops to attack it.</summary>
	internal const float StandOff = 1.2f;
	internal const float HouseAttackSeconds = 4f;
	/// <summary>The longest of his attacks. He finishes one before he turns or walks on.</summary>
	internal const float StrikeSeconds = 1.3f;
	/// <summary>A house that this many attacks in a row leave unharmed bores him.</summary>
	internal const int Patience = 4;
}
