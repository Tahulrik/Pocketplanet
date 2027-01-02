namespace Buildings
{
	/// <summary>What a plot costs and what fits on it.</summary>
	internal sealed class PlotRules
	{
		static readonly PlotRules Small = new(.64f, 5, 2, 4f, 4, 1, 3, 5);
		static readonly PlotRules Medium = new(.80f, 8, 3, 6f, 6, 2, 4, 7);
		static readonly PlotRules Wide = new(.99f, 12, 4, 8f, 8, 3, 6, 10);

		readonly int firstResidents;
		readonly int secondResidents;
		readonly int thirdResidents;

		public float Width { get; }
		public int Price { get; }
		public int ShopRooms { get; }
		/// <summary>How far a shop serves people to each side, on foot.</summary>
		public float ShopRange { get; }
		public int HomeRooms { get; }

		public int RoomsFor(BuildingSize size) => size == BuildingSize.Small ? 2 : HomeRooms;
		public int RoomsFor(ShopType type) => type.Level == 1 ? 2 : ShopRooms;

		PlotRules(float width, int price, int shopRooms, float shopRange, int homeRooms, int firstResidents, int secondResidents, int thirdResidents)
		{
			Width = width;
			Price = price;
			ShopRooms = shopRooms;
			ShopRange = shopRange;
			HomeRooms = homeRooms;
			this.firstResidents = firstResidents;
			this.secondResidents = secondResidents;
			this.thirdResidents = thirdResidents;
		}

		public int Residents(BuildingSize level) => level switch
		{
			BuildingSize.Large => thirdResidents,
			BuildingSize.Medium => secondResidents,
			_ => firstResidents
		};

		public static PlotRules For(PlotSize size) => size switch
		{
			PlotSize.Wide => Wide,
			PlotSize.Medium => Medium,
			_ => Small
		};

		public static PlotRules For(Building building) => For(SizeOf(building));

		public static PlotSize SizeOf(Building building) =>
			building.TryGetComponent<BuildingPlot>(out var plot) ? plot.Size : BeforePlots(building);

		static PlotSize BeforePlots(Building building) => building switch
		{
			Building_Normal_Residence { buildingSize: BuildingSize.Large } => PlotSize.Medium,
			Building_Normal_Service_Store { IsBroad: true } => PlotSize.Wide,
			_ => PlotSize.Small
		};
	}
}
