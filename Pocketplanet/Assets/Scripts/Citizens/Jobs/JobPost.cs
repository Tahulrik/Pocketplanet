using Buildings;

namespace Citizens.Jobs
{
	/// <summary>A place for one employee: who works there, who takes over, and how long the shift has lasted.</summary>
	internal sealed partial class JobPost
	{
		float worked;

		public JobPost(Building place) => Place = place;

		public Building Place { get; }
		public bool IsForEmergencies => Place is EmergencyStation;
		public bool SuppliesShops => Place is Factory;
		public Job Worker { get; private set; }
		public Job Relief { get; private set; }
		public int ExtraShifts { get; private set; }

		/// <summary>Whom the worker relieved last. They may still be resting.</summary>
		public Citizen_Civilian Former { get; private set; }
		public bool IsOpen => Worker == null && !IsClosed;
		public bool IsStaffed => Worker is { AtWork: true } || Relief is { AtWork: true };
		public bool NeedsRelief => Worker != null && Relief == null && worked >= JobRules.ShiftSeconds;

		public void Hire(Citizen_Civilian person)
		{
			if (heir == person)
				heir = null;
			if (Worker == null)
				Worker = new Job(this, person);
			else
				Relief = new Job(this, person);
		}

		public bool Employs(Citizen_Civilian person) => person.Job is { } job && (job == Worker || job == Relief);
		public bool IsKept(Job job) => job.Person != null && job.Person.KeptAt == this;

		public void Work(float seconds)
		{
			if (Worker is { AtWork: true })
				worked += seconds;
		}

		/// <summary>True when nobody came to take over and another shift has just begun.</summary>
		public bool TryBeginExtraShift()
		{
			if (Relief != null || worked < JobRules.ShiftSeconds * (ExtraShifts + 1) + JobRules.HandoverGrace)
				return false;
			ExtraShifts++;
			return true;
		}

		public void HandOver()
		{
			if (Relief is not { AtWork: true } || !Place.CanRelease(Worker.Person))
				return;
			Former = Worker.Person;
			Worker.End(JobRules.RestSeconds);
			// After somebody who only filled in, it is the heir's turn as soon as they can come.
			if (!IsKept(Relief))
				heir = null;
			Promote();
		}

		public void Dismiss(Job job, float restSeconds = 0f)
		{
			job.End(restSeconds);
			if (job == Relief)
				Relief = null;
			else
				Promote();
		}

		public void Close()
		{
			if (Relief != null)
				Dismiss(Relief);
			if (Worker != null)
				Dismiss(Worker);
		}

		void Promote()
		{
			Worker = Relief;
			Relief = null;
			worked = 0f;
			ExtraShifts = 0;
		}
	}
}
