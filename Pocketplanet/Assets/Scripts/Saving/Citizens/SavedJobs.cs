using Buildings;
using Saving;

namespace Citizens.Jobs
{
	/// <summary>Which post somebody holds, or is about to take over.</summary>
	internal static class SavedJobs
	{
		public static bool IsRelief(SavedValues record) => record.Flag("relief");

		public static void SaveKept(Citizen_Civilian person, SavedValues to, SavedLinks links)
		{
			if (person.KeptAt is not { Place: { Staff: { } staff } place } kept || place == null)
				return;
			for (int i = 0; i < staff.Posts.Count; i++)
				if (staff.Posts[i] == kept)
				{
					links.Refer(to, "kept", place);
					to.Set("keptPost", i);
					if (kept.IsHeir(person))
						to.Set("keptNext", true);
				}
		}

		public static void LoadKept(Citizen_Civilian person, SavedValues from, SavedLinks links)
		{
			if (PostOf(from, links, "kept", "keptPost") is not { } post)
				return;
			if (from.Flag("keptNext"))
				post.KeepAsHeir(person);
			else
				post.TryKeep(person);
		}

		static JobPost PostOf(SavedValues from, SavedLinks links, string building, string number)
		{
			var place = links.Find<Building>(from, building);
			int index = from.Whole(number, -1);
			return place == null || place.IsAbandoned || index < 0 || index >= place.Posts ? null : Staff.Ready(place).Posts[index];
		}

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
			if (PostOf(from, links, "work", "post") is not { IsClosed: false } post || IsRelief(from) == post.IsOpen)
				return;
			post.Hire(person);
			if (!IsRelief(from))
				post.Load(from);
		}
	}
}
