namespace Buildings
{
	/// <summary>A building that nobody likes to live next to while it runs.</summary>
	internal interface IBadNeighbour
	{
		/// <summary>The happiness it costs the homes around it.</summary>
		int Nuisance { get; }
		bool Running { get; }
	}
}
