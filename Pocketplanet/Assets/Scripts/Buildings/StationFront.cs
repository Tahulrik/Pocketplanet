using UnityEngine;

namespace Buildings
{
	/// <summary>Gives a building that grows another picture. Its plot has room for the widest one from the start.</summary>
	internal static class StationFront
	{
		/// <summary>The picture of a level above the first.</summary>
		public static Sprite At(Sprite full, int level) => level < LevelRules.Highest ? full : TallerThan(full);

		/// <summary>For one whose first picture is its smallest: two taller ones by its name.</summary>
		public static Sprite Raised(string name, int level) => Resources.Load<Sprite>($"StationFronts/{name}{level}");

		static Sprite TallerThan(Sprite front) => Resources.Load<Sprite>($"StationFronts/{front.name}Large");

		public static void Show(Building building, Sprite picture)
		{
			building.ResetFacadeEffects();
			building.Facade.sprite = picture;
			var box = building.GetComponentInChildren<BoxCollider2D>();
			box.size = picture.bounds.size;
			box.offset = picture.bounds.center;
			BuildingLife.RefitRoof(building);
		}
	}
}
