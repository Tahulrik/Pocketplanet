namespace Saving
{
	/// <summary>Whether the city has earned Blockman and Blockwoman. Once it has, it keeps them.</summary>
	internal sealed class HeroPart : ISavedPart
	{
		readonly HeroArrival arrival;

		public HeroPart(GameHandler game) => arrival = game.GetComponent<HeroArrival>();

		public string Name => "Hero";
		public void Save(SavedSection to, SavedLinks links) => arrival.Save(to.Values);
		public void Place(SavedSection from, CityLoad load) { }
		public void Restore(SavedSection from, CityLoad load) => arrival.Load(from.Values);
	}
}
