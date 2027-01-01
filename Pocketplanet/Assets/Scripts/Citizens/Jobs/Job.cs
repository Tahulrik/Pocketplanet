using Buildings;
using Citizens.Actions;
using UnityEngine;

namespace Citizens.Jobs
{
	/// <summary>One citizen's employment, from the moment they are hired until someone takes over.</summary>
	internal sealed class Job
	{
		readonly JobPost post;
		float cutOff;

		public Job(JobPost post, Citizen_Civilian person)
		{
			this.post = post;
			Person = person;
			person.Job = this;
			person.LastWorkplace = post.Place;
		}

		public Citizen_Civilian Person { get; }
		public Building Place => post.Place;
		public bool AtWork => Person != null && Person.CurrentAction is WorkVisit { AtWork: true } visit && visit.Job == this;
		public int Penalty => post.Worker == this ? JobRules.PenaltyFor(post.ExtraShifts) : 0;
		public bool IsCutOff => cutOff >= JobRules.CutOffSeconds;

		public WorkVisit Commute() => Place != null && Place.AdmitsStaff && (!Place.IsOnFire || Place.StaffStaysOnDuty)
			&& Reach.CanReach(Person, Place) ? new WorkVisit(this) : null;

		public void NoteReach(bool reachable, float seconds) => cutOff = reachable ? 0f : cutOff + seconds;

		public void StepOut()
		{
			if (Person.CurrentAction is WorkVisit visit)
				visit.StopAction();
		}

		public void Quit() => post.Dismiss(this);

		public void End(float restSeconds)
		{
			if (Person == null)
				return;
			int penalty = Penalty;
			StepOut();
			Person.Job = null;
			Person.RestedAt = Time.time + restSeconds;
			Person.mood.SufferOvertime(penalty);
		}
	}
}
