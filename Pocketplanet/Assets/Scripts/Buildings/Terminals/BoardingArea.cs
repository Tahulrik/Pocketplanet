using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// What stands beside a terminal: the pier, and the ship or plane while it is here.
	// Buildings in the back layers are drawn smaller but the coast is not, so everything here undoes that scale.
	[RequireComponent(typeof(Terminal))]
	[DefaultExecutionOrder(-10)]
	public sealed class BoardingArea : MonoBehaviour
	{
		const int PlatformOrder = -6;

		[SerializeField] Sprite platform;
		[SerializeField, Tooltip("Every pair of terminals gets one of these, and keeps it.")] VesselParts[] fleet;
		[SerializeField] Vector2 platformPlace;
		[SerializeField] Vector2 vesselPlace;
		[SerializeField] bool bySea;
		[SerializeField, Tooltip("Added to every drawing order. The building itself is drawn at -3.")] int orderShift;

		Terminal terminal;
		RowDepthStyle style;
		Transform ground;
		SpriteRenderer deck;
		Vessel vessel;
		PairRoute shown;
		VesselApproach approach;
		float radius;
		Vector3 builtAt;
		int side = 1;

		/// <summary>Where the vessel stands: how far from the middle of the terminal, and how high.</summary>
		internal Vector2 Berth => vesselPlace;
		internal RouteMiniature Journey { get; set; }
		internal VesselLook LookOf(PairRoute route) => VesselLook.Pick(fleet, route.Number);

		void Awake()
		{
			terminal = GetComponent<Terminal>();
			Building.OnDestroyed += Collapse;
		}

		void OnDestroy() => Building.OnDestroyed -= Collapse;

		void Collapse(GameObject building)
		{
			if (building == gameObject && ground != null)
				ground.gameObject.SetActive(false);
		}

		void LateUpdate()
		{
			if (!terminal.Open)
				return;
			if (ground != null && builtAt != transform.position)
				Dismantle();
			if (ground == null)
				Build();
			ground.localScale = Vector3.one / RowDepth.Scale(style.Row);
			ShowVessel(terminal.Route);
		}

		// The terminal has moved, and the sea may be on its other side now.
		void Dismantle()
		{
			if (vessel != null)
				Remove(vessel);
			vessel = null;
			shown = null;
			if (deck != null)
				style.Forget(deck);
			Destroy(ground.gameObject);
			ground = null;
			vessel = null;
			deck = null;
			shown = null;
		}

		void Build()
		{
			builtAt = transform.position;
			var planet = PlanetHost.Active.Planet;
			radius = planet.Frame.Radius;
			// Arcs grow counter-clockwise, which is to the left for someone standing on the planet.
			if (bySea)
				side = -Beaches.SeaSide(planet.Surface.Profile, terminal.ReservedRange(planet)) >= 0 ? 1 : -1;
			approach = bySea ? new ShipApproach(vesselPlace) : new PlaneApproach(vesselPlace);
			style = GetComponent<RowDepthStyle>();
			ground = AddRoot("Boarding area", transform);
			if (platform != null)
			{
				deck = SlopePart.Add(ground, style, "Platform", platform, PlatformOrder + orderShift, Vector2.zero);
				Put(deck.transform, platformPlace);
			}
		}

		Transform AddRoot(string part, Transform parent)
		{
			var root = new GameObject(part).transform;
			root.gameObject.layer = gameObject.layer;
			root.SetParent(parent, false);
			return root;
		}

		void ShowVessel(PairRoute route)
		{
			if (route != null && route != shown)
				Replace(route);
			if (vessel == null)
				return;
			var pose = route?.Vehicle == null ? null : approach.PoseAt(route, terminal);
			vessel.Root.gameObject.SetActive(pose.HasValue);
			if (pose is { } here)
				Pose(here);
			vessel.Seat(pose.HasValue ? route.Vehicle : null);
		}

		void Replace(PairRoute route)
		{
			if (vessel != null)
				Remove(vessel);
			shown = route;
			var root = AddRoot(terminal.Vehicle, ground);
			vessel = new Vessel(root, style, Journey.Model, orderShift);
			VesselTarget.Attach(root.gameObject, Journey);
		}

		void Remove(Vessel old)
		{
			old.Seat(null);
			foreach (var part in old.Root.GetComponentsInChildren<SpriteRenderer>(true))
				style.Forget(part);
			Destroy(old.Root.gameObject);
		}

		void Pose(VesselPose pose)
		{
			Put(vessel.Root, pose.Place);
			Journey.AtTerminal(vessel.Root);
			vessel.Root.localScale = new Vector3(side * pose.Facing * pose.Size, pose.Size, 1f);
		}

		void Put(Transform part, Vector2 place)
		{
			part.localPosition = OnRim(place);
			part.localRotation = Quaternion.Euler(0f, 0f, -side * place.x / radius * Mathf.Rad2Deg);
		}

		// Follows the curve of the planet, so a place far from the building doesn't float.
		Vector2 OnRim(Vector2 place)
		{
			float angle = side * place.x / radius;
			return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * (radius + place.y) + Vector2.down * radius;
		}
	}
}
