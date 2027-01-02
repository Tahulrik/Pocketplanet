using Buildings;
using UnityEngine;

// Finds a room's picture. Every atlas has four columns and a block of rows for each room level.
internal static class RoomAtlas
{
	const int Columns = 4;

	static (string Name, WorkplaceArt First, int RowsPerLevel) SheetOf(WorkplaceRoom room) =>
		room.Art == WorkplaceArt.Hall ? ("WaitingHall", WorkplaceArt.Hall, 1)
		: room.Art == WorkplaceArt.Armory ? ("MilitaryRooms", WorkplaceArt.Armory, 1)
		: room.Art >= WorkplaceArt.GameRoom ? ("AttractionRooms", WorkplaceArt.GameRoom, 2)
		: room.Art >= WorkplaceArt.BeachBar ? ("BeachRooms", WorkplaceArt.BeachBar, 2)
		: room.Art >= WorkplaceArt.Lounge ? ("ResortRooms", WorkplaceArt.Lounge, 1)
		: ("WorkRooms", WorkplaceArt.Barber, 4);

	public static Texture2D Of(InteriorRoom room) =>
		Resources.Load<Texture2D>(room is WorkplaceRoom workplace ? SheetOf(workplace).Name : "HomeRooms");

	public static Rect Frame(InteriorRoom room)
	{
		if (room is WorkplaceRoom { Art: WorkplaceArt.Hall })
			return new Rect(0, 0, 1, 1);
		int slot = room is HomeRoom home ? (int)home.Kind : room.Index;
		int rowsPerLevel = 1;
		if (room is WorkplaceRoom workplace)
		{
			var sheet = SheetOf(workplace);
			slot = workplace.Art - sheet.First;
			rowsPerLevel = sheet.RowsPerLevel;
		}
		int rows = rowsPerLevel * InteriorRoom.MaxLevel;
		int row = (room.Level - 1) * rowsPerLevel + slot / Columns;
		return new Rect(slot % Columns / (float)Columns, 1f - (row + 1f) / rows, 1f / Columns, 1f / rows);
	}
}
