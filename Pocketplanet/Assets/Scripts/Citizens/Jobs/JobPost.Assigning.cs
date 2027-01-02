namespace Citizens.Jobs
{
	/// <summary>How the player puts somebody in an exact place of this post. Whoever was there is free for any job again.</summary>
	internal sealed partial class JobPost
	{
		Citizen_Civilian heir;

		/// <summary>Whether the player wants them to take over after this shift, and not sooner.</summary>
		public bool IsHeir(Citizen_Civilian person) => heir != null && heir == person;

		/// <summary>Whether they have to wait for the end of the shift. Until then they go on with the work they have.</summary>
		public bool MustWait(Citizen_Civilian person) =>
			IsHeir(person) && (Worker != null ? worked < JobRules.ShiftSeconds : team.Count > 1);

		/// <summary>For a saved city.</summary>
		public void KeepAsHeir(Citizen_Civilian person)
		{
			if (TryKeep(person))
				heir = person;
		}

		public bool CanAssign(Citizen_Civilian person, Shift shift) =>
			!IsClosed && PersonIn(shift) != person && !(shift == Shift.Next && PersonIn(Shift.Now) == person);

		public bool TryAssign(Citizen_Civilian person, Shift shift)
		{
			if (!CanAssign(person, shift))
				return false;
			var stays = PersonIn(shift == Shift.Now ? Shift.Next : Shift.Now);
			for (int i = team.Count - 1; i >= 0; i--)
				if (team[i] != person && team[i] != stays)
					Release(team[i]);
			Join(person);
			if (Relief is { } relief && relief.Person != person)
				Dismiss(relief);
			if (shift == Shift.Next)
				heir = person;
			else
			{
				if (IsHeir(person))
					heir = null;
				TakeOverNow(person);
			}
			return true;
		}

		Citizen_Civilian PersonIn(Shift shift) => new SlotPlace(this, shift).Person;

		void Join(Citizen_Civilian person)
		{
			if (person.KeptAt == this)
				return;
			person.KeptAt?.Release(person);
			team.Add(person);
			person.KeptAt = this;
		}

		// A plant the city depends on, a crew in space, and somebody out on a call, wait until the new one is there.
		void TakeOverNow(Citizen_Civilian person)
		{
			person.RestedAt = 0f;
			if (Worker is { } worker && !Place.IsVital && !worker.IsCrewInSpace && (worker.Person == null || Place.CanRelease(worker.Person)))
				Dismiss(worker);
		}
	}
}
