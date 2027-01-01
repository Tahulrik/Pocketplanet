using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// What stands beside a terminal: where people wait, and the ship or plane while it is here.
	// Buildings in the back layers are drawn smaller but the coast is not, so everything here undoes that scale.
	[RequireComponent(typeof(Terminal))]
	public sealed class BoardingArea : MonoBehaviour
	{
		const int CabinOrder = -9, FaceOrder = -8, HullOrder = -7, PlatformOrder = -6, QueueOrder = -5;

		[SerializeField] Sprite platform;
		[SerializeField] Sprite hull;
		[SerializeField] Sprite cabin;
		[SerializeField] Vector2 platformPlace;
		[SerializeField] Vector2 queueStart;
		[SerializeField] float queueSpacing = .09f;
		[SerializeField] int queuePlaces = 6;
		[SerializeField] Vector2 vesselPlace;
		[SerializeField, Tooltip("Where the vessel has got to when it has shrunk away.")] Vector2 departure;
		[SerializeField] Vector2[] seats = new Vector2[0];
		[SerializeField] bool bySea;
		[SerializeField, Tooltip("Added to every drawing order. The building itself is drawn at -3.")] int orderShift;

		Terminal terminal;
		RowDepthStyle style;
		Transform ground;
		Vector3 builtAt;
		SpriteRenderer deck;
		Vessel vessel;
		FigureCrowd queue;
		float radius;
		int side = 1;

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
			var route = terminal.Route;
			ShowQueue(route);
			ShowVessel(route);
		}

		// The terminal has moved, and the sea may be on its other side now.
		void Dismantle()
		{
			vessel.Seat(null);
			foreach (var part in ground.GetComponentsInChildren<SpriteRenderer>(true))
				style.Forget(part);
			Destroy(ground.gameObject);
			ground = null;
		}

		void Build()
		{
			builtAt = transform.position;
			var planet = PlanetHost.Active.Planet;
			radius = planet.Frame.Radius;
			// Arcs grow counter-clockwise, which is to the left for someone standing on the planet.
			if (bySea)
				side = -Beaches.SeaSide(planet.Surface.Profile, terminal.ReservedRange(planet)) >= 0 ? 1 : -1;
			style = GetComponent<RowDepthStyle>();
			ground = AddRoot("Boarding area", transform);
			if (platform != null)
			{
				deck = SlopePart.Add(ground, style, "Platform", platform, PlatformOrder + orderShift, Vector2.zero);
				Put(deck.transform, platformPlace);
			}
			queue = new FigureCrowd(ground, style, QueueOrder + orderShift);
			var root = AddRoot(terminal.Vehicle, ground);
			SlopePart.Add(root, style, "Cabin", cabin, CabinOrder + orderShift, Vector2.zero);
			SlopePart.Add(root, style, "Hull", hull, HullOrder + orderShift, Vector2.zero);
			vessel = new Vessel(root, style, seats, FaceOrder + orderShift);
		}

		Transform AddRoot(string part, Transform parent)
		{
			var root = new GameObject(part).transform;
			root.gameObject.layer = gameObject.layer;
			root.SetParent(parent, false);
			return root;
		}

		void ShowQueue(PairRoute route)
		{
			queue.Begin();
			int place = 0;
			if (route?.StopOf(terminal) is { } stop)
				for (int i = 0; i < route.Rides.Count && place < queuePlaces; i++)
					if (IsWaitingAt(stop, route.Rides[i].Trip))
						place = LineUp(route.Rides[i].Riders, place);
			queue.Finish();
		}

		int LineUp(IReadOnlyList<SubwayRider> riders, int place)
		{
			for (int i = 0; i < riders.Count && place < queuePlaces; i++)
				if (riders[i].Exists)
					queue.Place(riders[i].Person, OnRim(queueStart + Vector2.right * (queueSpacing * place++)));
			return place;
		}

		static bool IsWaitingAt(TransitStop stop, TransitTrip trip) => trip.Stage == TripStage.Waiting && trip.From == stop;

		void ShowVessel(PairRoute route)
		{
			var vehicle = route?.Vehicle;
			float gone = vehicle == null ? 1f : route.DistanceTo(terminal) / TerminalView.HandoverDistance;
			vessel.Root.gameObject.SetActive(gone < 1f);
			if (gone >= 1f)
				vehicle = null;
			else
				Pose(gone, route);
			vessel.Seat(vehicle);
		}

		void Pose(float gone, PairRoute route)
		{
			int wayOut = bySea ? 1 : WayOut(route);
			int facing = !bySea && route.IsHeadingFor(terminal) ? -wayOut : wayOut;
			Put(vessel.Root, vesselPlace + new Vector2(wayOut * departure.x, departure.y) * (gone * gone));
			float size = 1f - gone * gone;
			vessel.Root.localScale = new Vector3(side * facing * size, size, 1f);
		}

		// A ship can only leave over the water, a plane leaves towards the other airport.
		int WayOut(PairRoute route) => Vector2.Dot(route.WayOutOf(terminal), transform.right) >= 0f ? 1 : -1;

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
