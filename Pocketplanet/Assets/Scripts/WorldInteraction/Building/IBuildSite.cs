using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Knows where one kind of card may be let go, and what happens then.</summary>
public interface IBuildSite
{
	BuildSpot Find(Vector2 pointer);
	bool Build(BuildSpot spot);
}

/// <summary>Where a held card would land. The position is the real landing place, also when nothing fits there.</summary>
public readonly struct BuildSpot
{
	public BuildSpot(Vector2 position, PlacementReason reason, float width = 0f, Sprite picture = null, SurfaceRow? row = null)
	{
		Position = position;
		Reason = reason;
		Width = width;
		Picture = picture;
		Row = row;
	}

	public Vector2 Position { get; }
	public PlacementReason Reason { get; }
	public float Width { get; }
	/// <summary>How the card looks there, or null for its usual picture.</summary>
	public Sprite Picture { get; }
	/// <summary>The layer it will stand in, if the site chooses one.</summary>
	public SurfaceRow? Row { get; }
	public bool Fits => Reason == PlacementReason.None;
}
