using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	/// <summary>The normal ship or plane with everyone aboard, made small for its way between two terminals.</summary>
	internal abstract class MiniatureLook
	{
		// Straight towards or away from the planet's middle it keeps facing the way it did, or it would flip back and forth.
		const float ClearlySideways = .25f;

		readonly Vessel vessel;
		readonly RowDepthStyle style;
		Color lastTint = Color.white;
		int facing;

		protected MiniatureLook(GameObject body, VesselLook look, int order)
		{
			body.AddComponent<SortingGroup>().sortingOrder = order;
			var root = new GameObject("Vessel").transform;
			root.SetParent(body.transform, false);
			style = body.AddComponent<RowDepthStyle>();
			vessel = new Vessel(root, style, look, 0);
		}

		/// <summary>The distance is from where the one at the terminal takes over.</summary>
		protected abstract float SizeAt(float distance);

		protected virtual float GearExtension(float distance) => 0f;

		/// <summary>Which way the right side of the picture points. The horizon runs to the right along the ground.</summary>
		protected abstract Vector2 Level(Vector2 horizon, Vector2 heading, int facing);

		public void Hide()
		{
			vessel.Root.gameObject.SetActive(false);
			vessel.Seat(null);
		}

		/// <summary>The place is relative to the planet's middle.</summary>
		public void Show(TransitTrain vehicle, Vector2 place, Vector2 heading, float distance, Color tint)
		{
			var horizon = -Vector2.Perpendicular(place.normalized);
			Face(Vector2.Dot(heading, horizon));
			var level = Level(horizon, heading, facing);
			float size = SizeAt(distance);
			vessel.Root.gameObject.SetActive(true);
			vessel.Root.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(level.y, level.x) * Mathf.Rad2Deg);
			vessel.Root.localScale = new Vector3(facing * size, size, 1f);
			vessel.LowerGear(GearExtension(distance));
			vessel.Seat(vehicle);
			if (tint != Color.white || lastTint != Color.white)
				style.ApplyTint(tint);
			lastTint = tint;
		}

		void Face(float sideways)
		{
			if (facing == 0 || Mathf.Abs(sideways) > ClearlySideways)
				facing = sideways >= 0f ? 1 : -1;
		}
	}
}
