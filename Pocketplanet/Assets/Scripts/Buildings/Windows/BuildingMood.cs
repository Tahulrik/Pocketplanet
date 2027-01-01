using Citizens;

namespace Buildings
{
	internal static class BuildingMood
	{
		/// <summary>How happy the people who live there are on average, or nothing when nobody does.</summary>
		public static float? Of(Building building)
		{
			if (building is not Building_Normal_Residence)
				return null;
			int total = 0;
			int people = 0;
			foreach (var person in building.Inhabitants)
				if (person != null && person.TryGetComponent<PersonMood>(out var mood))
				{
					total += mood.Happiness;
					people++;
				}
			return people > 0 ? (float)total / people : null;
		}
	}
}
