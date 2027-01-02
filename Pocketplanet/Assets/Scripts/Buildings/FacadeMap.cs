using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
    internal sealed class FacadeMap
    {
        static readonly Dictionary<string, FacadeMap> BySprite = Catalogue();
        readonly List<Rect> windows = new();
        List<Rect> glass;
        const int SingleDoor = 140;

        public IReadOnlyList<Rect> Windows => windows;
        public Rect Door { get; }

        /// <summary>None for an opening that always stands open.</summary>
        public int DoorLeaves { get; private set; }
        public string BoardArt { get; }

        /// <summary>Most of it is machinery above its rooms, so work on it reaches far above the highest window.</summary>
        public bool HasRoofWorks { get; private set; }

        /// <summary>Where flames come out. Without windows that is the way in.</summary>
        public IReadOnlyList<Rect> Hearths => windows.Count > 0 ? windows : new[] { Door };

        /// <summary>Everything that can light up. The way in comes first.</summary>
        public IReadOnlyList<Rect> Glass => glass ??= DoorAndWindows();

        public static FacadeMap For(string spriteName) => BySprite.GetValueOrDefault(spriteName);

        FacadeMap(string boardArt, int doorX, int doorY, int width = 140, int height = 200)
        {
            BoardArt = boardArt;
            Door = Opening(doorX, doorY, width, height);
            DoorLeaves = width > SingleDoor ? 2 : 1;
        }

        // Measurements are in source pixels from the bottom left, including the frame.
        static Rect Opening(int x, int y, int width, int height) =>
            new Rect(x / 1000f, y / 1000f, width / 1000f, height / 1000f);

        // The upper half of a door is glass. Its handle has the colour of light, so it stays out.
        List<Rect> DoorAndWindows()
        {
            var panes = new List<Rect> { new(Door.x, Door.center.y, Door.width, Door.height / 2) };
            panes.AddRange(windows);
            return panes;
        }

        // The hall is one wall of glass around a glass door.
        FacadeMap GlassHall(int firstX, int bays, int bayAfterDoor, int upperFloors = 1)
        {
            glass = new List<Rect> { Door };
            for (int bay = 0; bay < bays; bay++)
            {
                for (int floor = 0; floor < upperFloors; floor++)
                    glass.Add(Opening(firstX + bay * 120, 260 + floor * 170, 120, 140));
                if (bay >= bayAfterDoor)
                    glass.Add(Opening(firstX + bay * 120, 80, 120, 150));
            }
            return this;
        }

        FacadeMap WithLeaves(int leaves)
        {
            DoorLeaves = leaves;
            return this;
        }

        FacadeMap Row(int y, params int[] leftEdges)
        {
            foreach (int x in leftEdges)
                windows.Add(Opening(x, y, 120, 100));
            return this;
        }

        FacadeMap Floors(int firstX, int spacing, int columns, int floors)
        {
            for (int row = 0; row < floors; row++)
                for (int column = 0; column < columns; column++)
                    windows.Add(Opening(firstX + column * spacing, 280 + row * 150, 120, 100));
            return this;
        }

        static FacadeMap Station(int firstX) =>
            new FacadeMap(null, firstX + 400, 30, 280)
                .Row(80, firstX + 10, firstX + 130, firstX + 250, firstX + 710, firstX + 830, firstX + 950);

        static FacadeMap FireStation() => Station(44).Row(280, 304, 724, 874, 1024);

        static FacadeMap Precinct() => Station(63).Row(280, 63, 233, 853, 1023);

        static FacadeMap Hospital(bool large)
        {
            var map = Station(102).Row(280, 102, 262);
            if (large)
                map.Row(430, 102, 262);
            return map.Floors(792, 160, 3, large ? 5 : 3);
        }

        static FacadeMap ThemePark(int side) => new FacadeMap(null, side + 1010, 30, 280).Row(80, side + 840, side + 1340);

        static FacadeMap Office(int floors) => new FacadeMap(null, 320, 30, 280).Row(80, 40, 170, 620, 750).Floors(80, 160, 5, floors);

        static FacadeMap CleanFactory(int floors) => new FacadeMap(null, 330, 30).Row(120, 40, 180, 750).Floors(80, 160, 5, floors);

        static FacadeMap CleanPlant(int houseX) => new FacadeMap(null, houseX + 230, 30).Row(120, houseX + 50, houseX + 430);

        static FacadeMap SmallStation(int firstX) =>
            new FacadeMap(null, firstX + 230, 30).Row(80, firstX + 40, firstX + 440);

        static FacadeMap Plant() => new FacadeMap(null, 230, 30) { HasRoofWorks = true }.Row(120, 50, 430);

        static FacadeMap Bank(int floors)
        {
            var map = new FacadeMap(null, 350, 90, 280).Row(170, 130, 730);
            for (int floor = 1; floor < floors; floor++)
                map.Row(170 + floor * 150, 130, 330, 530, 730);
            return map;
        }

        static FacadeMap BunkerEntrance(int firstX, int y)
        {
            var map = new FacadeMap(null, 200, 30, 200, 230).WithLeaves(0);
            foreach (int x in new[] { firstX, 440 })
                map.windows.Add(Opening(x, y, 70, 90));
            return map;
        }

        static void AddShops(Dictionary<string, FacadeMap> maps)
        {
            var medium = new FacadeMap("ShopMedium", 400, 30).Row(80, 130, 250, 570).Floors(90, 160, 4, 1);
            var starter = new FacadeMap("ShopWide", 421, 30)
                .Row(80, 31, 151, 271, 591, 711, 831).Floors(111, 160, 5, 1);
            foreach (string type in new[] { "General store", "Doughnuts", "Tool shop", "Barber", "Electronics",
                "Market", "Dealership", "Supermarket", "Auto mall", "Car plaza" })
            {
                maps.Add(type + "_Small", maps["Barber"]);
                maps.Add(type + "_Medium", medium);
                maps.Add(type + "_Wide", ShopType.Named(type).Level == 1 ? starter : maps["Bakery"]);
            }
        }

        static FacadeMap Starter(string boards, int door, params int[] bays) =>
            new FacadeMap(boards, door, 30).Row(80, bays).Row(260, bays);

        static void AddHomes(Dictionary<string, FacadeMap> maps)
        {
            var townhouse = Starter("TownhouseMedium", 230, 70, 410, 580);
            var cottage = Starter("CottageMedium", 230, 70, 410, 580);
            var wideTownhouse = Starter("TownhouseWide", 400, 70, 240, 580, 750);
            var wideCottage = Starter("CottageWide", 400, 70, 240, 580, 750);
            for (int i = 1; i <= 4; i++)
            {
                maps.Add("House_Medium_" + i, i <= 2 ? townhouse : cottage);
                maps.Add("House_Wide_" + i, i <= 2 ? wideTownhouse : wideCottage);
            }
            for (int i = 1; i <= 5; i++)
            {
                int cut = i switch { 2 or 5 => 2, 3 => 3, 4 => 1, _ => 0 };
                string Boards(string name) => cut == 0 ? name : name + "Less" + cut;
                FacadeMap Narrow(string name, int rows) =>
                    new FacadeMap(Boards(name), 220, 20).Row(80, 60, 410).Floors(60, 170, 3, rows - cut);
                FacadeMap Block(string name, int rows, bool wide = false) =>
                    new FacadeMap(Boards(name), 250, 20, 280).Row(80, wide ? new[] { 60, 600, 770 } : new[] { 60, 600 })
                        .Floors(70, 170, wide ? 5 : 4, rows - cut);
                maps.Add("Apartment" + i, Narrow("Apartment", 7));
                maps.Add("Highrise" + i, Block("Highrise", 14));
                maps.Add("Tower_Small_" + i, Narrow("TowerSmall", 14));
                maps.Add("Flats_Medium_" + i, Block("FlatsMedium", 7));
                maps.Add("Flats_Wide_" + i, Block("FlatsWide", 7, true));
                maps.Add("Tower_Wide_" + i, Block("TowerWide", 14, true));
            }
        }

        static Dictionary<string, FacadeMap> Catalogue()
        {
            var townhouse = Starter("Townhouse", 230, 70, 410);
            var cottage = Starter("Cottage", 230, 70, 410);
            var utility = Plant();
            var armoredEntrance = BunkerEntrance(80, 170);
            var hardware = new FacadeMap("Hardware", 68, 30);
            hardware.windows.Add(Opening(278, 110, 240, 200));
            var silo = new FacadeMap(null, 530, 0, 140, 160).WithLeaves(2);
            foreach (int x in new[] { 440, 550, 660 })
                silo.windows.Add(Opening(x, 200, 100, 100));
            var tallSilo = new FacadeMap(null, 530, 0, 140, 160).WithLeaves(2);
            foreach (int y in new[] { 200, 340 })
                foreach (int x in new[] { 440, 550, 660 })
                    tallSilo.windows.Add(Opening(x, y, 100, 100));

            var lodge = new FacadeMap(null, 320, 30).Row(110, 90, 570).Row(340, 330);
            var hotel = new FacadeMap(null, 320, 30)
                .Row(110, 90, 570).Row(310, 90, 570).Row(450, 90, 330, 570).Row(610, 330);
            var grandHotel = new FacadeMap(null, 260, 30, 280)
                .Row(110, 40, 640).Row(310, 40, 240, 440, 640).Row(450, 40, 240, 440, 640)
                .Row(590, 40, 240, 440, 640).Row(720, 40, 640);

            var robotHangar = new FacadeMap(null, 220, 30).Row(80, 60).Row(280, 60, 230);

            var maps = new Dictionary<string, FacadeMap>
            {
                ["Casino"] = new FacadeMap(null, 410, 30, 280).Row(80, 90, 250, 730, 890).Floors(90, 160, 6, 1),
                ["Casino2"] = new FacadeMap(null, 410, 30, 280).Row(80, 90, 250, 730, 890).Floors(90, 160, 6, 4),
                ["Casino3"] = new FacadeMap(null, 710, 30, 280).Row(80, 390, 550, 1030, 1190).Floors(550, 160, 4, 5).Floors(340, 900, 2, 7),
                ["Circus"] = new FacadeMap(null, 520, 30, 280).Row(80, 100, 300, 900, 1100),
                ["AlienShip"] = new FacadeMap(null, 510, 30, 180, 60).WithLeaves(0),
                ["Raider"] = new FacadeMap(null, 510, 30, 180, 60).WithLeaves(0),
                ["VillainLair"] = new FacadeMap(null, 410, 30).Row(90, 150, 690).Row(290, 240, 600),
                ["BlockulaMansion"] = new FacadeMap(null, 410, 30).Row(90, 150, 690).Row(270, 150, 690),
                ["Zoo"] = new FacadeMap(null, 850, 30).Row(120, 680, 1040),
                ["ThemePark"] = ThemePark(0), ["ThemePark2"] = ThemePark(0), ["ThemePark3"] = ThemePark(0),
                ["GardenPyramid"] = new FacadeMap(null, 510, 30, 280).Row(80, 80, 250, 930, 1100)
                    .Row(280, 220, 390, 790, 960),
                ["StarObservatory"] = new FacadeMap(null, 360, 30, 280).Row(80, 60, 220, 660, 820).Row(280, 240, 440, 640),
                ["Office"] = Office(1), ["OfficeTall"] = Office(3), ["OfficeTallLarge"] = Office(5),
                ["CleanFactory"] = CleanFactory(0), ["CleanFactoryTall"] = CleanFactory(1), ["CleanFactoryTallLarge"] = CleanFactory(2),
                ["SolarFarm"] = CleanPlant(320), ["WindFarm"] = CleanPlant(300), ["SpringWaterworks"] = CleanPlant(720),
                ["Townhouse1"] = townhouse, ["Townhouse2"] = townhouse,
                ["Townhouse3"] = cottage, ["Townhouse4"] = cottage,
                ["Bakery"] = new FacadeMap("Bakery", 421, 30)
                    .Row(80, 31, 151, 271, 591, 711, 831).Floors(111, 160, 5, 3),
                ["Barber"] = new FacadeMap("Barber", 241, 30).Row(80, 91, 411).Floors(91, 160, 3, 1),
                ["Electric"] = new FacadeMap("Electric", 400, 30)
                    .Row(80, 130, 250, 570, 690).Floors(90, 160, 5, 1),
                ["Hardware"] = hardware,
                ["Restaurant"] = new FacadeMap(null, 313, 30).Row(80, 43, 163, 483, 603),
                ["SkiLodge"] = lodge, ["BeachLodge"] = lodge, ["CountryHouse"] = lodge, ["DesertLodge"] = lodge,
                ["SkiHotel"] = hotel, ["BeachHotel"] = hotel, ["CountryHotel"] = hotel, ["DesertHotel"] = hotel,
                ["SkiGrandHotel"] = grandHotel, ["BeachGrandHotel"] = grandHotel, ["CountryGrandHotel"] = grandHotel, ["DesertGrandHotel"] = grandHotel,
                ["Factory"] = new FacadeMap(null, 1360, 40, 140, 200).Row(120, 100, 280, 460, 760).Row(140, 1520).Row(280, 760),
                ["Airport"] = new FacadeMap(null, 480, 60, 180, 200).Row(260, 710, 950, 1190, 1430, 1670).GlassHall(460, 12, 2),
                ["Harbor"] = new FacadeMap(null, 320, 50, 160, 220).Row(130, 120, 560),
                ["SubwayStation"] = new FacadeMap(null, 460, 30, 280).WithLeaves(0).Row(110, 130, 290, 790, 950),
                ["FactoryLarge"] = new FacadeMap(null, 1360, 40, 140, 200).Row(120, 100, 280, 460, 760).Row(140, 1520).Row(280, 760)
                    .Row(440, 130, 350, 570, 790, 1010, 1230, 1450),
                ["AirportLarge"] = new FacadeMap(null, 480, 60, 180, 200).Row(260, 710, 950, 1190, 1430, 1670)
                    .Row(420, 470, 710, 950, 1190, 1430, 1670).GlassHall(460, 12, 2, 2),
                ["HarborLarge"] = new FacadeMap(null, 320, 50, 160, 220).Row(130, 120, 560).Row(330, 120, 340, 560),
                ["SubwayStationLarge"] = new FacadeMap(null, 460, 30, 280).WithLeaves(0).Row(110, 130, 290, 790, 950)
                    .Row(460, 130, 290, 540, 790, 950),
                ["FactorySmall"] = new FacadeMap(null, 600, 40, 140, 200).Row(120, 100),
                ["AirportSmall"] = new FacadeMap(null, 110, 60, 180, 200).Row(100, 330, 450, 570),
                ["HarborSmall"] = new FacadeMap(null, 300, 50, 160, 220).Row(130, 110),
                ["SubwayStationSmall"] = new FacadeMap(null, 140, 30, 280).WithLeaves(0),
                ["BunkerEntrance"] = BunkerEntrance(90, 160), ["BunkerEntrance2"] = armoredEntrance, ["BunkerEntrance3"] = armoredEntrance,
                ["Bank"] = new FacadeMap(null, 250, 60).Row(130, 110, 410), ["Bank2"] = Bank(3), ["Bank3"] = Bank(5),
                ["FireStationSmall"] = SmallStation(44),
                ["HospitalSmall"] = SmallStation(102).Row(280, 572),
                ["PoliceSmall"] = SmallStation(63),
                ["MilitaryBaseSmall"] = SmallStation(63),
                ["FireStation"] = FireStation(),
                ["Hospital"] = Hospital(false),
                ["Police"] = Precinct(),
                ["MilitaryBase"] = Station(63).Floors(63, 160, 7, 1),
                ["FireStationLarge"] = FireStation().Row(430, 304, 454, 604, 754, 904),
                ["HospitalLarge"] = Hospital(true),
                ["PoliceLarge"] = Precinct().Row(430, 63, 233, 463, 623, 853, 1023).Row(580, 463, 623),
                ["MilitaryBaseLarge"] = Station(63).Floors(63, 160, 7, 2),
                ["PowerPlant"] = utility, ["WaterPlant"] = utility,
                ["PowerPlant2"] = Plant().Row(330, 420).Row(480, 420), ["PowerPlant3"] = utility,
                ["WaterPlant2"] = utility, ["WaterPlant3"] = utility,
                ["Silo"] = silo,
                ["SiloLarge"] = tallSilo,
                ["RobotHangar"] = robotHangar, ["RobotHangarEmpty"] = robotHangar
            };
            AddShops(maps);
            AddHomes(maps);
            return maps;
        }
    }
}
