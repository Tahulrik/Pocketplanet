using Unity.Cinemachine;
using UnityEngine;

internal sealed class HouseCamera
{
	readonly Camera camera;
	readonly CinemachineBrain brain;
	readonly Pose start;
	readonly float startSize;

	public HouseCamera(CameraController rig)
	{
		rig.CancelMotion();
		camera = rig.MainCam;
		start = new Pose(camera.transform.position, camera.transform.rotation);
		startSize = camera.orthographicSize;
		if (camera.TryGetComponent<CinemachineBrain>(out var activeBrain) && activeBrain.enabled)
		{
			brain = activeBrain;
			brain.enabled = false;
		}
	}

	public void Frame(SpriteRenderer facade, Bounds frame, Rect area, float amount)
	{
		Vector2 size = Vector2.Scale(frame.size, facade.transform.lossyScale);
		float unitsPerPixel = Mathf.Max(size.x / area.width, size.y / area.height);
		var offset = (area.center - camera.pixelRect.center) * unitsPerPixel;
		var rotation = facade.transform.rotation;
		var centre = facade.transform.TransformPoint(frame.center) - rotation * (Vector3)offset;
		centre.z = start.position.z;
		camera.orthographicSize = Mathf.Lerp(startSize, unitsPerPixel * camera.pixelHeight / 2f, amount);
		camera.transform.SetPositionAndRotation(Vector3.Lerp(start.position, centre, amount),
			Quaternion.Slerp(start.rotation, rotation, amount));
	}

	public void Restore()
	{
		if (camera == null)
			return;
		camera.transform.SetPositionAndRotation(start.position, start.rotation);
		camera.orthographicSize = startSize;
		if (brain != null)
			brain.enabled = true;
	}
}
