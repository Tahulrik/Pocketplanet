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
		public const int PenaltyPerExtraShift = 10;
		public const int WorstPenalty = 30;
		public const float SwitchMargin = 1.25f;

		const float ShopPay = 20f;
		const float StationPay = 40f;
		const float RaisePerUpgrade = .5f;
		const float FairWalk = 12f;

		public const float OverseasDistance = 48f;

		/// <summary>What a whole shift earns.</summary>
		public static float PayFor(Building place) =>
			(place is EmergencyStation ? StationPay : ShopPay) * (1f + RaisePerUpgrade * place.UpgradeSteps);

		public static float Score(float pay, float distance) => pay / (1f + distance / FairWalk);

		public static int PenaltyFor(int extraShifts) =>
			UnityEngine.Mathf.Min(WorstPenalty, extraShifts * PenaltyPerExtraShift);
	}
}
