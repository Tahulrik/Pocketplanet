using UnityEngine;

namespace Buildings
{
	/// <summary>Gives a station another picture. Its plot has room for the widest one from the start.</summary>
	internal static class StationFront
	{
		public static Sprite TallerThan(Sprite front) => Resources.Load<Sprite>($"StationFronts/{front.name}Large");

		public static void Show(EmergencyStation station, Sprite picture)
		{
			station.ResetFacadeEffects();
			station.Facade.sprite = picture;
			var box = station.GetComponentInChildren<BoxCollider2D>();
			box.size = picture.bounds.size;
			box.offset = picture.bounds.center;
			BuildingLife.RefitRoof(station);
		}
	}
}
