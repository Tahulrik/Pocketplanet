using System.Linq;
using Saving;

namespace Buildings
{
	public partial class Building_Normal_Residence
	{
		/// <summary>Whether its first family has moved in. A home that never had power still waits for them.</summary>
		internal override void Prepare(SavedValues from) => populated = from.Flag("populated");

		private protected override void SaveUpgrades(SavedValues to)
		{
			to.Set("populated", populated);
			if (renovation == null)
				return;
			to.Set("renovation", Planned.name);
			to.Set("renovationWork", renovation.Progress);
		}

		private protected override void ResumeWork(SavedValues from)
		{
			if (!from.Has("renovation"))
				return;
			var game = GameHandler.Instance;
			var prefab = game.SmallHouses.Concat(game.MediumHouses).Concat(game.LargeHouses)
				.FirstOrDefault(house => house.name == from.Text("renovation"));
			if (prefab == null)
				return;
			Renovate(prefab);
			renovation.Resume(from.Number("renovationWork"));
		}
	}
}
