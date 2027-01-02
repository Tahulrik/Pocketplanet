namespace Buildings
{
	/// <summary>An attraction that gets a rollercoaster at level 2 and a taller one with a loop at level 3.</summary>
	public sealed class ThemePark : ParkBuilding
	{
		private protected override string WhatComesNext =>
			Growth.Level == 1 ? "Four slots and a rollercoaster" : "Six slots and a looping coaster track";
	}
}
