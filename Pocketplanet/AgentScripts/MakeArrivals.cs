using System.Linq;
using UnityEditor;
using UnityEngine;

// Builds the clean plants, the attractions, the office and the clean factory from the robot hangar's prefab. Only needs to run again if one of them changes.
// The track of the rollercoasters comes from "make-attraction-art.py paths > Temp/coasters.txt".
public static class MakeArrivals
{
    const string Landmarks = "Assets/Resources/Buildings/Landmarks/";
    const int InFront = -2;
    const int Cars = 3;
    const float BoxPixelsPerUnit = 860f;
    const int OfficePrice = 6;

    public static string Run()
    {
        AssetDatabase.Refresh();
        MakePlant("SolarFarm", "Solar farm", 0, new Vector2(1.24f, .56f), wall =>
            Animate(wall, "SolarShine", 7, Vector2.zero, 14f, 0, 4f));
        MakePlant("WindFarm", "Wind farm", 0, new Vector2(1.18f, .97f), wall =>
        {
            Animate(wall, "WindBlades", 8, new Vector2(-.465f, .675f), 9f, 0);
            Animate(wall, "WindBlades", 8, new Vector2(.475f, .755f), 8f, 3);
            Animate(wall, "WindBlades", 8, new Vector2(.165f, .935f), 7f, 6);
        });
        MakePlant("SpringWaterworks", "Spring waterworks", 1, new Vector2(1.3f, .74f), wall =>
        {
            Animate(wall, "FallingWater", 4, new Vector2(-.49f, .05f), 8f, 0);
            Animate(wall, "WaterWheel", 5, new Vector2(-.175f, .245f), 6f, 0);
        });
        MakeAttractions();
        MakeWorkplaces();
        MakeTimeMachine();
        return "Saved";
    }

    static void MakePlant(string name, string title, int service, Vector2 size, System.Action<Transform> furnish) =>
        Make(name, "CleanPlant", size, size.x + .1f, furnish, plant =>
        {
            plant.FindProperty("title").stringValue = title;
            plant.FindProperty("service").enumValueIndex = service;
        });

    static void MakeAttraction(string name, string type, string title, Vector2 size, float plot, System.Action<Transform> furnish) =>
        Make(name, type, size, plot, furnish, attraction => attraction.FindProperty("title").stringValue = title);

    static void MakeAttractions()
    {
        MakeAttraction("Casino", "Casino", "Casino", new Vector2(1.1f, .76f), 1.8f, wall =>
        {
            OnlyAt(1, Animate(wall, "CasinoLights", 3, Vector2.zero, 5f, 0));
            OnlyAt(2, Animate(wall, "TallCasinoLights", 3, Vector2.zero, 5f, 0));
            OnlyAt(3, Animate(wall, "GrandCasinoLights", 12, Vector2.zero, 8f, 0));
        });
        MakeAttraction("Circus", "Circus", "Traveling circus", new Vector2(1.84f, .9f), 1.94f, wall =>
        {
            Animate(wall, "CircusLights", 3, Vector2.zero, 4f, 0);
            Animate(wall, "Flag", 4, new Vector2(-.25f, .83f), 6f, 0);
            Animate(wall, "Juggler", 6, new Vector2(.47f, .02f), 7f, 0).sortingOrder = InFront + 1;
        });
        MakeAttraction("Zoo", "AttractionBuilding", "Zoo", new Vector2(2f, .64f), 2.1f, wall =>
        {
            Animate(wall, "Giraffe", 8, new Vector2(-.84f, .06f), 1.6f, 0);
            Animate(wall, "Elephant", 8, new Vector2(.21f, .06f), 2f, 0, 3f, true);
            Animate(wall, "Penguin", 4, new Vector2(.74f, .14f), 7f, 0, 1.5f, true);
            Animate(wall, "Penguin", 4, new Vector2(.87f, .24f), 6f, 0, 2.3f, true);
            Animate(wall, "ZooFences", 1, Vector2.zero, 1f, 0).sortingOrder = InFront + 1;
            AddStroll(wall, (-.1f, 0f, -.42f), (-.1f, 0f, -.62f), (-.1f, 0f, -.75f), (-.04f, 0f, .3f), (-.04f, 0f, .48f), (-.04f, 0f, .7f), (-.04f, 0f, .86f));
        });
        MakeAttraction("ThemePark", "ThemePark", "Theme park", new Vector2(1.5f, .9f), 2.24f, wall =>
        {
            AddCoaster(wall, 2);
            AddCoaster(wall, 3);
            var wheel = Animate(wall, "BigWheel", 6, new Vector2(-.315f, .475f), 5f, 0);
            wheel.sortingOrder = InFront + 1;
            wheel.gameObject.AddComponent(Game("BigWheel"));
            Animate(wall, "Flag", 4, new Vector2(.4f, .61f), 6f, 0);
        });
        MakeAttraction("GardenPyramid", "AttractionBuilding", "Garden pyramid", new Vector2(1.3f, .8f), 1.4f, wall =>
            Animate(wall, "PyramidWater", 4, new Vector2(-.05f, .25f), 8f, 0));
        MakeAttraction("StarObservatory", "AttractionBuilding", "Star observatory", new Vector2(1f, .8f), 1.1f, wall =>
        {
            Animate(wall, "Telescope", 12, new Vector2(.005f, .5f), .8f, 0);
            Animate(wall, "Stars", 4, Vector2.zero, 3f, 0);
        });
    }

    static void MakeWorkplaces()
    {
        Make("Office", "Office", new Vector2(.92f, .58f), 1.02f, _ => { }, office =>
        {
            office.FindProperty("fullFront").objectReferenceValue = Front("OfficeTall");
        }, OfficePrice);
        var factory = AssetDatabase.LoadAssetAtPath<GameObject>(Landmarks + "Factory.prefab");
        var van = new SerializedObject(factory.GetComponent("Factory")).FindProperty("van").objectReferenceValue;
        Make("CleanFactory", "CleanFactory", new Vector2(.92f, .59f), 1.02f, _ => { }, clean =>
        {
            clean.FindProperty("fullFront").objectReferenceValue = Front("CleanFactoryTall");
            clean.FindProperty("van").objectReferenceValue = van;
        });
    }

    // The picture has a wide empty rim, so only the box itself becomes the sprite.
    static void MakeTimeMachine()
    {
        const string path = "Assets/Graphics/Vehicles/TimeMachine.asset";
        var box = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (box == null)
        {
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Graphics/Vehicles/Tardis.png");
            box = Sprite.Create(picture, new Rect(226, 0, 149, 259), new Vector2(.5f, 0f), BoxPixelsPerUnit, 0, SpriteMeshType.FullRect);
            AssetDatabase.CreateAsset(box, path);
        }
        Make("TimeMachine", "TimeMachine", box.bounds.size, box.bounds.size.x + .1f, _ => { }, _ => { }, front: box);
    }

    static Sprite Front(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Graphics/Blockwork/{name}.png");

    static void OnlyAt(int level, SpriteRenderer part)
    {
        part.gameObject.SetActive(level == 1);
        SetLevel(part.gameObject, level);
    }

    static void SetLevel(GameObject part, int level)
    {
        var mark = new SerializedObject(part.AddComponent(Game("LevelPart")));
        mark.FindProperty("level").intValue = level;
        mark.ApplyModifiedPropertiesWithoutUndo();
    }

    static void AddCoaster(Transform wall, int level)
    {
        var rails = new GameObject("Coaster" + level) { layer = wall.gameObject.layer };
        rails.transform.SetParent(wall, false);
        rails.SetActive(false);
        SetLevel(rails, level);
        var coaster = new SerializedObject(rails.AddComponent(Game("Coaster")));
        var points = System.IO.File.ReadAllLines("Temp/coasters.txt").Select(line => line.Split(' ')).Where(point => point[0] == level.ToString()).ToArray();
        var track = coaster.FindProperty("track");
        var covered = coaster.FindProperty("covered");
        track.arraySize = covered.arraySize = points.Length;
        for (int i = 0; i < points.Length; i++)
        {
            track.GetArrayElementAtIndex(i).vector2Value = new Vector2(Number(points[i][1]), Number(points[i][2]));
            covered.GetArrayElementAtIndex(i).boolValue = points[i][3] == "1";
        }
        var cars = coaster.FindProperty("cars");
        cars.arraySize = Cars;
        for (int i = 0; i < Cars; i++)
        {
            var car = Still(rails.transform, wall, "CoasterCar", 0);
            car.sortingOrder = InFront + 1;
            cars.GetArrayElementAtIndex(i).objectReferenceValue = car;
        }
        coaster.ApplyModifiedPropertiesWithoutUndo();
    }

    // Each goes from a door at the first place to a view at the last, at the height in between.
    static void AddStroll(Transform wall, params (float Door, float Height, float View)[] places)
    {
        var stroll = new SerializedObject(wall.gameObject.AddComponent(Game("Stroll")));
        var spots = stroll.FindProperty("spots");
        spots.arraySize = places.Length;
        for (int i = 0; i < places.Length; i++)
        {
            var spot = spots.GetArrayElementAtIndex(i);
            spot.FindPropertyRelative("door").vector2Value = new Vector2(places[i].Door, places[i].Height);
            spot.FindPropertyRelative("view").vector2Value = new Vector2(places[i].View, places[i].Height);
        }
        stroll.ApplyModifiedPropertiesWithoutUndo();
    }

    static System.Type Game(string type) => System.Type.GetType($"Buildings.{type}, Assembly-CSharp");

    static float Number(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

    static void Make(string name, string type, Vector2 size, float plot, System.Action<Transform> furnish, System.Action<SerializedObject> set, int price = 0, Sprite front = null)
    {
        var root = PrefabUtility.LoadPrefabContents(Landmarks + "RobotHangar.prefab");
        try
        {
            root.name = name;
            ReplaceBuilding(root, type, set);
            var wall = root.transform.Find("Graphics/Building");
            wall.GetComponent<SpriteRenderer>().sprite = front != null ? front : Front(name);
            furnish(wall);
            var collider = root.GetComponentInChildren<BoxCollider2D>();
            collider.size = size;
            collider.offset = Vector2.up * size.y / 2f;
            var footprint = new SerializedObject(root.GetComponent("PlanetFootprint"));
            footprint.FindProperty("width").floatValue = plot;
            footprint.ApplyModifiedPropertiesWithoutUndo();
            var cost = new SerializedObject(root.GetComponent("EventCost"));
            cost.FindProperty("Cost").intValue = price;
            cost.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, Landmarks + name + ".prefab");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void ReplaceBuilding(GameObject root, string type, System.Action<SerializedObject> set)
    {
        var hangar = root.GetComponent("RobotHangar");
        var from = new SerializedObject(hangar);
        var plant = new SerializedObject(root.AddComponent(System.Type.GetType($"Buildings.{type}, Assembly-CSharp")));
        for (var field = from.GetIterator(); field.Next(true);)
            if (!field.propertyPath.StartsWith("m_"))
                plant.CopyFromSerializedPropertyIfDifferent(field);
        set(plant);
        plant.ApplyModifiedPropertiesWithoutUndo();
        Object.DestroyImmediate(hangar);
    }

    static SpriteRenderer Animate(Transform wall, string name, int count, Vector2 place, float speed, int first, float rest = 0f, bool waits = false)
    {
        var renderer = Still(wall, wall, name, first);
        renderer.transform.localPosition = place;
        var loop = new SerializedObject(renderer.gameObject.AddComponent(System.Type.GetType("Buildings.PictureLoop, Assembly-CSharp")));
        loop.FindProperty("picturesPerSecond").floatValue = speed;
        loop.FindProperty("restSeconds").floatValue = rest;
        loop.FindProperty("showsFirstAtRest").boolValue = waits;
        loop.FindProperty("first").intValue = first;
        var pictures = loop.FindProperty("pictures");
        pictures.arraySize = count;
        for (int i = 0; i < count; i++)
            pictures.GetArrayElementAtIndex(i).objectReferenceValue = Picture(name + i);
        loop.ApplyModifiedPropertiesWithoutUndo();
        return renderer;
    }

    static SpriteRenderer Still(Transform parent, Transform wall, string name, int number)
    {
        var part = new GameObject(name) { layer = wall.gameObject.layer };
        part.transform.SetParent(parent, false);
        var renderer = part.AddComponent<SpriteRenderer>();
        renderer.sharedMaterial = wall.GetComponent<SpriteRenderer>().sharedMaterial;
        renderer.sprite = Picture(name + number);
        renderer.sortingOrder = InFront;
        return renderer;
    }

    static Sprite Picture(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Graphics/CleanPlants/{name}.png")
        ?? AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Graphics/Attractions/{name}.png");
}
