using System.Collections.Generic;

namespace Buildings
{
	public enum RoomKind { Bedroom, Study, LivingRoom, Kitchen }

	public sealed class HomeRoom : InteriorRoom
	{
		public RoomKind Kind { get; }

		internal HomeRoom(int index, RoomKind kind, string name, string activity, RoomBenefit benefit,
			string first, int firstBonus, string second, int secondBonus)
			: base(index, name, activity, benefit, first, firstBonus, second, secondBonus) => Kind = kind;
	}

	/// <summary>The rooms of a home. The first four are one of each kind, a bigger plot adds more of them.</summary>
	public sealed class HomeRooms
	{
		const int OneOfEach = 4;
		readonly List<HomeRoom> rooms = new();

		public IReadOnlyList<HomeRoom> All => rooms;
		public HomeRoom this[RoomKind kind] => rooms[(int)kind];

		public HomeRooms(int count = OneOfEach) => GrowTo(count);

		internal void GrowTo(int count)
		{
			while (rooms.Count < count)
				rooms.Add(Furnish(rooms.Count));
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
			new(index, RoomKind.Bedroom, name, "Resting", RoomBenefit.Comfort, "Cotton quilt", 2, "Canopy bed", 4);

		static HomeRoom Study(int index, string name) =>
			new(index, RoomKind.Study, name, "Reading", RoomBenefit.Happiness, "Reading chair", 1, "Home library", 3);

		static HomeRoom LivingRoom(int index, string name) =>
			new(index, RoomKind.LivingRoom, name, "Relaxing", RoomBenefit.Comfort, "Plush sofa", 3, "Fireside lounge", 6);

		static HomeRoom Kitchen(int index, string name) =>
			new(index, RoomKind.Kitchen, name, "Eating", RoomBenefit.Happiness, "Breakfast nook", 1, "Family table", 3);
	}
}
