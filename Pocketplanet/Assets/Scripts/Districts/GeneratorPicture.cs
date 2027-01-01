using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A diesel engine with a fuel gauge. It shakes and its fan spins while it gives power.</summary>
internal sealed class GeneratorPicture : IRoomPicture
{
    const float Scale = 5.8125f;
    const int CollapsedTile = 10;
    const float ShakesPerSecond = 14;
    const float FanSpeed = 540;
    const float LowFuel = .25f;
    static readonly Vector2 EnginePlace = new(-29, -13);
    static readonly Vector2 TankWindow = new(0, 0);
    static readonly Color Ready = new Color32(96, 214, 140, 255);
    static readonly Color Running = new Color32(255, 189, 74, 255);
    static readonly Color Low = new Color32(240, 92, 72, 255);

    readonly Image image, engine, fan, fuel, lamp;
    readonly BuriedFloors floors;
    readonly List<Image> tanks = new();
    bool? intact;

    public RectTransform Root => image.rectTransform;

    internal GeneratorPicture(Transform parent)
    {
        image = Part(parent, GeneratorArt.Room, Vector2.zero);
        engine = Part(Root, GeneratorArt.Engine, EnginePlace);
        fan = Part(engine.rectTransform, GeneratorArt.Fan, new Vector2(20, -4));
        fuel = Part(Root, GeneratorArt.Fuel, new Vector2(51, -6));
        fuel.type = Image.Type.Filled;
        fuel.fillMethod = Image.FillMethod.Vertical;
        lamp = Part(Root, GeneratorArt.Lamp, new Vector2(-6, 26));
        floors = new BuriedFloors(Root, () => GeneratorArt.Floor, floor => tanks.Add(floor.Fill(GeneratorArt.FloorFuel, TankWindow)));
    }

    static Image Part(Transform parent, Sprite art, Vector2 centre) => HouseWidgets.Panel(parent, art.texture.name,
        centre.x * Scale, centre.y * Scale, art.rect.width * Scale, art.rect.height * Scale, Color.white, art);

    internal void Show(Generator generator, bool running)
    {
        Stand(!generator.HasCollapsed);
        floors.Show(generator.Level);
        if (generator.HasCollapsed)
            return;
        float level = generator.Fuel / generator.Tank;
        fuel.fillAmount = level;
        foreach (var tank in tanks)
            tank.fillAmount = level;
        lamp.color = level <= LowFuel ? Low : running ? Running : Ready;
        float shake = running ? Mathf.Sign(Mathf.Sin(Time.time * ShakesPerSecond * Mathf.PI * 2)) * .5f : 0;
        engine.rectTransform.anchoredPosition = (EnginePlace + Vector2.up * shake) * Scale;
        if (running)
            fan.rectTransform.Rotate(0, 0, -FanSpeed * Time.deltaTime);
    }

    void Stand(bool standing)
    {
        if (intact == standing)
            return;
        intact = standing;
        image.sprite = standing ? GeneratorArt.Room : DistrictArt.Tile(CollapsedTile);
        engine.gameObject.SetActive(standing);
        fuel.gameObject.SetActive(standing);
        lamp.gameObject.SetActive(standing);
    }
}
