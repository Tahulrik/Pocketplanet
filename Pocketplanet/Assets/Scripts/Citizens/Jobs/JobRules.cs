using Buildings;

namespace Citizens.Jobs
{
	/// <summary>Every number of the job system in one place.</summary>
	internal static class JobRules
	{
		public const float ShiftSeconds = 180f;
		public const float RestSeconds = 60f;
		public const float HandoverGrace = 2f;
		public const float CutOffSeconds = 30f;
		public const float UnattendedSeconds = 90f;
		public const int PenaltyPerExtraShift = 10;
		public const int WorstPenalty = 30;
		public const float SwitchMargin = 1.25f;

		const float AppealPerLevel = .5f;
		const float FairWalk = 12f;

		public const float OverseasDistance = 48f;

		/// <summary>People like to work where it makes them wealthier.</summary>
		public static float AppealOf(Building place) => 1f + AppealPerLevel * (WorkLevel.Of(place) - 1);

		public static float Score(float appeal, float distance) => appeal / (1f + distance / FairWalk);

		public static int PenaltyFor(int extraShifts) =>
			UnityEngine.Mathf.Min(WorstPenalty, extraShifts * PenaltyPerExtraShift);
	}
}
