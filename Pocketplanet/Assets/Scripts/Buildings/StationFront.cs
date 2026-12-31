using UnityEngine;

namespace Buildings
{
	/// <summary>Swaps a station's picture for the taller one. The plot stays the same.</summary>
	internal static class StationFront
	{
		const string Suffix = "Large";

		public static void Enlarge(EmergencyStation station)
		{
			var facade = station.Facade;
			var picture = Resources.Load<Sprite>($"StationFronts/{facade.sprite.name}{Suffix}");
			if (picture == null)
			{
				Debug.LogError($"No taller picture for {facade.sprite.name}", station);
				return;
			}
			var box = station.GetComponentInChildren<BoxCollider2D>();
			float added = picture.bounds.size.y - facade.sprite.bounds.size.y;
			box.size += Vector2.up * added;
			box.offset += Vector2.up * (added / 2f);
			station.ResetFacadeEffects();
			facade.sprite = picture;
			BuildingLife.RefitRoof(station);
		}
	}
}
