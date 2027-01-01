namespace Saving
{
	/// <summary>How far the city is on its way to Blockman. One that has earned him gets him back.</summary>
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
