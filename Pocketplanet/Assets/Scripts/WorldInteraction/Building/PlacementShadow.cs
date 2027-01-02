using PocketPlanet.Planet;
using Buildings;
using UnityEngine;

/// <summary>A dark copy of a held building, standing on the ground where it will land.</summary>
[RequireComponent(typeof(ObjectSpawner))]
public sealed class PlacementShadow : MonoBehaviour
{
	const float DepthTolerance = .05f;
	const float BuriedHeight = .3f;

	ObjectSpawner spawner;
	SpriteRenderer heldPicture;
	BuildingShadow shadow;
	HudTooltip refusal;

	void Awake()
	{
		spawner = GetComponent<ObjectSpawner>();
		heldPicture = GetComponent<SpriteRenderer>();
		shadow = new BuildingShadow();
		refusal = new HudTooltip(null);
	}

	void OnDestroy()
	{
		shadow.Destroy();
		refusal.Destroy();
	}

	void LateUpdate()
	{
		var spot = spawner.Spot;
		bool held = Camera.main != null && spawner.currentType == EventCategory.Building && spawner.SpawnFinger != null
			&& spot.Width > 0f && !spawner.SpawnFinger.IsOverGui;
		bool onGround = held && StandsOnGround(spot);
		if (onGround)
			Stand(spot);
		else
			shadow.Hide();
		if (held && !spot.Fits)
			refusal.Show(onGround ? WhyNot(spot.Reason) : "Needs free ground below land", "",
				Camera.main.WorldToScreenPoint(onGround ? shadow.Top : spot.Position + spot.Position.normalized * BuriedHeight));
		else
			refusal.Hide();
	}

	static bool StandsOnGround(BuildSpot spot) => spot.Position.magnitude > Planet.Radius - DepthTolerance;

	void Stand(BuildSpot spot)
	{
		var art = spawner.prefab.GetComponentInChildren<SpriteRenderer>();
		var row = spawner.prefab.TryGetComponent<IStandsAcrossLayers>(out _) ? null : spot.Row;
		shadow.Show(spot.Position, row, heldPicture.sprite, FacadePose.Of(spawner.prefab, art), spot.Fits);
	}

	internal static string WhyNot(PlacementReason reason) => reason switch
	{
		PlacementReason.Water => "Can't build on water",
		PlacementReason.Occupied => "Too close to another building",
		PlacementReason.RowNotAllowed => "Not allowed in this layer",
		PlacementReason.NoMountain => "Needs a mountain",
		PlacementReason.NoMountainOrBeach => "Needs a mountain or a beach",
		PlacementReason.NoDesertMountain => "Needs a desert mountain",
		PlacementReason.NoSnow => "Needs a mountain with snow",
		PlacementReason.NoCountryside => "Needs a green mountain or open grassland",
		PlacementReason.NoResortGround => "Needs a mountain, a coast or open grassland",
		PlacementReason.NoBeach => "Needs a coast",
		PlacementReason.NoSea => "Needs a sea to cross",
		PlacementReason.AlreadyBridged => "There is a bridge here already",
		PlacementReason.BridgeAtHarbor => "Bridge on Front. Place the harbor on Middle or Back",
		PlacementReason.HarborAtLanding => "Move the harbor to Middle or Back first",
		PlacementReason.BridgeNeedsFront => "Switch to Front to place a bridge",
		PlacementReason.BiomeNotBuildable or PlacementReason.MissingBiomeTag or PlacementReason.ForbiddenBiomeTag => "Wrong kind of ground",
		_ => "Can't build here"
	};
}
