namespace Buildings
{
	/// <summary>How far a station's crews go on foot, and how big its building is.</summary>
	internal sealed class StationCore
	{
		// More than the bank's own vault holds, so a bigger station needs an extra vault first.
		internal const int UpgradeCost = 25;
		internal const int UpgradeHealth = 100;
		internal const int UpgradeProtection = 20;
		internal const float StartingRange = 3f;
		internal const float UpgradedRange = 5f;

		public bool IsUpgraded { get; private set; }
		public float Range => IsUpgraded ? UpgradedRange : StartingRange;

		/// <summary>False for a station from before they started small. It keeps its size, and grows from there.</summary>
		public bool StartedSmall { get; private set; } = true;

		public void StartFull() => StartedSmall = false;
		public void Upgrade() => IsUpgraded = true;
	}
}
