using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

public sealed class ActorActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) =>
		!target.TryGetComponent<Building>(out _) && !target.TryGetComponent<CitizenBehaviour>(out _)
		&& (IsActor(target) || IsVehicle(target));

	public static bool IsActor(GameObject target) =>
		(target.TryGetComponent<VesselTarget>(out var vessel) && vessel.Available)
		|| target.TryGetComponent<BlockZillaBehaviour>(out _) || target.TryGetComponent<Building_ConstructionSite>(out _)
		|| (target.TryGetComponent<WorldActor>(out var actor) && actor.isActiveAndEnabled)
		|| IsAirborne(target);

	public static bool IsVehicle(GameObject target) =>
		target.TryGetComponent<SpriteRenderer>(out var renderer) && VehicleSprites.Contains(renderer.sprite);

	public static bool IsAirborne(GameObject target) =>
		(target.TryGetComponent<AirborneAgent>(out var agent) && agent.isActiveAndEnabled && !target.TryGetComponent<CloudFormation>(out _))
		|| (target.TryGetComponent<WorldActor>(out var actor) && actor.isActiveAndEnabled && actor.Airborne)
		|| target.TryGetComponent<MeteorImpact>(out _) || target.TryGetComponent<MissileBehaviour>(out _);

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		if (!target.TryGetComponent<Building_ConstructionSite>(out _))
			yield return new ContextAction("Follow", _ => CameraRig.Controller.Follow(target.transform), icon: ActionIcons.Follow);
		if (CityInterior.HasInside(target))
			yield return InsideAction.For(target);
		yield return new ContextAction("Info", menu => menu.ShowInfo(Describe(target)), closesMenu: false, icon: ActionIcons.Info);
	}

	static string Describe(GameObject target)
	{
		if (target.TryGetComponent<BlockZillaBehaviour>(out var creature))
			return $"Blockzilla\nHealth {creature.Health:0} / {creature.MaxHealth:0}";
		if (target.TryGetComponent<Building_ConstructionSite>(out var site))
			return $"Construction\n{site.Progress * 100:0}% complete · {WorkTimes.Left(site.SecondsLeft)}";
		if (target.TryGetComponent<MissileBehaviour>(out var missile))
			return $"Missile\nSpeed {missile.Speed:0.0}";
		if (target.TryGetComponent<Military.GiantRobot>(out var robot))
			return robot.Describe();
		if (target.TryGetComponent<MeteorImpact>(out var meteor))
			return $"Meteor\nImpact radius {meteor.HitRadius:0.0}";
		if (PlanetDistricts.Current?.Orbit.Stations.At(target) is { } station)
			return station.Describe();
		if (target.TryGetComponent<AirborneAgent>(out var agent))
			return $"Altitude {agent.Position.Height:0.0} · Speed {agent.Velocity.magnitude:0.0}";
		var frame = PlanetHost.Active.Planet.Frame;
		var position = frame.ToCoord(target.transform.position);
		string location = $"Position {360f * position.Arc / frame.Circumference:0.#}°";
		if (target.TryGetComponent<Rigidbody2D>(out var body))
			return $"{location}\nSpeed {body.linearVelocity.magnitude:0.0}";
		return IsAirborne(target) ? $"{location}\nAltitude {position.Height:0.0}" : location;
	}
}
