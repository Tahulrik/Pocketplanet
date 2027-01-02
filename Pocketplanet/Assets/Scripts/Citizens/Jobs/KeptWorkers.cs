using System.Collections.Generic;
using UnityEngine;

namespace Citizens.Jobs
{
	/// <summary>Brings everyone the player keeps in a post back to it, ahead of anybody who is only there by chance.</summary>
	internal static class KeptWorkers
	{
		public static void Arrange(IReadOnlyList<JobPost> posts)
		{
			foreach (var post in posts)
			{
				LetGo(post);
				for (int i = post.Team.Count - 1; i >= 0; i--)
				{
					var person = post.Team[i];
					if (person == null)
						post.Release(person);
					else if (!post.Employs(person) && IsWanted(post, person) && CanStart(person, post) && TryLeaveOtherWork(person))
						Start(person, post);
				}
			}
		}

		// Whoever is kept can't lose the post, so others may fill in until they can come again.
		static void LetGo(JobPost post)
		{
			if (post.Worker is { } worker && post.IsKept(worker)
				&& (worker.Person.stats.CurrentStatus == Status.Incapacitated || worker.Person.CurrentAction is SpaceTrip && !worker.IsCrewInSpace)
				&& post.Place.CanRelease(worker.Person))
				post.Dismiss(worker);
		}

		// A sheltered worker must leave before CanStart can put them on the roster.
		internal static bool CalledToDuty(Citizen_Civilian person) =>
			person.KeptAt is { } post && post.Place != null && post.Place.StaffStaysOnDuty &&
			Time.time >= person.RestedAt && IsWanted(post, person) && Reach.Connected(person, post.Place);

		static bool IsWanted(JobPost post, Citizen_Civilian person)
		{
			if (!post.Place.Ready || post.Relief is { } relief && post.IsKept(relief))
				return false;
			if (post.MustWait(person))
				return false;
			return post.Worker is not { } worker || !post.IsKept(worker) || post.NeedsRelief || post.Relief != null;
		}

		static bool TryLeaveOtherWork(Citizen_Civilian person)
		{
			if (person.Job is not { } job)
				return true;
			if (job.Place != null && !job.Place.CanRelease(person))
				return false;
			job.Quit();
			return true;
		}

		static bool CanStart(Citizen_Civilian person, JobPost post) =>
			Time.time >= person.RestedAt && VitalPosts.CanCome(person)
			&& Reach.Connected(person, post.Place)
			&& (!post.Place.IsVital || Reach.CanReach(person, post.Place));

		static void Start(Citizen_Civilian person, JobPost post)
		{
			if (post.Relief is { } stranger)
				post.Dismiss(stranger);
			post.Hire(person);
		}
	}
}
