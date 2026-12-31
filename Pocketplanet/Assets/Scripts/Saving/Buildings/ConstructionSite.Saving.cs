using Saving;

namespace Buildings
{
	public partial class Building_ConstructionSite
	{
		internal bool IsUnfinished => !buildingConstructed;

		internal void Save(SavedValues to)
		{
			to.Set("progress", BuildingProgress);
			to.Set("upgrade", IsUpgrade);
			if (InheritedRooms != null)
				InteriorRoom.Save(InheritedRooms.All, to);
			InheritedWealth?.Save(to);
		}

		// The animation of a new site starts at the first beam.
		internal void ShowProgress() => anim.Update(BuildingProgress / buildingSpeed);

		internal void Load(SavedValues from, GameHandler game)
		{
			BuildingProgress = from.Number("progress");
			IsUpgrade = from.Flag("upgrade");
			if (from.Has("rooms"))
			{
				InheritedRooms = new HomeRooms();
				InteriorRoom.Load(InheritedRooms.All, from, game);
			}
			if (from.Has("wealth"))
			{
				InheritedWealth = new BuildingWealth();
				InheritedWealth.Load(from);
			}
		}
	}
}
