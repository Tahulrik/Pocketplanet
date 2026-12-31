namespace Buildings
{
	/// <summary>How far a station's crews go on foot, and whether its building has been enlarged.</summary>
	internal sealed class StationCore
	{
		// More than the bank's own vault holds, so a bigger station needs an extra vault first.
		internal const int UpgradeCost = 25;
		internal const float UpgradeSeconds = 36f;
		internal const int UpgradeHealth = 100;
		internal const int UpgradeProtection = 20;
		internal const float StartingRange = 3f;
		internal const float UpgradedRange = 5f;

		public bool IsUpgraded { get; private set; }
		public float Range => IsUpgraded ? UpgradedRange : StartingRange;

		public void Upgrade() => IsUpgraded = true;
	}
}
