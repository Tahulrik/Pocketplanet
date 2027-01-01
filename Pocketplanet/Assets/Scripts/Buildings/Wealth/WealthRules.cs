namespace Buildings
{
	internal readonly struct WealthNeeds
	{
		/// <summary>Working homes near a workplace, or people with a job in a home.</summary>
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

		/// <summary>For anything but a home.</summary>
		public static WealthNeeds NeedsAfter(WealthLevel level) => ToRise[(int)level];

		public static WealthNeeds NeedsOf(Building building)
		{
			var needs = NeedsAfter(building.Wealth.Level);
			return building is Building_Normal_Residence ? new WealthNeeds(1, needs.Happiness) : needs;
		}

		/// <summary>The level a building can rise to from here, if its people are happy enough.</summary>
		public static WealthLevel HighestWith(int supporters, WealthLevel from)
		{
			while (from < WealthLevel.Wealthy && supporters >= NeedsAfter(from).Supporters)
				from++;
			return from;
		}

		public static bool Supports(Building supporter, Building building) =>
			supporter is Building_Normal_Residence && building is not Building_Normal_Residence;
	}
}
