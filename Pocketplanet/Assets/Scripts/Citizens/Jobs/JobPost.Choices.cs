using System.Collections.Generic;

namespace Citizens.Jobs
{
	/// <summary>Saved as numbers, so new ones go to the end.</summary>
	internal enum SlotRule { Automatic, First, Closed, Last }

	/// <summary>What the player decided about this post. It wins over whatever the labour market would do.</summary>
	internal sealed partial class JobPost
	{
		public const int TeamSize = 2;
		readonly List<Citizen_Civilian> team = new();

		public SlotRule Rule { get; private set; }
		/// <summary>Those who always come back here.</summary>
		public IReadOnlyList<Citizen_Civilian> Team => team;
		/// <summary>A post with a higher one is filled before the others.</summary>
		public int Priority => Rule switch { SlotRule.First => 1, SlotRule.Last => -1, _ => 0 };
		public bool IsClosed => Rule == SlotRule.Closed;
		public bool HasRoom => !IsClosed && team.Count < TeamSize;

		/// <summary>Whether the worker only stays until they are back from their call.</summary>
		public bool IsWorkerLeaving => IsClosed || Relief is { AtWork: true }
			|| Worker is { Person: { KeptAt: { } elsewhere } } leaving && elsewhere != this && !elsewhere.MustWait(leaving.Person);

		public void SetRule(SlotRule rule)
		{
			Rule = rule;
			if (!IsClosed)
				return;
			ForgetTeam();
			ClearOut();
		}

		/// <summary>Sends everyone away from a closed post, but not while somebody is out on a call as them.</summary>
		public void ClearOut()
		{
			if (!IsClosed)
				return;
			if (Relief is { } relief)
				Dismiss(relief);
			if (Worker is { } worker && (worker.Person == null || Place.CanRelease(worker.Person)))
				Dismiss(worker);
		}

		public bool TryKeep(Citizen_Civilian person)
		{
			if (person.KeptAt == this)
				return true;
			if (!HasRoom)
				return false;
			person.KeptAt?.Release(person);
			team.Add(person);
			person.KeptAt = this;
			return true;
		}

		public void Release(Citizen_Civilian person)
		{
			if (heir == person)
				heir = null;
			if (team.Remove(person) && person != null)
				person.KeptAt = null;
		}

		/// <summary>For a post that is no longer there.</summary>
		public void Abolish()
		{
			ForgetTeam();
			Close();
		}

		void ForgetTeam()
		{
			while (team.Count > 0)
				Release(team[^1]);
		}
	}
}
