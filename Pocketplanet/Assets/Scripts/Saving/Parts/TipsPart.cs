namespace Saving
{
	/// <summary>The tips the player has had, so that none comes twice.</summary>
	internal sealed class TipsPart : ISavedPart
	{
		readonly TipProgress progress;

		public TipsPart(GameHandler game) => progress = game.GetComponent<FirstTips>().Progress;

		public string Name => "Tips";
		public void Save(SavedSection to, SavedLinks links) => progress.Save(to.Values);
		public void Place(SavedSection from, CityLoad load) => progress.Load(from.Values);
		public void Restore(SavedSection from, CityLoad load) { }
	}
}
