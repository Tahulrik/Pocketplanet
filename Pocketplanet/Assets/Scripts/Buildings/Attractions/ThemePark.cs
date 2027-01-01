namespace Buildings
{
	/// <summary>An attraction that gets a rollercoaster at level 2 and a taller one with a loop at level 3.</summary>
	public sealed class ThemePark : GrowingAttraction
	{
		private protected override string WhatComesNext =>
			Growth.Level == 1 ? "A rollercoaster" : "A taller rollercoaster with a loop";
	}
}
