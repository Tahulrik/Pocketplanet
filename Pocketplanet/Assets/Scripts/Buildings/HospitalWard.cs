using Citizens;

namespace Buildings
{
	// Patients rest here out of sight, then walk out in full health.
	internal sealed class HospitalWard : StationGuests
	{
		const float RecoveryTime = 15f;

		public HospitalWard(Building hospital) : base(hospital, RecoveryTime) { }

		protected override void Watch(CitizenBehaviour patient) => patient.stats.StayAsleep();

		protected override void Finish(CitizenBehaviour patient)
		{
			patient.isStunned = false;
			if (patient is Citizen_Civilian resident)
				resident.Sickness?.Cure();
			patient.stats.Recover(patient.stats.MaxHealth);
		}

		protected override void CutShort(CitizenBehaviour patient) => patient.stats.CallForHelp();
	}
}
