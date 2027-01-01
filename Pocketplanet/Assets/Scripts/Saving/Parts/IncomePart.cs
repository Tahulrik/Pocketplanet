namespace Saving
{
	/// <summary>What the buildings earned today, so that opening the game again doesn't start the daily limit over.</summary>
	internal sealed class IncomePart : ISavedPart
	{
		readonly GameHandler game;

		public IncomePart(GameHandler game) => this.game = game;

		public string Name => "Income";
		public void Save(SavedSection to, SavedLinks links) => game.Income.Save(to.Values);
		public void Place(SavedSection from, CityLoad load) => game.Income.Load(from.Values);
		public void Restore(SavedSection from, CityLoad load) { }
	}
}
