namespace Buildings
{
	public partial class Building_Normal_Residence
	{
		internal string DisplayName => $"{PlotRules.SizeOf(this)} {NameOfLevel}";

		string NameOfLevel => buildingSize switch
		{
			BuildingSize.Large => "tower",
			BuildingSize.Medium => "flats",
			_ => "house"
		};
	}
}
