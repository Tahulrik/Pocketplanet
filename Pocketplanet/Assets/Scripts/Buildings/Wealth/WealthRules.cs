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
		static readonly WealthNeeds[] ToRise = { new(1, -20), new(1, -10), new(2, 10), new(4, 20), new(4, 20) };

		public static WealthNeeds NeedsAfter(WealthLevel level) => ToRise[(int)level];

		/// <summary>The level a building can rise to from here, if its people are happy enough.</summary>
		public static WealthLevel HighestWith(int supporters, WealthLevel from)
		{
			while (from < WealthLevel.Wealthy && supporters >= NeedsAfter(from).Supporters)
				from++;
			return from;
		}

		public static bool Supports(Building supporter, Building building) => building is Building_Normal_Residence
			? supporter is Building_Normal_Service || supporter is Building_PublicService and not Building_PublicService_MissileSilo
			: supporter is Building_Normal_Residence;
	}
}
