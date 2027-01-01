using System.Collections.Generic;
using Buildings;

namespace Citizens.Jobs
{
	/// <summary>The posts of one building.</summary>
	internal sealed class Staff
	{
		readonly Building place;
		readonly List<JobPost> posts = new();

		public Staff(Building place) => this.place = place;

		public IReadOnlyList<JobPost> Posts => posts;

		public bool AnyoneAtWork
		{
			get
			{
				foreach (var post in posts)
					if (post.IsStaffed)
						return true;
				return false;
			}
		}

		public bool AnyoneHired
		{
			get
			{
				foreach (var post in posts)
					if (!post.IsOpen)
						return true;
				return false;
			}
		}

		public int Present
		{
			get
			{
				int present = 0;
				foreach (var post in posts)
					if (post.IsStaffed)
						present++;
				return present;
			}
		}

		public void Resize(int size)
		{
			while (posts.Count < size)
				posts.Add(new JobPost(place));
			while (posts.Count > size)
			{
				posts[^1].Close();
				posts.RemoveAt(posts.Count - 1);
			}
		}
	}
}
