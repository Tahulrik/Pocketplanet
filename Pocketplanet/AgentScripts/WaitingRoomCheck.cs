using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Fills a subway station with residents, shows the hall, then lets a fire crew meet a full door. Result in Temp/controls-check.txt.
public static class WaitingRoomCheck
{
	const string Result = "Temp/controls-check.txt";
	static readonly StringBuilder log = new();
	static PlanetFrame frame;
	static LandMap land;

	public static string Run()
	{
		File.Delete(Result);
		_ = Write();
		return "Started";
	}

	static async Task Write()
	{
		log.Clear();
		Application.logMessageReceived += Note;
		try { await Check(); }
		catch (System.Exception problem) { log.AppendLine(problem.ToString()); }
		Application.logMessageReceived -= Note;
		Time.timeScale = 1;
		File.WriteAllText(Result, log.ToString());
	}

	static void Note(string text, string trace, LogType type)
	{
		if (type is LogType.Error or LogType.Exception)
			log.AppendLine("ERROR " + text + " " + trace.Split('\n')[0]);
	}

	// Scripts here can't see the game's internal members.
	static T Get<T>(object target, string name)
	{
		const BindingFlags members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
		for (var type = target as System.Type ?? target.GetType(); type != null; type = type.BaseType)
		{
			if (type.GetProperty(name, members) is { } property)
				return (T)property.GetValue(target is System.Type ? null : target);
			if (type.GetField(name, members) is { } field)
				return (T)field.GetValue(target is System.Type ? null : target);
		}
		throw new System.MissingMemberException(name);
	}

	static bool Travels(CitizenBehaviour person, string how) => Get<bool>(Get<object>(person, "Travel"), how);
	static System.Type Game(string name) => typeof(Building).Assembly.GetType(name, true);
	static object Subway => Get<object>(Get<object>(Game("PlanetDistricts"), "Current"), "Subway");

	static void Expect(bool good, string what) => log.AppendLine((good ? "ok    " : "WRONG ") + what);

	static async Task<bool> Until(System.Func<bool> done, float seconds)
	{
		float limit = Time.time + seconds;
		while (!done() && Time.time < limit)
			await Awaitable.NextFrameAsync();
		return done();
	}

	static async Task Check()
	{
		frame = PlanetHost.Active.Planet.Frame;
		land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
		var all = Resources.LoadAll<GameObject>("Buildings");
		var lands = Enumerable.Range(0, 480).Select(i => i * .1f).Where(arc => !land.IsSea(arc)).GroupBy(land.LandAt)
			.OrderByDescending(group => group.Count()).Take(2)
			.Select(group => group.OrderBy(arc => frame.Circumference - land.Walk(group.First(), arc)).ToList()).ToList();
		Building Put(string name, int at, float share) => Object.Instantiate(all.First(one => one.name == name),
			frame.ToWorld(new PlanetCoord(lands[at][(int)(share * (lands[at].Count - 1))], 0)), Quaternion.identity).GetComponent<Building>();
		Put("Building_Big_001", 0, .3f);
		Put("Building_Big_002", 0, .7f);
		Put("Building_Big_003", 0, .15f);
		Put("Building_Big_004", 0, .85f);
		var station = (SubwayStation)Put("SubwayStation", 0, .5f);
		Put("SubwayStation", 1, .5f);
		var shop = Put("Building_Normal_Store_Donut", 1, .8f).GetComponent<Building_Normal_Service>();
		await Until(() => Get<object>(station, "Stop") != null, 5);
		var hall = Get<WaitingRoom>(station, "WaitingRoom");
		var line = Subway;
		var settings = Get<TransitSettings>(line, "Settings");
		Expect(hall != null && hall.Places == 12, "the station has 12 places");
		Time.timeScale = 6;
		List<Citizen_Civilian> People() => WorldObjects.People.OfType<Citizen_Civilian>()
			.Where(one => one != null && !Travels(one, "Riding") && one.stats.CurrentStatus == Status.Alive).ToList();
		await Until(() => People().Count >= 14, 120);
		float speed = settings.Speed;
		settings.Speed = .001f;
		await Awaitable.WaitForSecondsAsync(7);
		log.AppendLine($"      {People().Count} residents, {People().Count(one => one.inBuilding)} indoors");
		foreach (var person in People().Where(one => one.inBuilding))
			person.CurrentAction?.StopAction();
		await Awaitable.NextFrameAsync();
		var crowd = People().Where(one => !one.inBuilding).Take(15).ToList();
		log.AppendLine($"      {crowd.Count} people sent across");
		foreach (var person in crowd)
		{
			person.transform.position = station.transform.position;
			person.CurrentAction = new BuyFromStore(person, shop);
		}
		await Awaitable.WaitForSecondsAsync(4);
		Time.timeScale = 1;
		Expect(hall.Taken == hall.Places, $"the hall is full: {hall.Taken} / {hall.Places}");
		var left = crowd.Where(one => !Travels(one, "Riding")).ToList();
		Expect(left.Count == crowd.Count - hall.Places && left.All(one => Travels(one, "StaysLocal") && one.CurrentAction is not BuyFromStore),
			$"{left.Count} turned away and doing something else: " + string.Join(", ", left.Select(one => one.CurrentAction?.GetType().Name ?? "idle")));
		log.AppendLine("      " + Game("SubwayReport").GetMethod("Describe", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new[] { line, hall }));

		BuildRowSelection.Active.Select(station.GetComponent<RowDepthStyle>().Row);
		GameHandler.Instance.CameraController.FocusOn(station.transform);
		await Awaitable.WaitForSecondsAsync(3);
		Expect(HouseInterior.Open(station), "the station opens");
		await Awaitable.WaitForSecondsAsync(2.5f);
		await Shot("hall-full");
		var button = GameObject.Find("Building Interior").GetComponentsInChildren<UnityEngine.UI.Button>();
		button.First(one => one.name == "Waiting room").onClick.Invoke();
		await Awaitable.WaitForSecondsAsync(.5f);
		await Shot("hall-room");
		button.First(one => one.name == crowd.First(two => Travels(two, "Riding")).name).onClick.Invoke();
		await Awaitable.WaitForSecondsAsync(.5f);
		await Shot("hall-person");
		button.First(one => one.name == "People").onClick.Invoke();
		await Awaitable.WaitForSecondsAsync(.5f);
		await Shot("hall-people");
		Object.Destroy(Object.FindAnyObjectByType<HouseInterior>().gameObject);
		await Awaitable.WaitForSecondsAsync(.5f);

		var fires = Put("Special_Building_BrandStation", 0, .4f);
		await Awaitable.WaitForSecondsAsync(1);
		var burning = Put("Building_Normal_Store_Barber", 1, .2f);
		await Awaitable.WaitForSecondsAsync(1);
		burning.MaxHealth = burning.Health = 100000;
		burning.StartFire();
		Time.timeScale = 4;
		CitizenBehaviour crew = null;
		await Until(() => (crew = WorldObjects.People.FirstOrDefault(one => one is Citizen_PublicServant_FireFighter && Travels(one, "IsTurnedAway"))) != null, 60);
		Expect(crew != null, "a fire crew meets the full door");
		if (crew == null)
			foreach (var one in WorldObjects.People.OfType<Citizen_PublicServant_FireFighter>())
				log.AppendLine($"      crew {one.CurrentAction?.CurrentActionTarget} riding {Travels(one, "Riding")}, hall {hall.Taken}, fire {burning.IsOnFire}");
		if (crew == null)
			return;
		await Awaitable.WaitForSecondsAsync(5);
		Expect(crew != null && Travels(crew, "IsTurnedAway") && crew.anim.GetInteger("Movement") == 0, "it stands still outside");
		Time.timeScale = 1;
		await Awaitable.WaitForSecondsAsync(1);
		await Shot("crew-outside");
		Time.timeScale = 4;
		settings.Speed = speed;
		Expect(await Until(() => crew == null || Travels(crew, "Riding"), 90) && crew != null, "it gets in after a departure");
		await Until(() => hall.Taken == 0, 200);
		Expect(hall.Taken == 0, $"the hall empties: {hall.Taken}");
	}

	static async Task Shot(string name)
	{
		await Awaitable.EndOfFrameAsync();
		ScreenCapture.CaptureScreenshot("Temp/" + name + ".png");
		await Awaitable.WaitForSecondsAsync(.3f);
	}
}
