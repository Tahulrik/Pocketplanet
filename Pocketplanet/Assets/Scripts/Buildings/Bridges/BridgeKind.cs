namespace Buildings
{
	internal enum BridgeKind { Beam, Arch, Suspension }

	internal static class BridgeKinds
	{
		const float ArchFrom = 6.5f;
		const float SuspensionFrom = 7f;

		public static BridgeKind For(float span) =>
			span >= SuspensionFrom ? BridgeKind.Suspension : span >= ArchFrom ? BridgeKind.Arch : BridgeKind.Beam;

		public static string NameOf(BridgeKind kind) => kind switch
		{
			BridgeKind.Suspension => "Suspension bridge",
			BridgeKind.Arch => "Arch bridge",
			_ => "Beam bridge"
		};
	}
}
