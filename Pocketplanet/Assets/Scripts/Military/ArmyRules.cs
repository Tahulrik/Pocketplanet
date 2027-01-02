namespace Military
{
	/// <summary>Everything to tune about the military base. Strength is in health, of which Blockzilla has 100.</summary>
	internal static class ArmyRules
	{
		// A monster's hide keeps four fifths of every blow out.
		const float Hide = 5f;

		internal const float SoldierShot = .7f;
		internal const float SoldierReload = 1.2f;
		internal const float SoldierHealth = 25f;
		internal const float FarRange = 1.9f;
		internal const float NearRange = 1.35f;
		internal const float SafeRange = 1.65f;
		/// <summary>How much further than the service range they follow a monster they are fighting.</summary>
		internal const float Pursuit = 1f;

		internal const float TankShell = 4.5f;
		internal const int TankShells = 6;
		internal const float TankReload = 3f;
		internal const float TankSpeed = 2f;
		internal const float TankRange = 12f;
		internal const float TankDistance = 2.6f;
		internal const float TankTooClose = 1.7f;

		internal const float JetMissile = 4f;
		internal const int JetMissiles = 4;
		internal const float JetSpeed = 4.6f;

		/// <summary>How long a tank or jet takes on ammunition at home before it can leave again.</summary>
		internal const float RearmSeconds = 20f;

		internal static void Hurt(BlockZillaBehaviour monster, float health) => monster.TakeDamage(health * Hide);
	}
}
