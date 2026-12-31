using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The ship or plane between two terminals, small enough to tell apart from everything on the surface.
	internal sealed class RouteMiniature : MonoBehaviour
	{
		// Behind a bridge, which is drawn in the same order.
		const float Depth = 2f * Bridge.Depth;

		PairRoute route;
		PlanetFrame frame;
		SpriteRenderer picture;

		internal static void Launch(PairRoute route, PlanetFrame frame)
		{
			var miniature = new GameObject(route.First.Vehicle + " miniature").AddComponent<RouteMiniature>();
			miniature.route = route;
			miniature.frame = frame;
			miniature.picture = miniature.gameObject.AddComponent<SpriteRenderer>();
			miniature.picture.sprite = route.First.Miniature;
			miniature.picture.sortingOrder = route.First.MiniatureOrder;
		}

		void LateUpdate()
		{
			if (route.IsOver)
			{
				Destroy(gameObject);
				return;
			}
			var vehicle = route.Vehicle;
			picture.enabled = vehicle != null && !PlanetDistricts.IsUnderground;
			if (picture.enabled)
				Follow(vehicle);
		}

		void Follow(TransitTrain vehicle)
		{
			var course = route.Course;
			float travelled = course.Fold(vehicle.Arc);
			var place = course.At(travelled);
			var heading = route.IsOutbound ? course.DirectionAt(travelled) : -course.DirectionAt(travelled);
			transform.position = (Vector3)(frame.Center + place) + Vector3.forward * Depth;
			transform.rotation = Quaternion.FromToRotation(Vector3.right, heading);
			// Whatever is drawn from the side keeps its roof away from the planet.
			picture.flipY = Vector2.Dot(Vector2.Perpendicular(heading), place) < 0f;
			float toTerminal = Mathf.Min(travelled, course.Length - travelled);
			transform.localScale = Vector3.one * Mathf.Clamp01(toTerminal / TerminalView.HandoverDistance);
		}
	}
}
