using System.Collections.Generic;
using Buildings;

namespace Citizens.Jobs
{
	/// <summary>Takes workers from posts of a lower priority once nobody is free.</summary>
	internal static class PriorityPosts
	{
		public static void Fill(IReadOnlyList<JobPost> posts)
		{
			Fill(posts, SlotRule.First);
			Fill(posts, SlotRule.Automatic);
		}

		static void Fill(IReadOnlyList<JobPost> posts, SlotRule rule)
		{
			foreach (var post in posts)
				if (post.Rule == rule && post.IsOpen && post.Place.Ready && FindWorker(post, posts) is { } worker)
				{
					worker.Quit();
					post.Hire(worker.Person);
				}
		}

		// Whoever has the lowest priority goes first.
		static Job FindWorker(JobPost open, IReadOnlyList<JobPost> posts)
		{
			Job best = null;
			int bestPriority = open.Priority;
			foreach (var post in posts)
			{
				if (post.Priority >= bestPriority || post.Place.IsVital || post.Worker is not { } worker
					|| !LabourMarket.IsAvailable(worker.Person) || worker.Person.KeptAt != null || !worker.Person.Wealth.Accepts(open.Place) || !post.Place.CanRelease(worker.Person)
					|| !Reach.Connected(worker.Person, open.Place))
					continue;
				best = worker;
				bestPriority = post.Priority;
			}
			return best;
		}
	}
}
