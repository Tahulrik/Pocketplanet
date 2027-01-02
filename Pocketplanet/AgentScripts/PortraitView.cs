// Puts the Game view back to an upright phone after a check that ran sideways.
public static class PortraitView
{
	public static string Run()
	{
		UnityEditor.PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
		if (width > height)
			UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1080, 1920, "Portrait");
		return $"was {width} x {height}";
	}
}
