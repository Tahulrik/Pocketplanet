using System.Linq;
using Saving;

namespace Buildings
{
	public sealed partial class HomeRooms
	{
		internal const string SavedPicks = "roomPicks";

		internal void Save(SavedValues to) => to.Set(SavedPicks, rooms.SelectMany(room => room.Picks.Write()));

		internal void Load(SavedValues from)
		{
			var written = from.Wholes(SavedPicks);
			foreach (var room in rooms)
				room.Picks.Read(written, room.Index);
		}
	}
}
