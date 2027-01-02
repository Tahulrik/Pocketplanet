using UnityEngine;

namespace Citizens.Jobs
{
	internal enum Shift { Now, Next }

	/// <summary>One of the two places in a work slot: whoever works now, or whoever comes after them.</summary>
	internal readonly struct SlotPlace
	{
		public SlotPlace(JobPost post, Shift shift)
		{
			Post = post;
			Shift = shift;
		}

		public JobPost Post { get; }
		public Shift Shift { get; }
		public Citizen_Civilian Person => Shift == Shift.Now ? Worker : Successor;
		public bool IsKept => Person is { } person && person != null && person.KeptAt == Post;

		/// <summary>False for a worker who is still on the way or out on a call.</summary>
		public bool IsPresent => Shift == Shift.Next
			|| Worker is { Job: { AtWork: true } } worker && worker != null && Post.Place.CanRelease(worker);

		Citizen_Civilian Worker => Post.Worker?.Person;

		Citizen_Civilian Successor
		{
			get
			{
				if (Post.Relief is { Person: not null } relief)
					return relief.Person;
				foreach (var person in Post.Team)
					if (person != null && person != Worker)
						return person;
				return !Post.IsClosed && Post.Former is { Job: null, KeptAt: null } former && former != null && Time.time < former.RestedAt ? former : null;
			}
		}
	}
}
