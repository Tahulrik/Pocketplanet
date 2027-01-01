namespace Buildings
{
	/// <summary>A building that looks after the buildings in its range.</summary>
	internal interface ICoversBuildings : IHasRange
	{
		bool Covers(Building building);
		/// <summary>Why it would do nothing there, or null where it works.</summary>
		string ObstacleAt(float arc) => null;
	}
}
