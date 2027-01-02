using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A blow that hits every building within its reach once, and the cars of residents on the street.</summary>
internal static class AreaHit
{
	public static void Around(Vector2 centre, float reach, float damage, bool ignites = false)
	{
		if (GodMode.ProtectCity)
			return;
		Strike(Physics2D.OverlapCircleAll(centre, reach), damage, ignites);
		StrikeCars(centre, reach);
	}

	/// <summary>For what comes from above and may burst on a high roof: it also reaches the lower houses beside it.</summary>
	public static void DownToTheGround(Vector2 top, float reach, float damage, bool ignites = false)
	{
		if (GodMode.ProtectCity)
			return;
		var frame = PlanetHost.Active.Planet.Frame;
		var place = frame.ToCoord(top);
		float height = Mathf.Max(0f, place.Height);
		var middle = frame.ToWorld(new PlanetCoord(place.Arc, height / 2f));
		var size = new Vector2(reach * 2f, height + reach * 2f);
		float tilt = frame.UprightRotation(place.Arc).eulerAngles.z;
		Strike(Physics2D.OverlapCapsuleAll(middle, size, CapsuleDirection2D.Vertical, tilt), damage, ignites);
		StrikeCars(frame.ToWorld(new PlanetCoord(place.Arc, 0f)), reach);
	}

	static void StrikeCars(Vector2 centre, float reach)
	{
		foreach (var person in WorldObjects.People)
			if (person is Citizen_Civilian owner && owner != null)
				owner.StrikeCar(centre, reach);
	}

	static void Strike(Collider2D[] hits, float damage, bool ignites)
	{
		var struck = new HashSet<Building>();
		foreach (var hit in hits)
		{
			var building = hit.GetComponentInParent<Building>();
			if (building == null || !struck.Add(building))
				continue;
			building.TakeDamage(damage);
			// Nothing burns when it held out unharmed or time was turned back.
			if (ignites && building.Health < building.MaxHealth)
				building.StartFire();
		}
	}
}
