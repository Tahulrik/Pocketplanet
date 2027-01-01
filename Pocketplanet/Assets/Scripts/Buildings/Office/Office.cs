using System.Collections.Generic;

namespace Buildings
{
	/// <summary>Gives many people work, and nothing else. It bothers nobody.</summary>
	public sealed class Office : GrowingLandmark
	{
		static readonly int[] PostsPerLevel = { 3, 5, 8 };
		static readonly List<Office> offices = new();
		internal static IReadOnlyList<Office> All => offices;

		internal override int Posts => LevelRules.At(PostsPerLevel, Level);
		internal override int UpgradeSteps => base.UpgradeSteps + Level - 1;
		internal override string NextBenefit =>
			$"{LevelRules.At(PostsPerLevel, Level + 1) - Posts} more jobs, {LevelRules.At(PostsPerLevel, Level + 1)} in all\nBetter pay";

		void OnEnable() => offices.Add(this);
		void OnDisable() => offices.Remove(this);
	}
}
