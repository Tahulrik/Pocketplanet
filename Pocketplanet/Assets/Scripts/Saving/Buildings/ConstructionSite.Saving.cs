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
			if (TryGetComponent<BridgeSite>(out var bridge))
				to.Set("look", bridge.Kind.ToString());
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
			if (from.Has("look"))
				PlannedLook = from.Choice("look", BridgeKind.Beam);
			if (from.Has("rooms"))
			{
				InheritedRooms = new HomeRooms(from.Wholes("rooms").Length);
				InteriorRoom.Load(InheritedRooms.All, from, game);
			}
			if (BuildingWealth.IsIn(from))
			{
				InheritedWealth = new BuildingWealth();
				InheritedWealth.Load(from);
			}
		}
	}
}
