using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>A dark copy of a building on the ground, red where it doesn't fit.</summary>
internal sealed class BuildingShadow
{
	const int SortingOrder = -1;
	const float RimInViewHeights = .004f;
	static readonly Color Shade = new Color(.3f, .38f, .55f, .8f);
	static readonly Color RefusedShade = new Color(.55f, .22f, .24f, .8f);
	static readonly Color RefusedRim = new Color32(226, 74, 62, 255);
	static readonly Vector2[] RimSides = { Vector2.left, Vector2.right, Vector2.up, Vector2.down };

	readonly SpriteRenderer[] rims = new SpriteRenderer[RimSides.Length];
	readonly SpriteRenderer body;
	readonly Material flat;
	readonly Transform root;

	public BuildingShadow()
	{
		// The font shader fills a picture with one colour, and every build has it.
		flat = new Material(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.shader);
		root = new GameObject("Placement shadow").transform;
		root.gameObject.AddComponent<SortingGroup>().sortingOrder = SortingOrder;
		for (int i = 0; i < rims.Length; i++)
		{
			rims[i] = AddPicture("Rim", 0);
			rims[i].sharedMaterial = flat;
		}
		body = AddPicture("Body", 1);
		Hide();
	}

	public Vector2 Top => body.transform.position + root.up * body.sprite.bounds.max.y * body.transform.lossyScale.y;

	SpriteRenderer AddPicture(string title, int order)
	{
		var picture = new GameObject(title).AddComponent<SpriteRenderer>();
		picture.transform.SetParent(root, false);
		picture.sortingOrder = order;
		return picture;
	}

	/// <summary>Without a row it has the same size in every layer.</summary>
	public void Show(Vector2 position, SurfaceRow? row, Sprite sprite, FacadePose pose, bool fits)
	{
		var frame = PlanetHost.Active.Planet.Frame;
		root.gameObject.SetActive(true);
		root.SetPositionAndRotation(position, frame.UprightRotation(frame.ToCoord(position).Arc));
		root.localScale = Vector3.one * (row.HasValue ? RowDepth.Scale(row.Value) : 1f);
		Paint(body, sprite, fits ? Shade : RefusedShade);
		pose.Put(body);
		float rim = Camera.main.orthographicSize * 2f * RimInViewHeights / root.localScale.x;
		for (int i = 0; i < rims.Length; i++)
		{
			Paint(rims[i], sprite, fits ? HudFrame.Mint : RefusedRim);
			pose.Put(rims[i], RimSides[i] * rim);
		}
	}

	static void Paint(SpriteRenderer picture, Sprite sprite, Color color)
	{
		picture.sprite = sprite;
		picture.color = color;
	}

	public void Hide() => root.gameObject.SetActive(false);

	public void Destroy()
	{
		if (root != null)
			Object.Destroy(root.gameObject);
		Object.Destroy(flat);
	}
}
