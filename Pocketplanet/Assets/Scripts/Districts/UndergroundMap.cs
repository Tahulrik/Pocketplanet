using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class UndergroundMap
{
    internal const int SortingOrder = 20000;
    const float Units = 1000;
    const float ShadeWidth = 90;
    const float PlainPreviewOpacity = .4f;
    static readonly Color32 Closed = new(185, 95, 84, 255);
    readonly RectTransform root;
    readonly PlanetFrame frame;
    readonly ShelterNetwork network;
    readonly EntranceRoutes entrances;
    readonly EntranceDrawing ways;
    readonly EntranceDrawing plannedWays;
    readonly OccupancyTrack track;
    readonly Dictionary<Bunker, ShelterCabin> cabins = new();
    readonly RectTransform occupants;
    readonly Image preview;
    readonly RectTransform glow;
    readonly Canvas canvas;
    readonly CanvasGroup group;
    readonly RectTransform structures;
    readonly Subsoil soil;
    readonly SubwayMap subway;
    readonly VaultMap vaults;
    readonly GeneratorMap generators;
    readonly DigSites digs;
    bool changed = true;

    internal UndergroundMap(Transform parent, PlanetDistricts city)
    {
        frame = city.Planet.Frame;
        network = city.Network;
        entrances = city.Entrances;
        track = city.Planet.Underground.Track(0);
        canvas = OverlayFactory.CreateOverlay(parent, "Underground", SortingOrder);
        canvas.renderMode = RenderMode.WorldSpace;
        Object.Destroy(canvas.GetComponent<GraphicRaycaster>());
        Object.Destroy(canvas.GetComponent<CanvasScaler>());
        group = canvas.gameObject.AddComponent<CanvasGroup>();
        root = (RectTransform)canvas.transform;
        root.SetPositionAndRotation(frame.Center, Quaternion.identity);
        root.localScale = Vector3.one / Units;
        Panel(root, "Surface shade", 0, 0, ShadeWidth * Units, ShadeWidth * Units, new Color32(9, 21, 48, 82));
        float diameter = (frame.Radius - .065f) * 2 * Units;
        soil = new Subsoil(Panel(root, "Earth", 0, 0, diameter, diameter, Color.white), PlanetHost.Active.GetComponent<WorldMoodController>());
        ways = new EntranceDrawing(root, "Entrances", frame);
        structures = OverlayFactory.CreateRect(root, "Under the street");
        plannedWays = new EntranceDrawing(root, "Planned entrance", frame);
        subway = new SubwayMap(OverlayFactory.CreateRect(root, "Subway"), city);
        vaults = new VaultMap(OverlayFactory.CreateRect(root, "Vaults"), city);
        generators = new GeneratorMap(OverlayFactory.CreateRect(root, "Generators"), city);
        occupants = OverlayFactory.CreateRect(root, "Shelters");
        digs = new DigSites(OverlayFactory.CreateRect(root, "Dig sites"), city);
        preview = Panel(root, "Foundation", 0, 0, 930, 560, Color.white, DistrictArt.Tile(0));
        glow = CreateGlow();
        track.Changed += Mark;
        network.Changed += Mark;
        entrances.Changed += Mark;
        Fade(0);
    }

    internal float Opacity => group.alpha;
    internal bool Visible => canvas.gameObject.activeSelf;
    void Mark() => changed = true;

    internal void Dispose()
    {
        track.Changed -= Mark;
        network.Changed -= Mark;
        entrances.Changed -= Mark;
        soil.Dispose();
    }

    internal void Fade(float opacity)
    {
        group.alpha = opacity;
        if (Visible != opacity > 0)
            canvas.gameObject.SetActive(opacity > 0);
    }

    RectTransform CreateGlow()
    {
        var frame = Panel(root, "Selected", 0, 0, 0, 0, new Color32(255,215,105,46)).rectTransform;
        foreach (float side in new[] {0f, 1f})
        {
            Edge(frame, new Vector2(0, side), new Vector2(1, side), new Vector2(0, 10));
            Edge(frame, new Vector2(side, 0), new Vector2(side, 1), new Vector2(10, 0));
        }
        return frame;
    }

    static void Edge(RectTransform frame, Vector2 from, Vector2 to, Vector2 thickness)
    {
        var edge = Panel(frame, "Edge", 0, 0, 0, 0, Gold).rectTransform;
        edge.anchorMin = from;
        edge.anchorMax = to;
        edge.sizeDelta = thickness;
    }

    Vector2 At(float arc, float depth) => frame.Outward(arc) * ((frame.Radius - depth) * Units);

    void Place(RectTransform tile, float arc, float depth)
    {
        tile.anchoredPosition = At(arc, depth);
        tile.localRotation = frame.UprightRotation(arc);
    }

    internal SeekShelter Hit(Bunker b, Vector2 screen, Camera view) => cabins.TryGetValue(b, out var cabin) ? cabin.Hit(screen, view) : null;

    internal void Draw(GameObject selected, ObjectSpawner held, bool showsSubway)
    {
        if (changed)
            Build();
        if (showsSubway)
            subway.Draw();
        var person = selected != null && selected.TryGetComponent<CitizenBehaviour>(out var citizen) ? citizen.CurrentAction as SeekShelter : null;
        var shelters = network.Shelters;
        for (int i = 0; i < shelters.Count; i++)
            cabins[shelters[i]].Refresh(person, entrances.HasEntrance(shelters[i]));
        vaults.Draw();
        generators.Draw();
        digs.Draw();
        Preview(held);
        PreviewWays(held);
        Highlight(person == null && selected != null && selected.TryGetComponent<IBuried>(out var target) ? target : null);
    }

    void Highlight(IBuried target)
    {
        glow.gameObject.SetActive(target != null);
        if (target == null)
            return;
        glow.sizeDelta = target.Size * Units;
        Place(glow, target.Foot.Arc, -target.Foot.Height - target.Size.y / 2);
    }

    void Preview(ObjectSpawner held)
    {
        BuriedPart part = default;
        bool shown = held != null && held.OverWorld && BuriedPart.Of(held.prefab, held.Spot.Width, out part);
        preview.gameObject.SetActive(shown);
        if (!shown)
            return;
        preview.sprite = part.Art;
        preview.rectTransform.sizeDelta = part.Size * Units;
        Color tint = held.Spot.Fits ? GameHandler.Instance.selectionAvailable : GameHandler.Instance.selectionUnavailable;
        tint.a = part.Art != null ? tint.a : PlainPreviewOpacity;
        preview.color = tint;
        Place(preview.rectTransform, frame.ToCoord(held.Spot.Position).Arc, part.Depth);
    }

    void PreviewWays(ObjectSpawner held)
    {
        plannedWays.Begin();
        if (held != null && held.OverWorld && held.Spot.Fits && held.prefab.TryGetComponent<BunkerEntrance>(out _))
        {
            float arc = frame.ToCoord(held.Spot.Position).Arc;
            plannedWays.Add(arc, entrances.LeadsFrom(arc), GameHandler.Instance.selectionAvailable);
        }
        plannedWays.End();
    }

    void DrawWays()
    {
        ways.Begin();
        foreach (var route in entrances.All)
            ways.Add(route.Arc, route.Leads, route.Open ? Color.white : (Color)Closed);
        ways.End();
    }

    void Build()
    {
        changed = false;
        DrawWays();
        digs.Find(track);
        foreach (Transform child in structures)
        {
            child.gameObject.SetActive(false);
            Object.Destroy(child.gameObject);
        }
        foreach (var old in new List<Bunker>(cabins.Keys))
            if (old == null || !Contains(old))
            {
                Object.Destroy(cabins[old].Root.gameObject);
                cabins.Remove(old);
            }
        foreach (var tunnel in network.Passages)
        {
            var a = At(tunnel.A.Arc, .715f);
            var b = At(tunnel.B.Arc, .715f);
            Color color = tunnel.Open ? Color.white : (Color)Closed;
            var tube = Panel(structures, "Tunnel", 0, 0, (a-b).magnitude, 206, color, DistrictArt.Tile(9)).rectTransform;
            tube.anchoredPosition = (a+b)/2;
            tube.localRotation = frame.UprightRotation(tunnel.Gap.Center);
        }
        foreach (var entry in track.OccupantsIn(new ArcRange(0,frame.Circumference,frame.Circumference)))
            if (entry.Occupant is PlanetOccupant building && building.TryGetComponent<Building_PublicService_MissileSilo>(out var silo))
            {
                var shaft = Panel(structures, "Launch bay", 0, 0, Mathf.Min(900, entry.Range.Length * 830), 800,
                    Color.white, DistrictArt.Tile(15));
                Place(shaft.rectTransform, entry.Range.Center, .48f);
                UndergroundFinish.Add(shaft.rectTransform, "Military").Owner = silo;
            }
        foreach (var b in network.Shelters)
        {
            if (!cabins.ContainsKey(b))
            {
                var cabin = new ShelterCabin(occupants, b);
                Place(cabin.Root, b.Arc, Bunker.Depth);
                cabins.Add(b, cabin);
            }
            cabins[b].Finish.Owner = entrances.WayOut(b, null)?.Entrance;
        }
    }

    bool Contains(Bunker bunker)
    {
        foreach (var b in network.Shelters)
            if (b == bunker) return true;
        return false;
    }
}
