using System;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using Buildings;
using Citizens;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class DistrictCheck
{
    static void Complete(Building_PublicService_MissileSilo silo)
    {
        const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
        var work = silo.GetType().GetProperty("Work", any).GetValue(silo);
        work.GetType().GetMethod("Resume", any).Invoke(work, new object[] { 1f });
    }

    static LeanTouch touch;
    static Vector2 center;
    static async Task Step(bool set, float amount)
    {
        void Call(string method, params object[] args) =>
            typeof(LeanTouch).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(touch, args);
        Call("BeginFingers");
        Call("AddFinger", 31, center + Vector2.up * Screen.height * amount, 1f, set);
        Call("EndFingers");
        Call("UpdateEvents");
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
    }

    static async Task Drag(float amount)
    {
        await Step(true,0);
        await Step(true,amount*.5f);
        await Step(true,amount);
        await Step(false,amount);
        await Step(false,amount);
        await Awaitable.WaitForSecondsAsync(.65f);
    }

    static async Task Tap(Vector2 position)
    {
        var old = center;
        center = position;
        await Step(true,0);
        await Step(false,0);
        await Step(false,0);
        center = old;
        await Awaitable.WaitForSecondsAsync(.22f);
    }

    static Button Option(string text) => Object.FindObjectsByType<Button>().FirstOrDefault(b =>
        b.isActiveAndEnabled && b.interactable && b.name == "Option" &&
        b.GetComponentInChildren<Text>()?.text.StartsWith(text) == true);

    static async Task DragCard(string text, Vector2 target, string picture)
    {
        var card = Option(text);
        Check(card != null, "Card " + text);
        var old = center;
        center = card.transform.position;
        await Step(true,0);
        center = target;
        await Step(true,0);
        await Awaitable.WaitForSecondsAsync(.3f);
        await Capture(picture);
        await Step(false,0);
        await Step(false,0);
        center = old;
        await Awaitable.WaitForSecondsAsync(.3f);
    }

    static async Task Press(string text)
    {
        var button = Option(text);
        Check(button != null, "Button " + text);
        button.onClick.Invoke();
        await Awaitable.WaitForSecondsAsync(.29f);
    }

    static void Check(bool success, string label)
    {
        if (!success) throw new Exception(label);
        Debug.Log("DISTRICT PASS " + label);
    }

    static async Task Capture(string name)
    {
        ScreenCapture.CaptureScreenshot("Temp/district-" + name + ".png");
        await Awaitable.WaitForSecondsAsync(.24f);
    }

    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        var game = GameHandler.Instance;
        game.AddGamePoints(80);
        var city = PlanetDistricts.Current;
        var network = city.Network;
        var frame = city.Planet.Frame;
        float offset = 1.36f;
        float arc = Enumerable.Range(0,480).Select(i => i*.1f).First(a => network.Vacant(a) &&
            network.Vacant(a-offset) && network.Vacant(a+offset));
        Vector2 At(float a,float depth=0) => frame.ToWorld(new PlanetCoord(a, -depth));
        var home = Object.Instantiate(game.LargeHouses[0], At(arc), frame.UprightRotation(arc)).GetComponent<Building_Normal_Residence>();
        var neighbour = Object.Instantiate(game.SmallHouses[0], At(arc-offset), frame.UprightRotation(arc-offset));
        await Awaitable.WaitForSecondsAsync(.7f);
        var old = home.transform.position;
        var anchor = new GameObject("Test longitude");
        anchor.transform.position = At(arc);
        game.CameraController.FocusOn(anchor.transform);
        await Awaitable.WaitForSecondsAsync(2);
        Debug.Log("DISTRICT camera "+game.CameraController.CurrentZoomAmount+" center "+frame.ToCoord(Camera.main.transform.position)+" site "+arc);
        center = new Vector2(Screen.width*.52f,Screen.height*.54f);
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        try
        {
            await Drag(-.06f);
            Check(!CityInterior.IsOpen, "Short pull springs back");
            await Drag(-.25f);
            await Capture("terrain");
            Check(GameObject.Find("Shelters"), "Full downward pull");
            int before = game.gamePoints;
            await DragCard("Bunker", Camera.main.WorldToScreenPoint(At(arc,Bunker.Depth)), "preview");
            Check(game.gamePoints == before - 3 && network.Shelters.Count == 1,
                $"Paid bunker under house ({before} to {game.gamePoints}, count {network.Shelters.Count})");
            var b = network.Shelters.First();
            b.BeginConstruction(1);
            Check(network.Distance(b.Arc,arc) < .05f, "Built where the finger let go");
            await Tap(Camera.main.WorldToScreenPoint(At(b.Arc-1.1f,Bunker.Depth)));
            await DragCard("Bunker", Camera.main.WorldToScreenPoint(At(b.Arc+.3f,Bunker.Depth)), "refused");
            Check(game.gamePoints == before - 3 && network.Shelters.Count == 1, "Occupied ground refuses a bunker for free");
            await Tap(Camera.main.WorldToScreenPoint(At(b.Arc,.2f)));
            Check(home.transform.position == old && !network.Vacant(b.Arc), "Independent surface");
            Check(city.Planet.Underground.Track(1).Count==0, "Deeper track available");
            var prefab = game.Specials.First(p=>p.GetComponent<Building_PublicService_MissileSilo>());
            Check(!city.Planet.Placement.Check(PlanetFootprint.For(prefab),b.Arc).IsValid, "Silo conflicts underground");
            var left = network.Build(arc+offset);
            var right = network.Build(arc-offset);
            Check(left!=null && right!=null, "Neighbouring plots");
            await Press("Link");
            await Tap(Camera.main.WorldToScreenPoint(At(left.Arc,Bunker.Depth)));
            Check(network.Connection(b,left)!=null, "Link by tapping adjacent shelter");
            Check(!network.Link(left,right), "No crossing a third bunker");
            Check(network.Link(b,right), "Second tunnel");
            await Tap(Camera.main.WorldToScreenPoint(At(b.Arc+.18f,Bunker.Depth)));
            await Press("+2 beds");
            Check(b.Capacity==6,"Bunk upgrade");
            await Press("Shelter");
            await Awaitable.WaitForSecondsAsync(2);
            Check(city.Emergency.Count>0,"Live emergency occupancy");
            await Capture("network");
            var stay = b.Beds.First(v=>v.Inside);
            var saved = stay.Self;
            Check(saved.inBuilding && !saved.GetComponentsInChildren<Collider2D>().Any(c=>c.enabled),"Shelter protection");
            int happy = saved.mood.Happiness;
            var mood = GameHandler.Instance.Mood;
            int cityHappy = mood.Happiness;
            var portrait = GameObject.Find("Civilian bunker") != null
                ? Object.FindObjectsByType<RectTransform>().First(t => t.name==saved.name && t.parent.name=="Civilian bunker")
                : throw new Exception("Missing portrait");
            await Tap(portrait.position);
            await Capture("resident");
            await Awaitable.WaitForSecondsAsync(12.7f);
            Debug.Log($"DISTRICT out of food {stay.IsOutOfFood}, happiness {happy} to {saved.mood.Happiness}, city {cityHappy} to {mood.Happiness}, inside {stay.Inside}");
            Check(stay.IsOutOfFood && saved.mood.Happiness < happy && mood.Happiness < cityHappy,"Prolonged stay lowers personal and planetary mood");
            await Press("All clear");
            Check(!saved.inBuilding && city.Emergency.Count==0 && !city.Emergency.Active,"All clear releases residents");
            home.StartFire();
            await Awaitable.WaitForSecondsAsync(1.7f);
            Check(city.Emergency.Active && city.Emergency.Count>0,"Fire starts evacuation");
            home.StopFire();
            saved = b.Beds.First(v=>v.Inside).Self;
            city.Impact(At(b.Arc),.46f,23);
            Check(b.Health==77,"Partial impact");
            home.Kill();
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            Check(saved!=null,"Sheltered citizen survives home loss");
            b.TakeDamage(100);
            await Awaitable.NextFrameAsync();
            Check(!b.Standing && b.Beds.Count==0 && network.Passages.Count==0,"Collapse unlinks and releases");
            await Capture("ruins");
            await Drag(.26f);
            Check(!CityInterior.IsOpen,"Back to street");
            var placement = city.Planet.Placement.FindAnywhere(PlanetFootprint.For(prefab),arc+3).Value;
            var site = game.ConstructionHandler.PlaceConstructionSite(prefab,
                game.ConstructionHandler.GetConstructionSiteSize(prefab),placement);
            Check(!network.Vacant(placement.Range.Center),"Silo scaffold reserves subsoil");
            site.BuildingProgress = 100;
            await Awaitable.WaitForSecondsAsync(2);
            var silo = Object.FindObjectsByType<Building_PublicService_MissileSilo>()
                .OrderBy(x=>Vector2.Distance(x.transform.position,At(placement.Range.Center))).First();
            await Awaitable.WaitForSecondsAsync(.6f);
            for(int step=0;step<12 && !silo.IsOperational;step++)
                await Awaitable.WaitForSecondsAsync(.5f);
            Check(silo.IsOperational,$"Operational launch site (constructing {silo.fromConstruction}, reserved {silo.GetComponent<PlanetOccupant>().IsReserved}, ready {silo.Ready})");
            Check(!network.Vacant(frame.ToCoord(silo.transform.position).Arc),"Silo blocks bunker");
            game.CameraController.FocusOn(silo.transform);
            await Awaitable.WaitForSecondsAsync(1.7f);
            await Drag(.25f);
            Check(GameObject.Find("Orbit"),"Full upward pull");
            Check(!GameObject.Find("Communications satellite"),"No launch without a pad");
            Check(silo.TryInstall(SiloPart.RocketPad,game),"Rocket pad installed");
            Complete(silo);
            await Awaitable.WaitForSecondsAsync(.4f);
            before = game.gamePoints;
            Check(!city.Orbit.Launch(silo),"No launch without a rocket");
            Check(silo.TryBuildRocket(game) && game.gamePoints==before-3,"Paid rocket");
            await Awaitable.WaitForSecondsAsync(RocketYard.BuildSeconds+.4f);
            await Press("Satellite");
            Check(city.Orbit.Count==1 && city.Orbit.Satellites==0,"Not in orbit while climbing");
            await Awaitable.WaitForSecondsAsync(RocketFlight.ClimbSeconds+1);
            Check(city.Orbit.Count==1 && city.Orbit.Satellites==1,"In orbit");
            await Capture("orbit");
            var satellite=GameObject.Find("Communications satellite");
            Vector2 satellitePoint = satellite.transform.position;
            var meteor=Object.Instantiate(game.MeteorHandler.meteor);
            meteor.transform.localScale = new Vector3(2,2,1);
            meteor.transform.position=satellitePoint+Vector2.right*.95f;
            await Awaitable.WaitForSecondsAsync(.13f);
            Check(city.Orbit.Count==0 && meteor.GetComponent<MeteorImpact>().isDestroyed,
                $"Mutual destruction (satellites {city.Orbit.Count}, meteor destroyed {meteor.GetComponent<MeteorImpact>().isDestroyed})");
            await Capture("collision");
            await Drag(-.26f);
            Check(!CityInterior.IsOpen,"Orbit to street");
            return "District checks passed";
        }
        finally
        {
            LeanTouch.Instances.Remove(touch);
            touch.enabled = true;
        }
    }
}
