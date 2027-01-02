namespace Buildings
{
	internal enum BridgeKind { Beam, Arch, Suspension }

	internal static class BridgeKinds
	{
		public static readonly BridgeKind[] All = { BridgeKind.Beam, BridgeKind.Arch, BridgeKind.Suspension };
		static BridgeKind? upcoming;

		/// <summary>The random look of the next bridge, known beforehand so that the held card already shows it.</summary>
		public static BridgeKind Upcoming => upcoming ??= All[UnityEngine.Random.Range(0, All.Length)];

		public static BridgeKind TakeUpcoming()
		{
			var kind = Upcoming;
			upcoming = null;
			return kind;
		}

		public static string NameOf(BridgeKind kind) => kind switch
		{
			BridgeKind.Suspension => "Suspension bridge",
			BridgeKind.Arch => "Arch bridge",
			_ => "Beam bridge"
		};
	}
}
