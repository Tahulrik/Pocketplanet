using UnityEngine;

/// <summary>Right click or Escape. One press cancels one thing, so whoever uses it first takes it.</summary>
internal static class CancelInput
{
	const int RightButton = 1;
	static int usedFrame = -1;

	internal static bool TryUse()
	{
		if (usedFrame == Time.frameCount || !IsRightClick && !Input.GetKeyDown(KeyCode.Escape))
			return false;
		usedFrame = Time.frameCount;
		return true;
	}

	// A second finger on the glass arrives as the right button too.
	static bool IsRightClick => Input.touchCount == 0 && Input.GetMouseButtonDown(RightButton);
}
