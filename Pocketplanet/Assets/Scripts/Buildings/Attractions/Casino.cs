namespace Buildings
{
	/// <summary>An attraction that grows from a small gambling house to a palace with a giant roulette wheel.</summary>
	public sealed class Casino : GrowingAttraction
	{
		private protected override string WhatComesNext =>
			Growth.Level == 1 ? "Two more floors and a bigger sign" : "Golden towers, fountains and a giant roulette wheel";
	}
}
