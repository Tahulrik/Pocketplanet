using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>A place on a roof. Whatever stands there is shaded with the building's layer.</summary>
	internal sealed class Perch
	{
		const int ParkedOrder = 2;

		readonly Transform spot;

		internal Perch(Transform spot) => this.spot = spot;

		internal bool Exists => spot != null;
		internal PlanetCoord Place => Reach.Frame.ToCoord(spot.position);

		internal bool Holds(Transform vehicle) => Exists && vehicle.parent == spot;

		internal void Take(SpriteRenderer picture)
		{
			var vehicle = picture.transform;
			vehicle.SetParent(spot, false);
			vehicle.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			vehicle.localScale = Vector3.one;
			picture.flipX = false;
			picture.sortingOrder = ParkedOrder;
			if (spot.GetComponentInParent<RowDepthStyle>() is { } layer)
				foreach (var part in vehicle.GetComponentsInChildren<SpriteRenderer>(true))
					layer.SetBaseColor(part, Color.white);
		}

		internal void Release(Transform vehicle)
		{
			if (!Holds(vehicle))
				return;
			var layer = spot.GetComponentInParent<RowDepthStyle>();
			vehicle.SetParent(null);
			vehicle.localScale = Vector3.one;
			foreach (var part in vehicle.GetComponentsInChildren<SpriteRenderer>(true))
			{
				if (layer != null)
					layer.Forget(part);
				part.color = Color.white;
			}
		}
	}
}
