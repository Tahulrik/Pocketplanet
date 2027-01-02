namespace Saving
{
	/// <summary>The special buildings that wait in the Build menu for a place.</summary>
	internal sealed class ReservePart : ISavedPart
	{
		readonly GameHandler game;

		public ReservePart(GameHandler game) => this.game = game;

		public string Name => "Reserve";

		public void Save(SavedSection to, SavedLinks links)
		{
			foreach (var (prefab, count) in game.Reserve.All)
			{
				var record = to.AddRecord();
				record.Set("prefab", prefab);
				record.Set("count", count);
			}
		}

		public void Place(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			if (record.Text("prefab") is { } prefab)
				game.Reserve.Add(prefab, record.Whole("count"));
		});

		public void Restore(SavedSection from, CityLoad load) { }
	}
}
