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

		public static int PenaltyFor(int extraShifts) =>
			UnityEngine.Mathf.Min(WorstPenalty, extraShifts * PenaltyPerExtraShift);
	}
}
