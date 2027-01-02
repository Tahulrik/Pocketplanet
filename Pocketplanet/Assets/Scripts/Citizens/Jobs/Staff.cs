using System.Collections.Generic;
using Buildings;
using UnityEngine;

namespace Citizens.Jobs
{
	/// <summary>The posts of one building.</summary>
	internal sealed partial class Staff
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

		public bool AnyoneHired => Hired > 0;

		/// <summary>How many posts have a worker, also while they are on their way.</summary>
		public int Hired
		{
			get
			{
				int hired = 0;
				foreach (var post in posts)
					if (post.Worker != null)
						hired++;
				return hired;
			}
		}

		/// <summary>The player lets nobody work here.</summary>
		public bool IsClosed
		{
			get
			{
				foreach (var post in posts)
					if (!post.IsClosed)
						return false;
				return posts.Count > 0;
			}
		}

		/// <summary>Whether somebody without a fixed post can come back here. The player can close every post or give it to others.</summary>
		public bool HasRoomForReturn
		{
			get
			{
				foreach (var post in posts)
					if (post.HasRoom)
						return true;
				return posts.Count == 0;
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

		public int IndexOf(JobPost post) => posts.IndexOf(post);

		public void Remove(int first, int count)
		{
			for (int i = Mathf.Min(first + count, posts.Count) - 1; i >= first; i--)
			{
				posts[i].Abolish();
				posts.RemoveAt(i);
			}
		}

		public void Resize(int size)
		{
			while (posts.Count < size)
				posts.Add(new JobPost(place));
			while (posts.Count > size)
			{
				posts[^1].Abolish();
				posts.RemoveAt(posts.Count - 1);
			}
		}
	}
}
