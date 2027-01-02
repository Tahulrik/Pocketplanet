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
			Rooms.Save(to);
			if (renovation == null)
				return;
			to.Set("renovation", Planned.name);
			to.Set("renovationWork", renovation.Progress);
		}

		private protected override void LoadUpgrades(SavedValues from) => Rooms.Load(from);

		private protected override void ResumeWork(SavedValues from)
		{
			if (!from.Has("renovation") || HomeCatalog.Find(from.Text("renovation")) is not { } plan)
				return;
			Renovate(plan.gameObject);
			renovation.Resume(from.Number("renovationWork"));
		}
	}
}
