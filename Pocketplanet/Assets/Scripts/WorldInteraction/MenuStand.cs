using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Where the menu of a selected object is attached and which way it opens.</summary>
readonly struct MenuStand
{
	readonly GameObject target;
	readonly PlanetFrame frame;

	public IBuried Hole { get; }
	public ArchShape Shape { get; }
	public Vector2 Anchor { get; }
	/// <summary>What the camera should look at to show the object with its menu.</summary>
	public Vector2 Focus { get; }

	public MenuStand(GameObject target, PlanetFrame frame)
	{
		this.target = target;
		this.frame = frame;
		if (Buried.TryFind(target, out var hole))
		{
			Hole = hole;
			Shape = hole.MenuShape;
			Focus = Above(hole.Foot, hole.Size.y * .5f, frame);
			Anchor = Shape == ArchShape.Circle ? Focus : Above(hole.Foot, hole.Size.y, frame);
			return;
		}
		Hole = null;
		if (target.TryGetComponent<Buildings.AlienShip>(out var ship) && !ship.Hostile && ship.Flight != null)
		{
			Shape = ArchShape.Circle;
			Anchor = Focus = ship.Centre;
			return;
		}
		bool moving = ActorActionProvider.IsAirborne(target) || target.TryGetComponent<Buildings.VesselTarget>(out _);
		Shape = moving ? ArchShape.Circle : ArchShape.Surface;
		Focus = Anchor = moving ? (Vector2)target.transform.position
			: frame.ToWorld(new PlanetCoord(frame.ToCoord(target.transform.position).Arc, 0f));
	}

	/// <summary>How far the object reaches from the anchor, in all directions and in the direction the menu opens.</summary>
	public (float radius, float height) Measure()
	{
		if (Hole != null)
			return Shape == ArchShape.Circle
				? (Hole.Size.magnitude * .5f, Hole.Size.y * .5f)
				: (new Vector2(Hole.Size.x * .5f, Hole.Size.y).magnitude, Hole.Size.y);
		var size = WorldPicker.MeasureFrom(target, Anchor, (Anchor - frame.Center).normalized);
		return Shape == ArchShape.Circle ? (size.radius, size.radius) : size;
	}

	public Quaternion Rotation(Vector2 radial) => Shape switch
	{
		ArchShape.Circle => Quaternion.identity,
		ArchShape.Hanging => Quaternion.LookRotation(Vector3.forward, -radial),
		_ => Quaternion.LookRotation(Vector3.forward, radial)
	};

	static Vector2 Above(PlanetCoord foot, float height, PlanetFrame frame) =>
		frame.ToWorld(new PlanetCoord(foot.Arc, foot.Height + height));
}
