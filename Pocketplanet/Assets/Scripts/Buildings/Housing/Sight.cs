using UnityEngine;

namespace Buildings
{
	/// <summary>Whether the player could notice somebody appearing or vanishing at a spot.</summary>
	internal static class Sight
	{
		const float Margin = .08f;

		internal static bool IsVisible(Vector3 spot, Camera camera) => !ShowsWholePlanet(camera) && IsOnScreen(spot, camera);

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
