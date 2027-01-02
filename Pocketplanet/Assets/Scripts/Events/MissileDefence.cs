using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Sends one missile after each meteor, from the nearest silo that can still hit it in time.</summary>
internal static class MissileDefence
{
	const float MissileRadius = .4f;

	internal static void Answer(MeteorImpact meteor)
	{
		if (PlanetDistricts.Current != null && PlanetDistricts.Current.Orbit.Lasers.Answers(meteor))
			return;
		if (!MissileBehaviour.IsChased(meteor) && NearestAbleTo(meteor) is { } silo)
			silo.Fire(meteor);
	}

	/// <summary>Its speed once the push it has just been given has worked.</summary>
	internal static Vector2 VelocityOf(MeteorImpact meteor)
	{
		var body = meteor.GetComponent<Rigidbody2D>();
		return body.linearVelocity + body.totalForce / body.mass * Time.fixedDeltaTime;
	}

	static Building_PublicService_MissileSilo NearestAbleTo(MeteorImpact meteor)
	{
		Building_PublicService_MissileSilo nearest = null;
		float shortest = float.PositiveInfinity;
		foreach (var silo in Object.FindObjectsByType<Building_PublicService_MissileSilo>())
		{
			float distance = (silo.transform.position - meteor.transform.position).sqrMagnitude;
			if (distance >= shortest || !silo.CanFire || !Reaches(silo, meteor))
				continue;
			nearest = silo;
			shortest = distance;
		}
		return nearest;
	}

	static bool Reaches(Building_PublicService_MissileSilo silo, MeteorImpact meteor) => MissileCourse.Reaches(
		PlanetHost.Active.Planet.Frame, silo.NextShaft, silo.transform.up, meteor.transform.position,
		VelocityOf(meteor), MissileRadius, Time.fixedDeltaTime);
}
