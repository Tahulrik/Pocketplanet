using System;
using System.Linq;
using Saving;

namespace Buildings
{
	public sealed partial class HomeRooms
	{
		const string Picks = "roomPicks";

		internal void Save(SavedValues to) => to.Set(Picks, rooms.SelectMany(room => room.Write()));

		internal void Load(SavedValues from)
		{
			var written = from.Wholes(Picks);
			for (int i = 0; i < rooms.Count && (i + 1) * HomeRoom.WrittenValues <= written.Length; i++)
				rooms[i].Read(written.AsSpan(i * HomeRoom.WrittenValues, HomeRoom.WrittenValues));
		}
	}
}
