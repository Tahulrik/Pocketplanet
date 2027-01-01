using System.Collections.Generic;
using Buildings;
using Citizens.Actions;

namespace Citizens.Jobs
{
	/// <summary>Staffs the plants the whole city depends on, if need be with somebody from another job.</summary>
	internal static class VitalPosts
	{
		const float Jobless = 1000f;

		public static void Fill(IReadOnlyList<JobPost> posts)
		{
			foreach (var post in posts)
			{
				if (!post.Place.Ready || !post.Place.IsVital)
					continue;
				if (post.Worker is { } absent && !post.Place.IsOperational && !IsOnTheWay(absent))
					post.Dismiss(absent);
				if (!post.IsOpen || FindWorker(post.Place) is not { } person)
					continue;
				person.Job?.Quit();
				post.Hire(person);
			}
		}

		static Citizen_Civilian FindWorker(Building plant)
		{
			Citizen_Civilian best = null;
			float bestScore = 0f;
			float arc = Reach.ArcOf(plant);
			foreach (var someone in WorldObjects.People)
			{
				if (someone is not Citizen_Civilian person || !CanCome(person) || !IsFree(person)
					|| !plant.IsOperational && !Reach.CanReach(person, plant))
					continue;
				float score = LabourMarket.Score(JobRules.PayFor(plant), Reach.ArcOf(person), arc, PrivateCar.Of(person));
				if (score > 0f && person.Job == null)
					score += Jobless;
				if (score <= bestScore)
					continue;
				best = person;
				bestScore = score;
			}
			return best;
		}

		// An alarm can stop the trains while the plant across the sea stands still.
		static bool IsOnTheWay(Job job) => CanCome(job.Person) && (job.AtWork || Reach.CanReach(job.Person, job.Place));

		static bool IsFree(Citizen_Civilian person) => person.Job is not { } job
			|| job.Place == null || !job.Place.IsVital && job.Place.CanRelease(person);

		// The injured count too: without power no medic would ever come for them.
		static bool CanCome(Citizen_Civilian person) => person != null && person.stats != null
			&& person.stats.CurrentStatus != Status.Incapacitated
			&& person.CurrentAction is not (SpaceTrip or BoardPlane or SeekShelter);
	}
}
