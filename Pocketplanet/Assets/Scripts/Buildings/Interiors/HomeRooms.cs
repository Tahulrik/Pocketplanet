using System.Collections.Generic;
using System.Linq;

namespace Buildings
{
	/// <summary>The rooms of a home. The first four are one of each kind, a bigger plot adds more of them.</summary>
	public sealed partial class HomeRooms
	{
		const int OneOfEach = 4;
		readonly List<HomeRoom> rooms = new();
		Building_Normal_Residence home;

		public IReadOnlyList<HomeRoom> All => rooms;
		/// <summary>How many people more can live here because of them.</summary>
		public int Places => rooms.Sum(room => room.Places);

		public HomeRoom this[RoomKind kind] => rooms[(int)kind];

		public HomeRooms(int count = OneOfEach) => GrowTo(count);

		internal void GrowTo(int count)
		{
			while (rooms.Count < count)
				rooms.Add(Furnish(rooms.Count));
			SetHome(home);
		}

		internal void SetHome(Building_Normal_Residence building)
		{
			home = building;
			foreach (var room in rooms)
				room.Home = home;
		}

		internal int HighestLevel
		{
			get
			{
				int highest = 1;
				foreach (var room in rooms)
					if (room.Level > highest)
						highest = room.Level;
				return highest;
			}
		}

		internal void Drop(int wealth)
		{
			foreach (var room in rooms)
				room.Drop(wealth);
		}

		static HomeRoom Furnish(int index) => index switch
		{
			0 => Bedroom(index, "Bedroom"),
			1 => Study(index, "Study"),
			2 => LivingRoom(index, "Living room"),
			3 => Kitchen(index, "Kitchen"),
			4 => Bedroom(index, "Guest room"),
			5 => LivingRoom(index, "Den"),
			6 => Study(index, "Hobby room"),
			_ => Kitchen(index, "Dining room")
		};

		static HomeRoom Bedroom(int index, string name) =>
			new(index, RoomKind.Bedroom, name, "Resting", "Cotton quilt", "Canopy bed");

		static HomeRoom Study(int index, string name) =>
			new(index, RoomKind.Study, name, "Reading", "Reading chair", "Home library");

		static HomeRoom LivingRoom(int index, string name) =>
			new(index, RoomKind.LivingRoom, name, "Relaxing", "Plush sofa", "Fireside lounge");

		static HomeRoom Kitchen(int index, string name) =>
			new(index, RoomKind.Kitchen, name, "Eating", "Breakfast nook", "Family table");
	}
}
