using Buildings;

namespace Citizens.Actions
{
	/// <summary>Goes to work and stays there until the job says otherwise.</summary>
	internal sealed class WorkVisit : BuildingVisit
	{
		readonly HostileCitizenTarget target;
		readonly EmergencyStation station;
		bool wasTargetable;

		public WorkVisit(Jobs.Job job) : base(job.Person, job.Place, float.PositiveInfinity)
		{
			Job = job;
			station = job.Place as EmergencyStation;
			target = job.Person.GetComponent<HostileCitizenTarget>();
			Self.CurrentState = ActionState.Visiting;
		}

		public Jobs.Job Job { get; }
		public bool AtWork => Inside;
		public bool StaysOnDuty => Inside && Job.Place != null && Job.Place.StaffStaysOnDuty;

		protected override bool CanStay => ((Citizen_Civilian)Self).Job == Job && Job.Place.IsOperational && (!Job.Place.IsOnFire || Job.Place.StaffStaysOnDuty);

		protected override void OnArrival()
		{
			wasTargetable = target.GetValidTarget();
			target.SetValidTarget(false);
			if (station == null)
				return;
			if (!Self.TryGetComponent<WorkUniform>(out var uniform))
				uniform = Self.gameObject.AddComponent<WorkUniform>();
			uniform.Wear(station.Uniform);
		}

		protected override void OnDeparture(bool completed)
		{
			if (wasTargetable)
				target.SetValidTarget(true);
			if (station is not null && Self.TryGetComponent<WorkUniform>(out var uniform))
				uniform.TakeOff();
		}
	}
}
