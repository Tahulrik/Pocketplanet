using System.Collections.Generic;
using Buildings;
using Citizens.Actions;

namespace Citizens.Jobs
{
	/// <summary>Staffs the plants the whole city depends on, if need be with somebody from another job.</summary>
	internal static class VitalPosts
	{
		public static void Fill(IReadOnlyList<JobPost> posts)
		{
			foreach (var post in posts)
			{
				if (!post.Place.Ready || !post.Place.IsVital)
					continue;
				if (post.Worker is { } absent && !post.Place.IsOperational && !IsOnTheWay(absent))
					post.Dismiss(absent);
				if (!post.IsOpen || FindWorker(post) is not { } person)
					continue;
				person.Job?.Quit();
				post.Hire(person);
			}
		}

		static Citizen_Civilian FindWorker(JobPost post)
		{
			var plant = post.Place;
			Citizen_Civilian best = null;
			int lowestCost = int.MaxValue;
			foreach (var someone in WorldObjects.People)
			{
				if (someone is not Citizen_Civilian person || !CanCome(person) || !IsFree(person, post)
					|| !Reach.Connected(person, plant) || !plant.IsOperational && !Reach.CanReach(person, plant))
					continue;
				int cost = CostOfMoving(person, plant);
				if (cost >= lowestCost)
					continue;
				best = person;
				lowestCost = cost;
			}
			return best;
		}

		// A home above the level of its people is worse than an empty shop.
		static int CostOfMoving(Citizen_Civilian person, Building plant) =>
			(person.Wealth.SuitsHome(plant) ? 0 : 2) + (person.Job == null ? 0 : 1);

		// An alarm can stop the trains while the plant across the sea stands still.
		static bool IsOnTheWay(Job job) => CanCome(job.Person) && (job.AtWork || Reach.CanCommute(job.Person, job.Place));

		static bool IsFree(Citizen_Civilian person, JobPost post) => (person.KeptAt == null || person.KeptAt == post) && (person.Job is not { } job
			|| job.Place == null || !job.Place.IsVital && job.Place.CanRelease(person));

		// The injured count too: without power no medic would ever come for them.
		internal static bool CanCome(Citizen_Civilian person) => person != null && person.stats != null
			&& person.Sickness == null && person.Errand is not HeroDuty
			&& person.stats.CurrentStatus is Status.Alive or Status.Injured
			&& person.CurrentAction is not (SpaceTrip or BoardPlane or SeekShelter);
	}
}
