namespace Saving
{
	/// <summary>One part of the game that is remembered. Its things are placed first, and get their state once they have run a frame.</summary>
	internal interface ISavedPart
	{
		string Name { get; }
		void Save(SavedSection to, SavedLinks links);
		void Place(SavedSection from, CityLoad load);
		void Restore(SavedSection from, CityLoad load);
	}
}
