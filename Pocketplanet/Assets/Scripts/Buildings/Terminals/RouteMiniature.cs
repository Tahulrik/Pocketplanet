using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The small ship or plane between two terminals.
	[DefaultExecutionOrder(-10)]
	internal sealed class RouteMiniature : MonoBehaviour
	{
		// Behind a bridge, which is drawn in the same order.
		const float Depth = 2f * Bridge.Depth;

		PairRoute route;
		PlanetFrame frame;
		MiniatureLook look;
		RowDepthStyle firstRow, secondRow;

		internal bool IsShip { get; private set; }
		internal bool HasVehicle => route.Vehicle != null && !route.IsOver;
		internal VesselLook Model { get; private set; }
		GameObject atTerminal;
		internal GameObject VisibleModel => atTerminal != null && atTerminal.activeInHierarchy ? atTerminal : gameObject;

		internal void AtTerminal(Transform model)
		{
			atTerminal = model.gameObject;
			if (transform.position != model.position)
				transform.position = model.position;
		}

		internal static void Launch(PairRoute route, PlanetFrame frame)
		{
			var miniature = new GameObject(route.First.Vehicle + " miniature").AddComponent<RouteMiniature>();
			miniature.route = route;
			miniature.frame = frame;
			miniature.firstRow = route.First.GetComponent<RowDepthStyle>();
			miniature.secondRow = route.Second.GetComponent<RowDepthStyle>();
			miniature.IsShip = route.First is Harbor;
			miniature.Model = route.First.BoardingArea.LookOf(route);
			miniature.look = route.First.CreateMiniature(miniature.gameObject, miniature.Model);
			VesselTarget.Attach(miniature.gameObject, miniature);
			route.First.BoardingArea.Journey = miniature;
			route.Second.BoardingArea.Journey = miniature;
			route.First.RefreshActions();
			route.Second.RefreshActions();
		}

		void LateUpdate()
		{
			if (route.IsOver)
			{
				Destroy(gameObject);
				return;
			}
			if (route.Vehicle is not { At: null } || PlanetDistricts.IsUnderground)
				look.Hide();
			else if (route.Fall is { } fall)
				Show(fall);
			else
				Follow(route.Vehicle);
		}

		void Show(CrashDive fall)
		{
			float travelled = route.Travelled;
			transform.position = (Vector3)fall.Place + Vector3.forward * Depth;
			look.Show(route.Vehicle, fall.Place - frame.Center, fall.Heading, Mathf.Min(travelled, route.Course.Length - travelled), Color.white);
		}

		void Follow(TransitTrain vehicle)
		{
			var course = route.Course;
			float travelled = course.Fold(vehicle.Arc);
			float fromFirst = travelled - course.FirstApproach, fromSecond = course.Length - course.SecondApproach - travelled;
			// A terminal that is gone shows no full-size ship, so then the miniature sails on to the end.
			if (IsShip && (fromFirst <= 0f && route.Uses(route.First) || fromSecond <= 0f && route.Uses(route.Second)))
			{
				look.Hide();
				return;
			}
			var place = course.At(travelled);
			transform.position = (Vector3)(frame.Center + place) + Vector3.forward * Depth;
			look.Show(vehicle, place, route.IsOutbound ? course.DirectionAt(travelled) : -course.DirectionAt(travelled),
				Mathf.Min(fromFirst, fromSecond), TintAt(fromFirst, fromSecond));
		}

		Color TintAt(float fromFirst, float fromSecond)
		{
			// On short sea crossings both shores can be in view at once.
			float fade = Mathf.Min(1.5f, (fromFirst + fromSecond) * .5f);
			float distance = Mathf.Min(fromFirst, fromSecond);
			var row = fromFirst < fromSecond ? firstRow : secondRow;
			if (row == null || distance >= fade || fade <= 0f)
				return Color.white;
			return Color.Lerp(RowDepth.Tint(row.Row), Color.white, Mathf.SmoothStep(0f, 1f, distance / fade));
		}
	}
}
