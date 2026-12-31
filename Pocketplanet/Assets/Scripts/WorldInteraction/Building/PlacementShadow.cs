using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>A dark copy of a held building, standing on the ground where it will land.</summary>
[RequireComponent(typeof(ObjectSpawner))]
public sealed class PlacementShadow : MonoBehaviour
{
	const int SortingOrder = -1;
	const float RimInViewHeights = .004f;
	const float DepthTolerance = .05f;
	const float BuriedHeight = .3f;
	static readonly Color Shade = new Color(.3f, .38f, .55f, .8f);
	static readonly Color RefusedShade = new Color(.55f, .22f, .24f, .8f);
	static readonly Color RefusedRim = new Color32(226, 74, 62, 255);
	static readonly Vector2[] RimSides = { Vector2.left, Vector2.right, Vector2.up, Vector2.down };

	readonly SpriteRenderer[] rims = new SpriteRenderer[RimSides.Length];
	ObjectSpawner spawner;
	SpriteRenderer heldPicture;
	SpriteRenderer body;
	Material flat;
	Transform shadow;
	HudTooltip refusal;

	void Awake()
	{
		spawner = GetComponent<ObjectSpawner>();
		heldPicture = GetComponent<SpriteRenderer>();
		// The font shader fills a picture with one colour, and every build has it.
		flat = new Material(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.shader);
		shadow = new GameObject("Placement shadow").transform;
		shadow.gameObject.AddComponent<SortingGroup>().sortingOrder = SortingOrder;
		for (int i = 0; i < rims.Length; i++)
		{
			rims[i] = AddPicture("Rim", 0);
			rims[i].sharedMaterial = flat;
		}
		body = AddPicture("Body", 1);
		shadow.gameObject.SetActive(false);
		refusal = new HudTooltip(null);
	}

	SpriteRenderer AddPicture(string pictureName, int order)
	{
		var picture = new GameObject(pictureName).AddComponent<SpriteRenderer>();
		picture.transform.SetParent(shadow, false);
		picture.sortingOrder = order;
		return picture;
	}

	void OnDestroy()
	{
		if (shadow != null)
			Destroy(shadow.gameObject);
		Destroy(flat);
		refusal.Destroy();
	}

	void LateUpdate()
	{
		var spot = spawner.Spot;
		bool held = Camera.main != null && spawner.currentType == EventCategory.Building && spawner.SpawnFinger != null
			&& spot.Width > 0f && !spawner.SpawnFinger.IsOverGui;
		bool onGround = held && StandsOnGround(spot);
		shadow.gameObject.SetActive(onGround);
		if (onGround)
		{
			Stand(spot);
			Paint(spot);
		}
		if (held && !spot.Fits)
			refusal.Show(onGround ? WhyNot(spot.Reason) : "Needs free ground below land", "",
				Camera.main.WorldToScreenPoint(onGround ? TopOfShadow : spot.Position + spot.Position.normalized * BuriedHeight));
		else
			refusal.Hide();
	}

	static bool StandsOnGround(BuildSpot spot) => spot.Position.magnitude > Planet.Radius - DepthTolerance;

	void Stand(BuildSpot spot)
	{
		var frame = PlanetHost.Active.Planet.Frame;
		var row = spawner.prefab.TryGetComponent<IStandsAcrossLayers>(out _) ? null : BuildRowSelection.ActiveRow;
		shadow.SetPositionAndRotation(spot.Position, frame.UprightRotation(frame.ToCoord(spot.Position).Arc));
		shadow.localScale = Vector3.one * (row.HasValue ? RowDepth.Scale(row.Value) : 1f);
	}

	void Paint(BuildSpot spot)
	{
		var root = spawner.prefab.transform;
		var art = spawner.prefab.GetComponentInChildren<SpriteRenderer>();
		Vector2 offset = Vector2.Scale(root.InverseTransformPoint(art.transform.position), root.localScale);
		float rim = Camera.main.orthographicSize * 2f * RimInViewHeights / shadow.localScale.x;
		Copy(body, art, offset, spot.Fits ? Shade : RefusedShade);
		var edge = spot.Fits ? HudFrame.Mint : RefusedRim;
		for (int i = 0; i < rims.Length; i++)
			Copy(rims[i], art, offset + RimSides[i] * rim, edge);
	}

	void Copy(SpriteRenderer picture, SpriteRenderer art, Vector2 offset, Color color)
	{
		picture.sprite = heldPicture.sprite;
		picture.flipX = art.flipX;
		picture.color = color;
		picture.transform.localPosition = offset;
		picture.transform.localScale = art.transform.lossyScale;
	}

	Vector2 TopOfShadow => body.transform.position + shadow.up * body.sprite.bounds.max.y * body.transform.lossyScale.y;

	static string WhyNot(PlacementReason reason) => reason switch
	{
		PlacementReason.Water => "Can't build on water",
		PlacementReason.Occupied => "Too close to another building",
		PlacementReason.RowNotAllowed => "Not allowed in this layer",
		PlacementReason.NoBunker => "No bunker within reach",
		PlacementReason.NoMountain => "Needs a mountain",
		PlacementReason.NoMountainOrBeach => "Needs a mountain or a beach",
		PlacementReason.NoBeach => "Needs a coast",
		PlacementReason.NoSea => "Needs a sea to cross",
		PlacementReason.AlreadyBridged => "There is a bridge here already",
		PlacementReason.BiomeNotBuildable or PlacementReason.MissingBiomeTag or PlacementReason.ForbiddenBiomeTag => "Wrong kind of ground",
		_ => "Can't build here"
	};
}
