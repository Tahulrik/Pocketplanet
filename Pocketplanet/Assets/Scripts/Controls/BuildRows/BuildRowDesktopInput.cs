using PocketPlanet.Planet;
using UnityEngine;

[RequireComponent(typeof(BuildRowSelection))]
public class BuildRowDesktopInput : MonoBehaviour
{
	[SerializeField] KeyCode frontKey = KeyCode.Alpha1;
	[SerializeField] KeyCode middleKey = KeyCode.Alpha2;
	[SerializeField] KeyCode backKey = KeyCode.Alpha3;

	internal const KeyCode CycleKey = KeyCode.Tab;

	BuildRowSelection selection;

	public static bool IsLayerWheelHeld => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

	void Awake() => selection = GetComponent<BuildRowSelection>();

	void Update()
	{
		if (CityInterior.IsOpen)
			return;
		if (Input.GetKeyDown(frontKey))
			selection.Select(SurfaceRow.Front);
		else if (Input.GetKeyDown(middleKey))
			selection.Select(SurfaceRow.Middle);
		else if (Input.GetKeyDown(backKey))
			selection.Select(SurfaceRow.Back);
		else if (Input.GetKeyDown(CycleKey))
			selection.PushBack();

		PushWithWheel();
	}

	void PushWithWheel()
	{
		if (!IsLayerWheelHeld)
			return;
		var wheel = Input.mouseScrollDelta.y;
		if (wheel > 0f)
			selection.PushBack();
		else if (wheel < 0f)
			selection.PushForward();
	}
}
