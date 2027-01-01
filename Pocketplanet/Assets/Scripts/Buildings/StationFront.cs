using UnityEngine;

namespace Buildings
{
	/// <summary>Gives a building that grows another picture. Its plot has room for the widest one from the start.</summary>
	internal static class StationFront
	{
		public static Sprite TallerThan(Sprite front) => Resources.Load<Sprite>($"StationFronts/{front.name}Large");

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
