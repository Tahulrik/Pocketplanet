namespace Buildings
{
	internal readonly struct WealthNeeds
	{
		public readonly int Supporters;
		public readonly int Happiness;

		public WealthNeeds(int supporters, int happiness)
		{
			Supporters = supporters;
			Happiness = happiness;
		}
	}

	internal static class WealthRules
	{
		public const float Range = 2.5f;
		static readonly WealthNeeds[] ToLeave = { new(1, 20), new(1, 30), new(2, 50), new(4, 60) };

		public static WealthNeeds NeedsAfter(WealthLevel level) => ToLeave[(int)level];

		public static bool Supports(Building supporter, Building building) => building is Building_Normal_Residence
			? supporter is Building_Normal_Service || supporter is Building_PublicService and not Building_PublicService_MissileSilo
			: supporter is Building_Normal_Residence;
	}
}
