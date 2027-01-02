using UnityEngine;
using UnityEngine.UI;

public sealed class VersionLabel : MonoBehaviour
{
	const int BehindTheHud = -1;
	const int FontSize = 30;
	static readonly Vector2 Edge = new(24, 16);

	Canvas canvas;
	Text label;

	void Start()
	{
		canvas = OverlayFactory.CreateOverlay(transform, "Version", BehindTheHud);
		label = OverlayFactory.CreateText(canvas.transform, "v" + Application.version, FontSize);
		label.name = "Version label";
		label.alignment = TextAnchor.LowerLeft;
		label.color = HudFrame.Cream;
	}

	void LateUpdate() => label.rectTransform.offsetMin = Edge + Screen.safeArea.min / canvas.scaleFactor;
}
