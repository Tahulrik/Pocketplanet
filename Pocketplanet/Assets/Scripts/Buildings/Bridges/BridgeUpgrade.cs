namespace Buildings
{
	/// <summary>One thing a bridge can become: a bridge with a walkway, or one with another look.</summary>
	internal readonly struct BridgeUpgrade
	{
		const int WalkwayCost = 2;
		const int LookCost = 1;

		public static readonly BridgeUpgrade Walkway = new(null);

		BridgeUpgrade(BridgeKind? look) => Look = look;

		public static BridgeUpgrade To(BridgeKind look) => new(look);

		/// <summary>The new look, or nothing for the walkway.</summary>
		public BridgeKind? Look { get; }
		public int Cost => Look.HasValue ? LookCost : WalkwayCost;
		public float Seconds => Look.HasValue ? WorkTimes.BridgeLook : WorkTimes.BridgeWalkway;
		public string ShortName => Look?.ToString() ?? Name;
		public string Name => Look is { } look ? BridgeKinds.NameOf(look) : "Walkway";
	}
}
