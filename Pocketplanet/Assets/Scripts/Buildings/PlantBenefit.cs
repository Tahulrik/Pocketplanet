namespace Buildings
{
	/// <summary>Says what a level of a power or water plant does for the city.</summary>
	internal static class PlantBenefit
	{
		internal static string Of(UtilityKind service, int level) => service == UtilityKind.Water
			? $"{Staffing(level)}\n{Firefighting(level)}" : Staffing(level);

		static string Staffing(int level) => LevelRules.At(LevelRules.PlantReserve, level) is var seconds && float.IsInfinity(seconds)
			? "Works without staff" : $"Runs on for {seconds / 60f:0} min without staff";

		static string Firefighting(int level) => $"Fires do {(1f - LevelRules.At(LevelRules.FireShare, level)) * 100f:0}% less damage";
	}
}
