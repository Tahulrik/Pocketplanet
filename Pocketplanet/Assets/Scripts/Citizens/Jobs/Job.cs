using Buildings;
using Citizens.Actions;
using UnityEngine;

namespace Citizens.Jobs
{
	/// <summary>One citizen's employment, from the moment they are hired until someone takes over.</summary>
	internal sealed class Job
	{
		float cutOff;

		public Job(JobPost post, Citizen_Civilian person)
		{
			Post = post;
			Person = person;
			person.Job = this;
			if (post.Place is Building_Normal_Service_Restaurant restaurant)
				restaurant.Hideout?.Recruit(person);
			person.LastWorkplace = post.Place;
		}

		public Citizen_Civilian Person { get; }
		public JobPost Post { get; }
		public Building Place => Post.Place;
		public bool AtWork => Person != null && (Person.CurrentAction is WorkVisit { AtWork: true } visit && visit.Job == this
			|| Person.CurrentAction is SpaceTrip { IsOnDuty: true } trip && trip.Job == this);
		/// <summary>In space or on the way there as crew, so not on a trip of their own.</summary>
		public bool IsCrewInSpace => Person != null && Person.CurrentAction is SpaceTrip trip && trip.Job == this;
		public int Penalty => Post.Worker == this ? JobRules.PenaltyFor(Post.ExtraShifts) : 0;
		public bool IsCutOff => cutOff >= JobRules.CutOffSeconds;

		public CitizenAction Commute() => Place != null && Place.AdmitsStaff && (!Place.IsOnFire || Place.StaffStaysOnDuty)
			&& Reach.CanReach(Person, Place) ? Place.CommuteFor(this) : null;

		public void NoteReach(bool reachable, float seconds) => cutOff = reachable ? 0f : cutOff + seconds;

		public void StepOut()
		{
			if (Person.CurrentAction is WorkVisit || Person.CurrentAction is BoardPlane boarding && boarding.Job == this)
				Person.CurrentAction.StopAction();
		}

		public void Quit() => Post.Dismiss(this);

		public void End(float restSeconds)
		{
			if (Person == null)
				return;
			StepOut();
			Person.Job = null;
			Person.RestedAt = Time.time + restSeconds;
		}
	}
}
