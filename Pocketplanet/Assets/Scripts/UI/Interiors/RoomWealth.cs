using Buildings;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
internal sealed class RoomWealth : MaskableGraphic
{
	const float Block = 5;
	const int FadeSteps = 20;
	WealthPattern pattern;
	int step = (int)WealthLevel.Comfortable * FadeSteps;
	int seed;
	bool industrial;

	public static RoomWealth Create(RectTransform picture, int seed, bool industrial = false)
	{
		var rect = OverlayFactory.CreateRect(picture, "Wealth");
		rect.sizeDelta = picture.rect.size;
		var layer = rect.gameObject.AddComponent<RoomWealth>();
		layer.raycastTarget = false;
		layer.seed = seed;
		layer.industrial = industrial;
		return layer;
	}

	public void Show(float wealth)
	{
		int next = Mathf.RoundToInt(wealth * FadeSteps);
		if (step == next)
			return;
		step = next;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		var room = rectTransform.rect;
		pattern ??= new WealthPattern(Mathf.FloorToInt(room.width / Block), Mathf.FloorToInt(room.height / Block), seed, industrial);
		foreach (var mark in pattern.Marks)
		{
			float strength = 1 - Mathf.Abs((float)step / FadeSteps - (int)mark.Level);
			if (strength > 0)
				Draw(mesh, mark, strength, room.min);
		}
	}

	static void Draw(VertexHelper mesh, WealthMark mark, float strength, Vector2 origin)
	{
		var min = origin + (Vector2)mark.Area.min * Block;
		var max = origin + (Vector2)mark.Area.max * Block;
		var color = mark.Color;
		color.a = (byte)(color.a * strength);
		int first = mesh.currentVertCount;
		mesh.AddVert(min, color, Vector4.zero);
		mesh.AddVert(new Vector3(min.x, max.y), color, Vector4.zero);
		mesh.AddVert(max, color, Vector4.zero);
		mesh.AddVert(new Vector3(max.x, min.y), color, Vector4.zero);
		mesh.AddTriangle(first, first + 1, first + 2);
		mesh.AddTriangle(first, first + 2, first + 3);
	}
}
