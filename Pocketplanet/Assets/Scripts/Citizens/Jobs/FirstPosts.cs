using System.Collections.Generic;
using Buildings;

namespace Citizens.Jobs
{
	/// <summary>Takes workers from ordinary jobs for the posts the player wants filled first.</summary>
	internal static class FirstPosts
	{
		public static void Fill(IReadOnlyList<JobPost> posts)
		{
			foreach (var post in posts)
				if (post.Rule == SlotRule.First && post.IsOpen && post.Place.Ready && FindWorker(post.Place, posts) is { } worker)
				{
					worker.Quit();
					post.Hire(worker.Person);
				}
		}

		static Job FindWorker(Building place, IReadOnlyList<JobPost> posts)
		{
			Job best = null;
			float bestScore = 0f;
			foreach (var post in posts)
			{
				if (post.Rule == SlotRule.First || post.Place.IsVital || post.Worker is not { } worker
					|| !LabourMarket.IsAvailable(worker.Person) || worker.Person.KeptAt != null || !post.Place.CanRelease(worker.Person))
					continue;
				float score = LabourMarket.ScoreOf(worker.Person, place);
				if (score <= bestScore)
					continue;
				best = worker;
				bestScore = score;
			}
			return best;
		}
	}
}
