using UnityEngine;

internal static class GeneratorArt
{
    const int PixelsPerUnit = 160;
    static Sprite whole, room, engine, fan, fuel, lamp, floor, floorFuel;

    internal static Sprite Whole => whole != null ? whole : whole = Load("Whole");
    internal static Sprite Room => room != null ? room : room = Load("Room");
    internal static Sprite Engine => engine != null ? engine : engine = Load("Engine");
    internal static Sprite Fan => fan != null ? fan : fan = Load("Fan");
    internal static Sprite Fuel => fuel != null ? fuel : fuel = Load("Fuel");
    internal static Sprite Lamp => lamp != null ? lamp : lamp = Load("Lamp");
    internal static Sprite Floor => floor != null ? floor : floor = Load("Floor");
    internal static Sprite FloorFuel => floorFuel != null ? floorFuel : floorFuel = Load("FloorFuel");

    static Sprite Load(string name)
    {
        var picture = Resources.Load<Texture2D>("Generators/" + name);
        return Sprite.Create(picture, new Rect(0, 0, picture.width, picture.height), Vector2.one * .5f, PixelsPerUnit, 0, SpriteMeshType.FullRect);
    }
}
