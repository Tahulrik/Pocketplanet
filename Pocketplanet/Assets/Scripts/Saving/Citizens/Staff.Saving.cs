using System.Linq;
using Buildings;
using Saving;

namespace Citizens.Jobs
{
	internal sealed partial class Staff
	{
		const string Rules = "slots";

		internal void Save(SavedValues to)
		{
			if (posts.Any(post => post.Rule != SlotRule.Automatic))
				to.Set(Rules, posts.Select(post => (int)post.Rule));
		}

		/// <summary>The posts of a loaded building, before anybody is hired.</summary>
		internal static void Load(Building place, SavedValues from)
		{
			var rules = from.Wholes(Rules);
			if (rules.Length == 0 || place.Posts == 0)
				return;
			var staff = Ready(place);
			for (int i = 0; i < rules.Length && i < staff.posts.Count; i++)
				if (System.Enum.IsDefined(typeof(SlotRule), rules[i]))
					staff.posts[i].SetRule((SlotRule)rules[i]);
		}

		internal static Staff Ready(Building place)
		{
			place.Staff ??= new Staff(place);
			place.Staff.Resize(place.Posts);
			return place.Staff;
		}
	}
}
