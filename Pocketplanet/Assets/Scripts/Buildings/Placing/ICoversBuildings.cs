namespace Buildings
{
	/// <summary>A building that looks after the buildings in its range.</summary>
	internal interface ICoversBuildings : IHasRange
	{
		/// <summary>What they get from it, in a word or two.</summary>
		string Cover { get; }
		bool Covers(Building building);
	}
}
