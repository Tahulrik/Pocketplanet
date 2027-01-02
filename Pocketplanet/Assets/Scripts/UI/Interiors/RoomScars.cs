using Buildings;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
internal sealed class RoomScars : MaskableGraphic
{
	const float Block = 5;
	ScarPattern pattern;
	DamageStage stage;
	int seed;

	public static RoomScars Create(RectTransform picture, int seed)
	{
		var rect = OverlayFactory.CreateRect(picture, "Damage");
		rect.sizeDelta = picture.rect.size;
		var scars = rect.gameObject.AddComponent<RoomScars>();
		scars.raycastTarget = false;
		scars.seed = seed;
		return scars;
	}

	public void Show(DamageStage next)
	{
		if (stage == next)
			return;
		stage = next;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		if (stage == DamageStage.Intact)
			return;
		var room = rectTransform.rect;
		pattern ??= new ScarPattern(Mathf.FloorToInt(room.width / Block), Mathf.FloorToInt(room.height / Block), seed);
		foreach (var scar in pattern.Scars)
			if (scar.Stage <= stage)
				Draw(mesh, scar, room.min);
	}

	static void Draw(VertexHelper mesh, Scar scar, Vector2 origin)
	{
		var min = origin + (Vector2)scar.Area.min * Block;
		var max = origin + (Vector2)scar.Area.max * Block;
		int first = mesh.currentVertCount;
		mesh.AddVert(min, scar.Color, Vector4.zero);
		mesh.AddVert(new Vector3(min.x, max.y), scar.Color, Vector4.zero);
		mesh.AddVert(max, scar.Color, Vector4.zero);
		mesh.AddVert(new Vector3(max.x, min.y), scar.Color, Vector4.zero);
		mesh.AddTriangle(first, first + 1, first + 2);
		mesh.AddTriangle(first, first + 2, first + 3);
	}
}
