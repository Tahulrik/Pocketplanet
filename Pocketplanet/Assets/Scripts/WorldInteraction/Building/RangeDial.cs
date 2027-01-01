using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The whole planet as a small ring with the building on top, because a range is wider than the screen.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class RangeDial : MaskableGraphic
{
	const int SortingOrder = 57;
	const int Steps = 180;
	const float PanelSize = 210f;
	const float Left = 36f;
	const float BelowTallHeader = 430f;
	const float Gap = 16f;
	const float Inner = 58f;
	const float Outer = 74f;
	const float CoveredOuter = 86f;
	const float Pin = 11f;
	const int TitleSize = 28;
	static readonly Color32 Land = new Color32(96, 128, 112, 255);
	static readonly Color32 Sea = new Color32(44, 72, 120, 255);
	static readonly Color32 PinColor = new Color32(255, 249, 232, 255);

	LandMap land;
	float centre;
	ArcRange current;
	ArcRange grown;

	public static RangeDial Create(Transform owner)
	{
		var canvas = OverlayFactory.CreateOverlay(owner, "Range dial", SortingOrder);
		var panel = OverlayFactory.CreateImage(canvas.transform, "Panel", null, Vector2.one * PanelSize, Color.white);
		HudFrame.Apply(panel, HudFrame.Dark, 5f);
		panel.raycastTarget = false;
		var place = panel.rectTransform;
		place.anchorMin = place.anchorMax = place.pivot = Vector2.up;
		var hud = FindAnyObjectByType<CityHudLayout>();
		float header = hud != null && hud.TopLeftInset > 0f ? hud.TopLeftInset + Gap : BelowTallHeader;
		place.anchoredPosition = new Vector2(Left, -header);
		var dial = OverlayFactory.CreateRect(place, "Planet").gameObject.AddComponent<RangeDial>();
		dial.raycastTarget = false;
		OverlayFactory.CreateText(place, "Range", TitleSize).color = HudFrame.Cream;
		return dial;
	}

	public void Show(LandMap map, float arc, ArcRange covered, ArcRange afterwards)
	{
		land = map;
		centre = arc;
		current = covered;
		grown = afterwards;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		if (land == null)
			return;
		for (int i = 0; i < Steps; i++)
		{
			float middle = centre + (i + .5f) / Steps * current.Circumference;
			bool covered = grown.Contains(middle);
			var tint = current.Contains(middle) ? RangeBand.Covered : covered ? RangeBand.Added : land.IsSea(middle) ? Sea : Land;
			Quad(mesh, Around(i, Inner), Around(i + 1, Inner), covered ? CoveredOuter : Outer, tint);
		}
		var top = Vector2.up * (Inner - Pin - 4f);
		int first = mesh.currentVertCount;
		mesh.AddVert(top + Vector2.up * Pin, PinColor, Vector2.zero);
		mesh.AddVert(top + new Vector2(Pin, -Pin), PinColor, Vector2.zero);
		mesh.AddVert(top - new Vector2(Pin, Pin), PinColor, Vector2.zero);
		mesh.AddTriangle(first, first + 1, first + 2);
	}

	// Arcs run counterclockwise, as on the planet itself.
	static Vector2 Around(int step, float radius)
	{
		float angle = (float)step / Steps * 2f * Mathf.PI;
		return new Vector2(-Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
	}

	static void Quad(VertexHelper mesh, Vector2 start, Vector2 end, float outer, Color32 tint)
	{
		int first = mesh.currentVertCount;
		float stretch = outer / Inner;
		mesh.AddVert(start, tint, Vector2.zero);
		mesh.AddVert(start * stretch, tint, Vector2.zero);
		mesh.AddVert(end * stretch, tint, Vector2.zero);
		mesh.AddVert(end, tint, Vector2.zero);
		mesh.AddTriangle(first, first + 1, first + 2);
		mesh.AddTriangle(first, first + 2, first + 3);
	}
}
