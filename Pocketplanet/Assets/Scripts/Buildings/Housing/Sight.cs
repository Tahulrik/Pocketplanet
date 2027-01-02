using UnityEngine;

namespace Buildings
{
	/// <summary>Whether the player could notice somebody appearing or vanishing at a spot.</summary>
	internal static class Sight
	{
		const float Margin = .08f;

		internal static bool IsVisible(Vector3 spot, Camera camera) => !ShowsWholePlanet(camera) && IsOnScreen(spot, camera);

		/// <summary>Whether any part of a picture is on the screen, however far out the view is.</summary>
		internal static bool Shows(Renderer picture, Camera camera)
		{
			var bounds = picture.bounds;
			var area = new Bounds(camera.WorldToViewportPoint(bounds.center), Vector3.zero);
			for (int x = -1; x <= 1; x += 2)
				for (int y = -1; y <= 1; y += 2)
					area.Encapsulate(camera.WorldToViewportPoint(bounds.center + Vector3.Scale(bounds.extents, new Vector3(x, y))));
			return area.max.x > 0 && area.min.x < 1 && area.max.y > 0 && area.min.y < 1;
		}

		// People are only a few pixels tall that far out.
		static bool ShowsWholePlanet(Camera camera) =>
			CameraRig.Controller != null && camera.orthographicSize > CameraRig.Controller.WidestSelectionOrtho;

		static bool IsOnScreen(Vector3 spot, Camera camera)
		{
			var point = camera.WorldToViewportPoint(spot);
			return point.z > 0 && point.x > -Margin && point.x < 1 + Margin && point.y > -Margin && point.y < 1 + Margin;
		}
	}
}
