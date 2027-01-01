using System.Collections.Generic;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A vault with two shelves that fill up with gold, the lower one first, and then one on every floor below.</summary>
internal sealed class VaultPicture : IRoomPicture
{
    const int CollapsedTile = 10;
    static readonly Vector2 FloorShelf = new(0, 0);

    readonly Image image;
    readonly Sprite room;
    readonly Image[] shelves;
    readonly int perShelf;
    readonly BuriedFloors floors;
    readonly List<Image> floorGold = new();
    int shown = -1;
    int level;
    bool? intact;

    public RectTransform Root => image.rectTransform;

    VaultPicture(Transform parent, Sprite room, Sprite gold, float scale, int perShelf, params Vector2[] shelfCentres)
    {
        this.room = room;
        this.perShelf = perShelf;
        image = HouseWidgets.Panel(parent, "Vault", 0, 0, room.rect.width * scale, room.rect.height * scale, Color.white, room);
        shelves = new Image[shelfCentres.Length];
        for (int i = 0; i < shelves.Length; i++)
            shelves[i] = Shelf(gold, shelfCentres[i] * scale, gold.rect.size * scale);
        floors = new BuriedFloors(Root, () => VaultArt.Floor, floor => floorGold.Add(floor.Fill(VaultArt.FloorGold, FloorShelf)));
    }

    internal static VaultPicture Extra(Transform parent) => new(parent, VaultArt.Room, VaultArt.Stacks, 5.8125f,
        Treasury.VaultRoom / 2, new Vector2(31, -26), new Vector2(31, 10));

    internal static VaultPicture OfBank(Transform parent) => new(parent, VaultArt.Cellar, VaultArt.Bars, 5f,
        Treasury.BankRoom / 2, new Vector2(16, -8), new Vector2(16, 6));

    Image Shelf(Sprite gold, Vector2 centre, Vector2 size)
    {
        var shelf = HouseWidgets.Panel(Root, "Gold", centre.x, centre.y, size.x, size.y, Color.white, gold);
        shelf.type = Image.Type.Filled;
        shelf.fillMethod = Image.FillMethod.Horizontal;
        return shelf;
    }

    internal void Show(int gold, bool standing = true, int level = 1)
    {
        if (shown == gold && intact == standing && this.level == level)
            return;
        shown = gold;
        this.level = level;
        intact = standing;
        image.sprite = standing ? room : DistrictArt.Tile(CollapsedTile);
        for (int i = 0; i < shelves.Length; i++)
            shelves[i].fillAmount = standing ? Mathf.Clamp01((gold - i * perShelf) / (float)perShelf) : 0;
        floors.Show(level);
        for (int i = 0; i < floorGold.Count; i++)
            floorGold[i].fillAmount = Mathf.Clamp01((gold - LevelRules.At(BuriedRules.VaultRoom, i + 1)) / (float)Treasury.VaultRoom);
    }
}
