using System.Collections.Generic;

namespace Buildings
{
	internal enum WorkplaceArt
	{
		Barber, Bakery, Electric, Hardware, Bank, Restaurant, Fire, Hospital,
		Police, Power, Water, Control, Stock, Dispatch, Shaft, Vault,
		Lounge, GuestRoom, Suite, Spa,
		BeachBar, BeachRoom, BeachSuite, BeachSpa, BeachClub, CampShed,
		GameRoom, CocktailBar, WaterGarden, ReadingRoom, StarRoom, LectureRoom, CircusRing, DressingWagon, Armory,
		Hall
	}

	internal class WorkplaceRoom : InteriorRoom
	{
		readonly Building building;
		public WorkplaceArt Art { get; }
		/// <summary>Only for a hotel room that was turned into one.</summary>
		internal GuestSuite Suite { get; set; }

		public WorkplaceRoom(Building building, int index, WorkplaceArt art, string name, string activity,
			RoomBenefit benefit, string first, int firstBonus, string second, int secondBonus)
			: base(index, name, activity, benefit, first, firstBonus, second, secondBonus)
		{
			this.building = building;
			Art = art;
		}

		public override string LockReason =>
			Benefit != RoomBenefit.Capacity || building is not Building_PublicService_MissileSilo { HasLauncher: false } silo ? null
			: silo.Slots.HasRoom ? "Add missiles from the Upgrade menu"
			: silo.Slots.CanStillGrow ? "Upgrade the core to make room for missiles" : "Every bay holds a launch pad";

		public override bool CanUpgrade => Art != WorkplaceArt.Hall && building is not AlienShip;

		public override string UpgradeLock => Suite?.Describe() ?? base.UpgradeLock;

		protected override bool IsGone => building == null;

		internal virtual void RestoreLevel(int level) => Level = level;

		protected override void ApplyUpgrade()
		{
			switch (Benefit)
			{
				case RoomBenefit.Capacity when building is Building_PublicService_MissileSilo silo:
					silo.Missiles.Enlarge(Increase);
					break;
				case RoomBenefit.Chairs when building is Resort resort:
					resort.ExtraChairs = Bonus;
					resort.HasCabins = Complete;
					break;
				case RoomBenefit.Happiness when building is Resort resort:
					resort.HappinessBonus += Increase;
					break;
				case RoomBenefit.Places when building is EmergencyStation station:
					station.Guests.ExtraPlaces = Bonus;
					break;
				case RoomBenefit.Crew when building is EmergencyStation station:
					station.MaxWorkers += Increase;
					break;
				case RoomBenefit.Water when building is Building_PublicService_FireDepartment station:
					station.ExtraWater = Bonus;
					break;
				case RoomBenefit.Firepower when building is Building_PublicService_MilitaryBase station:
					station.Firepower = Bonus;
					break;
				case RoomBenefit.Durability:
					building.MaxHealth += Increase;
					building.Health += Increase;
					break;
				case RoomBenefit.Protection:
					building.DamageReduction = Bonus;
					break;
				case RoomBenefit.Visitors when building is Building_Normal_Service_Bank bank:
					bank.RoomHappiness += Increase;
					break;
				case RoomBenefit.Stock when building is Factory factory:
					factory.ExtraStockBonus = Bonus;
					break;
				case RoomBenefit.CleanAir when building is Factory factory:
					factory.SmokeFiltered = Bonus;
					break;
			}
		}
	}

	internal sealed partial class WorkplaceRooms
	{
		const int RoomsPerResortLevel = 2;
		readonly List<WorkplaceRoom> rooms = new();
		readonly Building building;
		public IReadOnlyList<WorkplaceRoom> All => rooms;

		public WorkplaceRooms(Building owner)
		{
			building = owner;
			switch (owner)
			{
				case Building_Normal_Service_Bank:
					Add(WorkplaceArt.Bank, "Teller hall", "Banking", RoomBenefit.Visitors, "Cash sorter", 1, "Express counters", 2);
					Protect(WorkplaceArt.Vault, "Vault", "Steel door", "Time lock");
					break;
				case Building_Normal_Service_Restaurant:
					Sell(WorkplaceArt.Restaurant, "Dining room", "Eating", "Table service", "Chef’s menu");
					Store("Pantry", "Spice racks", "Cold store");
					break;
				case Building_Normal_Service_Store shop:
					FurnishShop(shop.Type, shop.RoomsEarned);
					break;
				case UtilityPlant plant:
					if (plant.Service == UtilityKind.Power)
						Protect(WorkplaceArt.Power, "Turbine hall", "Insulated cables", "Surge protection");
					else
						Protect(WorkplaceArt.Water, "Pump room", "Sealed pumps", "Backup valves");
					Reinforce(WorkplaceArt.Control, "Control room");
					break;
				case SubwayStation or Terminal:
					AddWaitingRoom();
					break;
				case Office:
					Reinforce(WorkplaceArt.Dispatch, "Open office");
					Protect(WorkplaceArt.Control, "Meeting room", "Smoke detectors", "Sprinklers");
					break;
				case CleanFactory:
					Add(WorkplaceArt.Stock, "Assembly line", "Working", RoomBenefit.Stock, "Conveyor belt", 1, "Robot arms", 2);
					Reinforce(WorkplaceArt.Control, "Control room");
					break;
				case Factory:
					Add(WorkplaceArt.Stock, "Assembly line", "Working", RoomBenefit.Stock, "Conveyor belt", 1, "Robot arms", 2);
					Add(WorkplaceArt.Control, "Filter house", "Working", RoomBenefit.CleanAir, "Dust filters", 40, "Gas scrubbers", 80);
					break;
				case RobotHangar:
					Protect(WorkplaceArt.Control, "Control room", "Blast shutters", "Shielded consoles");
					Reinforce(WorkplaceArt.Stock, "Spare parts");
					break;
				case AlienShip:
					Add(WorkplaceArt.Control, "Flight deck", "Exploring", RoomBenefit.Protection, "", 0, "", 0);
					break;
				case BlockulaMansion:
					Reinforce(WorkplaceArt.ReadingRoom, "Count’s library");
					Protect(WorkplaceArt.StarRoom, "Moon tower", "Oak shutters", "Iron shutters");
					break;
				case AttractionBuilding attraction:
					FurnishAttraction(attraction.Key);
					break;
				case CleanPlant plant:
					Protect(plant.Service == UtilityKind.Power ? WorkplaceArt.Power : WorkplaceArt.Water,
						plant.Service == UtilityKind.Power ? "Battery hall" : "Spring basin", "Storm shutters", "Emergency brakes");
					Reinforce(WorkplaceArt.Control, "Control room");
					break;
				case Resort resort:
					for (var level = ResortLevel.Lodge; level != resort.Level.Next; level = level.Next)
						GrowResort(level, resort.Kind);
					break;
				case Building_PublicService_MissileSilo:
					Add(WorkplaceArt.Shaft, "Launch bay", "Maintenance", RoomBenefit.Capacity, "Reload rack", 1, "Reserve magazine", 2);
					Protect(WorkplaceArt.Control, "Mission control", "Blast shutters", "Shielded consoles");
					Reinforce(WorkplaceArt.Stock, "Supply bunker");
					break;
				case Building_PublicService_Hospital:
					Station(WorkplaceArt.Hospital, "Treatment ward", "Recovering", RoomBenefit.Places, "Third bed", 1, "Fourth bed", 2);
					break;
				case Building_PublicService_FireDepartment:
					Station(WorkplaceArt.Fire, "Equipment bay", "On call", RoomBenefit.Water, "Booster pump", 50, "High-pressure hoses", 100);
					break;
				case Building_PublicService_MilitaryBase:
					Station(WorkplaceArt.Armory, "Armory", "On call", RoomBenefit.Firepower, "Armour-piercing rounds", 25, "Guided warheads", 50);
					break;
				case Building_PublicService_PoliceStation:
					Station(WorkplaceArt.Police, "Cells", "Locked up", RoomBenefit.Places, "Third cell", 1, "Fourth cell", 2);
					break;
			}
		}

		/// <summary>A shop of another type has the same rooms with other names and furniture, so they keep their levels and picks.</summary>
		internal void RefitShop(ShopType type, int retained = 0)
		{
			foreach (var room in rooms)
			{
				room.FinishWork();
				room.Close();
			}
			var before = rooms.ToArray();
			rooms.Clear();
			FurnishShop(type, System.Math.Max(before.Length, retained));
			for (int i = 0; i < before.Length; i++)
				((ShopRoom)rooms[i]).Replace((ShopRoom)before[i]);
		}

		internal void GrowResort(ResortLevel level, ResortKind kind)
		{
			bool beach = kind == ResortKind.Beach;
			if (level == ResortLevel.Lodge && beach)
			{
				Add(WorkplaceArt.BeachBar, "Beach bar", "Having a drink", RoomBenefit.Durability, "Hardwood posts", 25, "Storm shutters", 50);
				Add(WorkplaceArt.BeachClub, "Beach club", "Working", RoomBenefit.Chairs, "More sun chairs", 2, "Shaded sun chairs", 4);
			}
			else if (level == ResortLevel.Lodge && kind == ResortKind.Desert)
			{
				Add(WorkplaceArt.Lounge, "Tea lounge", "Resting", RoomBenefit.Durability, "Adobe walls", 25, "Wind towers", 50);
				Add(WorkplaceArt.CampShed, "Trail lodge", "Working", RoomBenefit.Chairs, "More log seats", 2, "Tents by the fire", 4);
			}
			else if (level == ResortLevel.Lodge && kind == ResortKind.Country)
			{
				Add(WorkplaceArt.Lounge, "Fireside lounge", "Chatting by the fire", RoomBenefit.Durability, "Timber beams", 25, "Stone hearth", 50);
				Add(WorkplaceArt.CampShed, "Camp shed", "Working", RoomBenefit.Chairs, "More log seats", 2, "Tents by the fire", 4);
			}
			else if (level == ResortLevel.Lodge)
			{
				Add(WorkplaceArt.Lounge, "Warming hut", "Warming up", RoomBenefit.Durability, "Timber beams", 25, "Stone hearth", 50);
				Add(WorkplaceArt.Power, "Lift engine", "Working", RoomBenefit.Chairs, "More chairs", 2, "Closed cabins", 4);
			}
			else if (level == ResortLevel.Hotel)
			{
				Add(beach ? WorkplaceArt.BeachRoom : WorkplaceArt.GuestRoom, "Guest rooms", "Resting", RoomBenefit.Guests, "Twin beds", 2, "Bunk beds", 4);
				Add(WorkplaceArt.Restaurant, "Dining hall", "Eating", RoomBenefit.Happiness,
					beach ? "Fruit bar" : kind == ResortKind.Desert ? "Mint tea" : "Hot chocolate bar", 1,
					beach ? "Seafood night" : kind == ResortKind.Desert ? "Courtyard supper" : "Fondue night", 3);
			}
			else
			{
				Add(beach ? WorkplaceArt.BeachSuite : WorkplaceArt.Suite, "Suites", "Resting", RoomBenefit.Guests, "Sofa beds", 2, "Family suites", 4);
				Add(beach ? WorkplaceArt.BeachSpa : WorkplaceArt.Spa, "Spa", "Bathing", RoomBenefit.Happiness, "Bubble bath", 1, "Sauna", 3);
			}
		}

		/// <summary>Takes away the rooms that came with its level, and returns them.</summary>
		internal IReadOnlyList<WorkplaceRoom> ShrinkResort()
		{
			var lost = rooms.GetRange(rooms.Count - RoomsPerResortLevel, RoomsPerResortLevel);
			rooms.RemoveRange(rooms.Count - RoomsPerResortLevel, RoomsPerResortLevel);
			foreach (var room in lost)
				room.Close();
			return lost;
		}

		void FurnishAttraction(string key)
		{
			var (art, name, second, secondName) = key switch
			{
				"Casino" => (WorkplaceArt.GameRoom, "Game room", WorkplaceArt.CocktailBar, "Cocktail bar"),
				"Zoo" => (WorkplaceArt.CampShed, "Keeper's room", WorkplaceArt.Stock, "Feed store"),
				"ThemePark" => (WorkplaceArt.Bakery, "Snack stand", WorkplaceArt.Power, "Ride engine"),
				"GardenPyramid" => (WorkplaceArt.WaterGarden, "Water garden", WorkplaceArt.ReadingRoom, "Reading room"),
				"Circus" => (WorkplaceArt.CircusRing, "Circus ring", WorkplaceArt.DressingWagon, "Dressing room"),
				_ => (WorkplaceArt.StarRoom, "Star room", WorkplaceArt.LectureRoom, "Lecture room")
			};
			Reinforce(art, name);
			Protect(second, secondName, "Fire doors", "Sprinklers");
		}

		void FurnishShop(ShopType type, int retained = 0)
		{
			var plot = PlotRules.For(building);
			int size = System.Math.Clamp(retained, plot.RoomsFor(type), plot.ShopRooms);
			var art = SellIn(type);
			Store("Stockroom", "Tall shelves", "Pallet racks");
			if (size > 2)
				Sell(art, "Extra counter", "Shopping", "Second till", "Self-service");
			if (size > 3)
				Choose(WorkplaceArt.Control, "Security desk", "Working", RoomPick.Workers, "Cameras", "Night guard");
		}

		WorkplaceArt SellIn(ShopType type)
		{
			var art = type == ShopType.Barber ? WorkplaceArt.Barber
				: (type.Products & Goods.Food) != 0 ? WorkplaceArt.Bakery
				: type == ShopType.General || type == ShopType.Tools ? WorkplaceArt.Hardware : WorkplaceArt.Electric;
			if (type == ShopType.Barber)
				Sell(art, "Salon", "Haircut", "Styling chairs", "Deluxe mirrors");
			else if (type == ShopType.Doughnuts)
				Sell(art, "Bakery", "Shopping", "Pastry case", "Fresh doughnuts");
			else if (type == ShopType.Tools)
				Sell(art, "Tool shop", "Shopping", "Tool racks", "Custom workbench");
			else if (art == WorkplaceArt.Electric)
				Sell(art, "Showroom", "Shopping", "Demo models", "Display wall");
			else
				Sell(art, "Sales floor", "Shopping", "Full shelves", "Fresh displays");
			return art;
		}

		internal void AddWaitingRoom() =>
			Add(WorkplaceArt.Hall, "Waiting room", "Waiting", RoomBenefit.Places, "", 0, "", 0);

		void Sell(WorkplaceArt art, string name, string activity, string first, string second) =>
			Choose(art, name, activity, RoomPick.Happiness, first, second);

		void Store(string name, string first, string second) =>
			Choose(WorkplaceArt.Stock, name, "Working", RoomPick.Stock, first, second);

		void Choose(WorkplaceArt art, string name, string activity, RoomPick usual, string first, string second) =>
			rooms.Add(new ShopRoom(building, rooms.Count, art, name, activity, usual, first, second));

		void Station(WorkplaceArt art, string name, string activity, RoomBenefit benefit,
			string first, int firstBonus, string second, int secondBonus)
		{
			Add(art, name, activity, benefit, first, firstBonus, second, secondBonus);
			Add(WorkplaceArt.Dispatch, "Dispatch", "On call", RoomBenefit.Crew, "Extra desk", 1, "Radio room", 2);
		}

		void Protect(WorkplaceArt art, string name, string first, string second) =>
			Add(art, name, "Working", RoomBenefit.Protection, first, 10, second, 20);

		void Reinforce(WorkplaceArt art, string name) =>
			Add(art, name, "Working", RoomBenefit.Durability, "Steel framing", 25, "Impact bracing", 50);

		void Add(WorkplaceArt art, string name, string activity, RoomBenefit benefit,
			string first, int firstBonus, string second, int secondBonus) =>
			rooms.Add(new WorkplaceRoom(building, rooms.Count, art, name, activity, benefit, first, firstBonus, second, secondBonus));
	}
}
