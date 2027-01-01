using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	public enum RoomKind { Bedroom, Study, LivingRoom, Kitchen }

	public sealed class HomeRoom : InteriorRoom
	{
		public RoomKind Kind { get; }
		internal Building Home { private get; set; }

		internal HomeRoom(int index, RoomKind kind, string name, string activity, RoomBenefit benefit,
			string first, int firstBonus, string second, int secondBonus)
			: base(index, name, activity, benefit, first, firstBonus, second, secondBonus) => Kind = kind;

		public override string UpgradeLock => !Complete && Home != null && HighestFor(Home.Wealth.Level) <= Level
			? Level == 1 ? "Needs Comfortable" : "Needs Wealthy" : null;

		static int HighestFor(WealthLevel wealth) => wealth switch
		{
			WealthLevel.Wealthy => MaxLevel,
			WealthLevel.Comfortable => MaxLevel - 1,
			_ => 1
		};

		/// <summary>People who got poorer lose what they can't afford any more. Work that was under way is paid back.</summary>
		internal void DropTo(WealthLevel wealth)
		{
			int highest = HighestFor(wealth);
			if (IsUnderConstruction && Level >= highest)
			{
				StopWork();
				PayBack(GameHandler.Instance);
			}
			Level = Mathf.Min(Level, highest);
		}

		// It was theirs already, so it comes back even when the vaults are full.
		static void PayBack(GameHandler game)
		{
			if (!game.UnlimitedFunds)
				game.AddGamePoints(Price);
		}
	}

	/// <summary>The rooms of a home. The first four are one of each kind, a bigger plot adds more of them.</summary>
	public sealed class HomeRooms
	{
		const int OneOfEach = 4;
		readonly List<HomeRoom> rooms = new();
		Building home;

		public IReadOnlyList<HomeRoom> All => rooms;
		public HomeRoom this[RoomKind kind] => rooms[(int)kind];

		public HomeRooms(int count = OneOfEach) => GrowTo(count);

		internal void GrowTo(int count)
		{
			while (rooms.Count < count)
				rooms.Add(Furnish(rooms.Count));
			SetHome(home);
		}

		internal void SetHome(Building building)
		{
			home = building;
			foreach (var room in rooms)
				room.Home = home;
		}

		internal void DropTo(WealthLevel wealth)
		{
			foreach (var room in rooms)
				room.DropTo(wealth);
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
