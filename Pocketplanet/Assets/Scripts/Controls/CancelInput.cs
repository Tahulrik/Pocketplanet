using UnityEngine;

/// <summary>Right click or Escape. One press cancels one thing, so whoever uses it first takes it.</summary>
internal static class CancelInput
{
	const int RightButton = 1;
	static int usedFrame = -1;

	internal static bool TryUse()
	{
		if (usedFrame == Time.frameCount || !Input.GetMouseButtonDown(RightButton) && !Input.GetKeyDown(KeyCode.Escape))
			return false;
		usedFrame = Time.frameCount;
		return true;
	}
}
