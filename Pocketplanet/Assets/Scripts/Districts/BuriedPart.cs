using Buildings;
using UnityEngine;

/// <summary>The part of a held card that ends up underground, for its preview.</summary>
internal readonly struct BuriedPart
{
    internal Sprite Art { get; }
    internal Vector2 Size { get; }
    internal float Depth { get; }

    BuriedPart(Sprite art, Vector2 size, float depth)
    {
        Art = art;
        Size = size;
        Depth = depth;
    }

    internal static bool Of(GameObject prefab, float width, out BuriedPart part)
    {
        part = default;
        if (prefab.TryGetComponent<BuriedBuilding>(out var room))
            part = new BuriedPart(ArtOf(room), room.Size, BuriedBuilding.Depth);
        else if (prefab.TryGetComponent<SubwayStation>(out _))
            part = new BuriedPart(null, new Vector2(width, SubwayMap.Bottom - SubwayMap.Top), (SubwayMap.Top + SubwayMap.Bottom) / 2);
        else if (prefab.TryGetComponent<Building_PublicService_MissileSilo>(out _))
            part = new BuriedPart(DistrictArt.Tile(15), new Vector2(Mathf.Min(.9f, width * .83f), .8f), .48f);
        return part.Depth > 0;
    }

    static Sprite ArtOf(BuriedBuilding room) => room switch
    {
        Vault => VaultArt.Room,
        Generator => GeneratorArt.Whole,
        _ => DistrictArt.Tile(0)
    };
}
