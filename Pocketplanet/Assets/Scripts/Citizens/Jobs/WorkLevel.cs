using Buildings;

namespace Citizens.Jobs
{
	/// <summary>The level of a workplace. It is the wealth level of whoever works there.</summary>
	internal static class WorkLevel
	{
		public static int Of(Building workplace) => Known(workplace) ?? 1;

		/// <summary>Null for a building that has no levels.</summary>
		public static int? Known(Building building) => building switch
		{
			IGrows growing => growing.Growth.Level,
			EmergencyStation station => station.Level,
			Building_Normal_Service_Store shop => shop.Type.Level,
			_ => null
		};
	}
}
