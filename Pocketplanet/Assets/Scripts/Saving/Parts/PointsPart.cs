namespace Saving
{
	internal sealed class PointsPart : ISavedPart
	{
		readonly GameHandler game;

		public PointsPart(GameHandler game) => this.game = game;

		public string Name => "Points";
		public void Save(SavedSection to, SavedLinks links) => to.Values.Set("points", game.OwnPoints);
		public void Place(SavedSection from, CityLoad load) => game.RestorePoints(from.Values.Whole("points", game.gamePoints));
		public void Restore(SavedSection from, CityLoad load) { }
	}
}
