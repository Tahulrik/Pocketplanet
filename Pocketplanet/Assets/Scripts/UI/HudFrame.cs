using UnityEngine;
using UnityEngine.UI;

internal static class HudFrame
{
	public static readonly Color Ink = new Color32(32, 48, 77, 255);
	public static readonly Color Cream = new Color32(255, 246, 219, 255);
	public static readonly Color Mint = new Color32(94, 227, 181, 255);
	public static readonly Color Gold = new Color32(255, 204, 90, 255);
	public static readonly Color Slate = new Color32(52, 70, 105, 255);

	static Sprite light;
	static Sprite dark;
	static Sprite gold;
	static Sprite muted;
	static Sprite pointer;

	public static Sprite Light => light != null ? light : light = Create(Cream, Color.white, new Color32(162, 183, 197, 255));
	public static Sprite Dark => dark != null ? dark : dark = Create(Slate, new Color32(94, 119, 152, 255), new Color32(22, 36, 61, 255));
	public static Sprite Selected => gold != null ? gold : gold = Create(Gold, Cream, new Color32(219, 129, 56, 255));
	public static Sprite Disabled => muted != null ? muted : muted = Create(new Color32(159, 170, 182, 255), new Color32(190, 204, 211, 255), Slate);

	/// <summary>Rows of a pointer that lie over the edge of a light frame, so the two become one shape.</summary>
	public const int PointerOverlap = 3;

	/// <summary>A tip that points up and belongs to a light frame.</summary>
	public static Sprite Pointer => pointer != null ? pointer : pointer = CreatePointer();

	public static void Apply(Image image, Sprite sprite, float pixelSize)
	{
		image.sprite = sprite;
		image.type = Image.Type.Sliced;
		image.pixelsPerUnitMultiplier = 1f / pixelSize;
		image.color = Color.white;
	}

	static Sprite Create(Color face, Color shine, Color shade)
	{
		const int size = 13;
		var texture = CreateTexture(size, size);
		for (int y = 0; y < size; y++)
		for (int x = 0; x < size; x++)
		{
			int side = Mathf.Min(x, size - 1 - x);
			int edge = Mathf.Min(y, size - 1 - y);
			int depth = Mathf.Min(Mathf.Min(side, edge), side + edge - 2);
			Color color = depth < 0 ? Color.clear : depth == 0 ? Ink :
				y <= 2 ? shade : depth == 1 && (y >= size - 3 || x == 1) ? shine : face;
			texture.SetPixel(x, y, color);
		}
		return Finish(texture, Vector4.one * 5f);
	}

	static Sprite CreatePointer()
	{
		const int half = 4;
		const int width = half * 2 + 1;
		const int height = PointerOverlap + half + 1;
		var texture = CreateTexture(width, height);
		for (int y = 0; y < height; y++)
		for (int x = 0; x < width; x++)
		{
			int reach = half - Mathf.Max(0, y - PointerOverlap);
			int side = Mathf.Abs(x - half);
			texture.SetPixel(x, y, side > reach ? Color.clear : side == reach && y >= PointerOverlap ? Ink : Cream);
		}
		return Finish(texture, Vector4.zero);
	}

	static Texture2D CreateTexture(int width, int height) => new Texture2D(width, height, TextureFormat.RGBA32, false)
	{
		filterMode = FilterMode.Point,
		wrapMode = TextureWrapMode.Clamp,
		hideFlags = HideFlags.HideAndDontSave
	};

	static Sprite Finish(Texture2D texture, Vector4 border)
	{
		texture.Apply(false, true);
		var sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.one * 0.5f,
			100f, 0, SpriteMeshType.FullRect, border);
		sprite.hideFlags = HideFlags.HideAndDontSave;
		return sprite;
	}
}
