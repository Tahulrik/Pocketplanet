using System.Collections.Generic;

namespace Buildings
{
	public enum RoomKind { Bedroom, Study, LivingRoom, Kitchen }

	public sealed class HomeRoom : InteriorRoom
	{
		public RoomKind Kind => (RoomKind)Index;

		internal HomeRoom(RoomKind kind, string name, string activity, RoomBenefit benefit,
			string first, int firstBonus, string second, int secondBonus)
			: base((int)kind, name, activity, benefit, first, firstBonus, second, secondBonus) { }
	}

	public sealed class HomeRooms
	{
		public IReadOnlyList<HomeRoom> All { get; } = new[]
		{
			new HomeRoom(RoomKind.Bedroom, "Bedroom", "Resting", RoomBenefit.Comfort, "Cotton quilt", 2, "Canopy bed", 4),
			new HomeRoom(RoomKind.Study, "Study", "Reading", RoomBenefit.Happiness, "Reading chair", 1, "Home library", 3),
			new HomeRoom(RoomKind.LivingRoom, "Living room", "Relaxing", RoomBenefit.Comfort, "Plush sofa", 3, "Fireside lounge", 6),
			new HomeRoom(RoomKind.Kitchen, "Kitchen", "Eating", RoomBenefit.Happiness, "Breakfast nook", 1, "Family table", 3)
		};

		public HomeRoom this[RoomKind kind] => All[(int)kind];
	}
}
