using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Keeps, moves and shuts out workers through the windows, as a player would. Start the test level "Emergency Services" first.
// The report goes to Temp/workers.txt, pictures to Temp/workers-*.png.
public static class WorkerChoiceCheck
{
	const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
	static readonly StringBuilder log = new();

	static void Say(string line)
	{
		log.AppendLine($"{Time.time,6:0} {line}");
		File.WriteAllText("Temp/workers.txt", log.ToString());
	}

	static void Check(bool ok, string what) => Say((ok ? "ok      " : "FAILED  ") + what);
	static System.Type T(string name) => typeof(Building).Assembly.GetType(name, true);

	static object Get(object from, string path)
	{
		foreach (var name in path.Split('.'))
		{
			if (from == null)
				return null;
			object next = null;
			for (var type = from.GetType(); type != null; type = type.BaseType)
			{
				if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property) { next = property.GetValue(from); break; }
				if (type.GetField(name, Any | BindingFlags.DeclaredOnly) is { } field) { next = field.GetValue(from); break; }
			}
			from = next;
		}
		return from;
	}

	static object Call(object of, string name, params object[] with)
	{
		var type = of as System.Type ?? of.GetType();
		return type.GetMethods(Any).First(m => m.Name == name && m.GetParameters().Length == with.Length
			&& m.GetParameters().Zip(with, (p, a) => p.ParameterType.IsInstanceOfType(a)).All(fits => fits)).Invoke(of is System.Type ? null : of, with);
	}

	static List<object> Posts(Building place) => ((IEnumerable)Get(place, "Staff.Posts")).Cast<object>().ToList();
	static Citizen_Civilian Worker(object post) => Get(post, "Worker.Person") as Citizen_Civilian;
	static string State(Building place) => string.Join(", ", Posts(place).Select(post =>
		$"[{Get(post, "Rule")} {Name(Worker(post))}{(Get(post, "Worker.AtWork") is true ? "*" : "")} relief {Name(Get(post, "Relief.Person") as Citizen_Civilian)} team {string.Join("+", ((IEnumerable)Get(post, "Team")).Cast<Citizen_Civilian>().Select(Name))}]"));
	static string Name(Citizen_Civilian person) => person == null ? "-" : person.name;

	static IEnumerator Until(System.Func<bool> done, float seconds, string what)
	{
		float end = Time.time + seconds;
		while (!done() && Time.time < end)
			yield return null;
		Check(done(), what);
	}

	static IEnumerator Settle(float seconds = .4f)
	{
		float end = Time.unscaledTime + seconds;
		while (Time.unscaledTime < end)
			yield return null;
	}

	static IEnumerator Shoot(string name)
	{
		yield return Settle();
		yield return new WaitForEndOfFrame();
		var picture = ScreenCapture.CaptureScreenshotAsTexture();
		File.WriteAllBytes($"Temp/workers-{name}.png", picture.EncodeToPNG());
		Object.Destroy(picture);
	}

	// Presses what a finger at the middle of the button would hit.
	static void Tap(string name, int which = 0)
	{
		var button = Object.FindObjectsByType<Button>().Where(one => one.name == name && one.interactable)
			.OrderByDescending(one => one.transform.position.y).Skip(which).FirstOrDefault();
		if (button == null) { Check(false, $"There is no button {name}"); return; }
		TapAt(button);
	}

	static void TapAt(Button button)
	{
		var at = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, button.transform.position) };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(at, hits);
		var hit = hits.Count == 0 ? null : hits[0].gameObject.GetComponentInParent<Button>();
		if (hit != button) { Check(false, $"{button.name} is covered by {(hits.Count == 0 ? "nothing" : hits[0].gameObject.name)}"); return; }
		button.onClick.Invoke();
	}

	static bool CityMenuIsOpen => (bool)T("CityJobMenu").GetProperty("IsOpen", Any).GetValue(null);

	public static string Run() => Start(Live());

	/// <summary>Only the question when somebody is kept away from the plants.</summary>
	public static string Warning() => Start(KeptAway());

	static string Start(IEnumerator check)
	{
		log.Clear();
		File.Delete("Temp/workers.txt");
		GameHandler.Instance.StartCoroutine(Guarded(check));
		return "Started, see Temp/workers.txt";
	}

	static IEnumerator Guarded(IEnumerator check)
	{
		var steps = new Stack<IEnumerator>();
		steps.Push(check);
		while (steps.Count > 0)
		{
			object next = null;
			try
			{
				if (!steps.Peek().MoveNext()) { steps.Pop(); continue; }
				next = steps.Peek().Current;
			}
			catch (System.Exception problem) { Say("FAILED " + problem); break; }
			if (next is IEnumerator inner) { steps.Push(inner); continue; }
			yield return next;
		}
		Time.timeScale = 1;
		Say("DONE");
	}

	static HouseInterior Interior => Object.FindAnyObjectByType<HouseInterior>();

	static List<(RectTransform now, RectTransform next)> Slots => ((IEnumerable)Get(Interior, "inspector.slots.slots")).Cast<object>()
		.Select(pair => (Hole(Get(pair, "Item1")), Hole(Get(pair, "Item2")))).ToList();

	static RectTransform Hole(object view) => ((Image)Get(view, "frame")).rectTransform;

	static IEnumerator ShowRoom(Building place, int room, string picture)
	{
		Check(HouseInterior.Open(place), $"{place.name} opens with {Posts(place).Count} slots");
		yield return Settle(1.2f);
		Call(Interior, "ShowRoom", ((IEnumerable)Get(place, "InteriorRooms")).Cast<object>().ElementAt(room));
		yield return Shoot(picture);
		foreach (var (now, next) in Slots)
			Say($"hole {On(now).width:0} x {On(now).height:0}, next shift {On(next).width:0} x {On(next).height:0} pixels");
		CheckPlace(place.name);
	}

	static void CheckRule(Building place, int slot, string rule) =>
		Check(Get(Posts(place)[slot], "Rule").ToString() == rule, $"{place.name} slot {slot + 1} is {rule}");

	static IEnumerable<string> Choices => Object.FindObjectsByType<Button>().Where(one => one.transform.parent.name == "Card" && ((RectTransform)one.transform).rect.height > 150)
		.OrderBy(one => one.transform.position.x).Select(one => one.name);

	// The menu stays on the screen and off what it is about.
	static void CheckPlace(string what)
	{
		var menu = Object.FindObjectsByType<RectTransform>().FirstOrDefault(one => one.name == "Room details");
		if (menu == null) { Check(false, what + ": no menu"); return; }
		var area = On(menu);
		Check(area.xMin >= 0 && area.yMin >= 0 && area.xMax <= Screen.width && area.yMax <= Screen.height, $"{what}: the menu is on the screen {area}");
		if (HouseInterior.IsOpen && Get(Interior, "inspector.Room") != null)
		{
			var room = On((RectTransform)Get(Get(Interior, "inspector.Tile"), "Bounds"));
			Check(!room.Overlaps(area), $"{what}: the menu leaves the room free {room}");
		}
	}

	static Rect On(RectTransform rect)
	{
		var corners = new Vector3[4];
		rect.GetWorldCorners(corners);
		return Rect.MinMaxRect(corners.Min(c => c.x), corners.Min(c => c.y), corners.Max(c => c.x), corners.Max(c => c.y));
	}

	static IEnumerator Leave()
	{
		Object.Destroy(Object.FindAnyObjectByType<HouseInterior>().gameObject);
		yield return Settle(1);
	}

	static IEnumerator Live()
	{
		Time.timeScale = 8;
		var police = Object.FindAnyObjectByType<Building_PublicService_PoliceStation>();
		var power = Object.FindObjectsByType<UtilityPlant>().First(plant => plant.Service == UtilityKind.Power);
		yield return Until(() => Posts(police).Any(post => Get(post, "IsStaffed") is true) && Get(power, "Staff.AnyoneAtWork") is true, 120, "Police and power have workers by themselves");
		Time.timeScale = 1;

		yield return ShowRoom(police, 1, "1-police");
		foreach (var (option, rule) in new[] { ("First", "First"), ("Last", "Last"), ("Closed", "Closed"), ("Closed", "Automatic") })
		{
			Tap(option);
			yield return Shoot("2-" + rule);
			CheckRule(police, 0, rule);
		}
		Check(GameObject.Find("Room action") != null, "The room can still be upgraded from the same pop-up");
		yield return Leave();

		yield return ShowRoom(power, 0, "3-plant");
		Tap("Closed");
		yield return Shoot("4-warning");
		CheckPlace("Warning");
		CheckRule(power, 0, "Automatic");
		int points = GameHandler.Instance.gamePoints;
		Tap("Room action");
		yield return Settle();
		Check(points == GameHandler.Instance.gamePoints, "Answering the question costs no point");
		CheckRule(power, 0, "Closed");
		Tap("Closed");
		CheckRule(power, 0, "Automatic");
		yield return Leave();

		var chosen = Object.FindObjectsByType<Citizen_Civilian>().First(person => person.stats.CurrentStatus == Status.Alive && !person.inBuilding);
		GameHandler.Instance.CameraController.Follow(chosen.transform);
		yield return Settle(2);
		Call(Posts(police)[0], "TryKeep", chosen);
		Check((bool)Call(T("CityJobMenu"), "Open", chosen), "The citizen's jobs open");
		yield return Shoot("5-city");
		CheckPlace("City");
		Tap("Any job");
		yield return Settle();
		Check(Get(chosen, "KeptAt") == null && !CityMenuIsOpen, "They choose for themselves again");

		UnityEditor.PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
		UnityEditor.PlayModeWindow.SetCustomRenderingResolution(2560, 1600, "Tablet");
		yield return Settle();
		yield return ShowRoom(police, 1, "6-tablet");
		yield return Leave();
		UnityEditor.PlayModeWindow.SetCustomRenderingResolution(width, height, "Phone");
	}

	/// <summary>Rooms with many slots. Needs the test level "Every Building".</summary>
	public static string Many() => Start(Crowded());

	static IEnumerator Crowded()
	{
		Time.timeScale = 8;
		yield return Settle(4);
		Time.timeScale = 1;
		var station = Object.FindAnyObjectByType<Building_PublicService_MilitaryBase>();
		station.MaxWorkers = 4;
		foreach (var place in new Building[] { Object.FindAnyObjectByType<Office>(), station, Object.FindAnyObjectByType<Building_Normal_Service_Restaurant>(), Object.FindAnyObjectByType<Building_Normal_Service_Bank>() })
		{
			yield return ShowRoom(place, place is EmergencyStation ? 1 : 0, "20-" + place.GetType().Name);
			if (Posts(place).Count > 1)
			{
				TapAt(Slots[1].next.GetComponent<Button>());
				yield return Settle();
				Tap("Last");
				yield return Shoot("21-" + place.GetType().Name);
				CheckRule(place, 1, "Last");
				CheckRule(place, 0, "Automatic");
			}
			yield return Leave();
		}
	}

	static IEnumerator KeptAway()
	{
		var bank = Object.FindObjectsByType<Building_Normal_Service>().First(one => Get(one, "Staff") != null);
		var power = Object.FindObjectsByType<UtilityPlant>().First(plant => plant.Service == UtilityKind.Power);
		yield return Until(() => Get(power, "Staff.AnyoneAtWork") is true, 120, "Somebody runs the power plant");
		var people = Object.FindObjectsByType<Citizen_Civilian>();
		var bankName = Call(T("CharacterNames"), "Of", bank.gameObject) as string;
		yield return Choose(people[0], bank, bankName, asked: false, "With everybody well there is no question");
		Call(Get(people[0], "KeptAt"), "Release", people[0]);
		foreach (var person in people.Skip(2))
			person.stats.TakeDamage(person.stats.Health + 1);
		yield return Choose(people[0], bank, bankName, asked: true, "With two people left the question comes");
		yield return Shoot("10-kept-away");
		Check(Get(people[0], "KeptAt") == null, "Nobody is kept before the answer");
	}

	static IEnumerator Choose(Citizen_Civilian person, Building place, string placeName, bool asked, string what)
	{
		Call(T("CityJobMenu"), "Open", person);
		yield return Settle();
		Say($"{person.name} could go to {string.Join(", ", Choices)}");
		for (int page = 0; page < 5 && !Choices.Contains(placeName) && !Choices.Contains("Planet Bank"); page++)
		{
			Tap(">");
			yield return Settle();
		}
		Tap(Choices.Contains(placeName) ? placeName : "Planet Bank");
		yield return Settle();
		Check((GameObject.Find("Do it anyway") != null) == asked, what);
	}
}
