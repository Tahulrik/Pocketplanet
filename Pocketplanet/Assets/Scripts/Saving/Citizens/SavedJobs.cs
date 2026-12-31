using Buildings;
using Saving;

namespace Citizens.Jobs
{
	/// <summary>Which post somebody holds, or is about to take over.</summary>
	internal static class SavedJobs
	{
		public static bool IsRelief(SavedValues record) => record.Flag("relief");

		public static void Save(Citizen_Civilian person, SavedValues to, SavedLinks links)
		{
			if (person.Job is not { } job || job.Place == null || job.Place.Staff is not { } staff)
				return;
			for (int i = 0; i < staff.Posts.Count; i++)
			{
				var post = staff.Posts[i];
				if (post.Worker != job && post.Relief != job)
					continue;
				links.Refer(to, "work", job.Place);
				to.Set("post", i);
				if (post.Relief == job)
					to.Set("relief", true);
				else
					post.Save(to);
			}
		}

		public static void Load(Citizen_Civilian person, SavedValues from, SavedLinks links)
		{
			var place = links.Find<Building>(from, "work");
			int index = from.Whole("post", -1);
			if (place == null || place.IsAbandoned || index < 0 || index >= place.Posts)
				return;
			place.Staff ??= new Staff(place);
			place.Staff.Resize(place.Posts);
			var post = place.Staff.Posts[index];
			if (IsRelief(from) == post.IsOpen)
				return;
			post.Hire(person);
			if (!IsRelief(from))
				post.Load(from);
		}
	}
}
