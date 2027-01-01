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
		var at = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, button.transform.position) };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(at, hits);
		var hit = hits.Count == 0 ? null : hits[0].gameObject.GetComponentInParent<Button>();
		if (hit != button) { Check(false, $"{name} is covered by {(hits.Count == 0 ? "nothing" : hits[0].gameObject.name)}"); return; }
		button.onClick.Invoke();
	}

	static string TopRow() => Object.FindObjectsByType<Button>().Where(one => one.transform.parent.name == "Rows").OrderByDescending(one => one.transform.position.y).First().name;

	static bool WindowIsOpen => (bool)T("JobWindow").GetProperty("IsOpen", Any).GetValue(null);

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

	static IEnumerator Live()
	{
		Time.timeScale = 8;
		var police = Object.FindAnyObjectByType<Building_PublicService_PoliceStation>();
		var power = Object.FindObjectsByType<UtilityPlant>().First(plant => plant.Service == UtilityKind.Power);
		yield return Until(() => Posts(police).Any(post => Get(post, "IsStaffed") is true) && Get(power, "Staff.AnyoneAtWork") is true, 120, "Police and power have workers by themselves");
		Say("police " + State(police) + "  power " + State(power) + "  people " + WorldObjects.People.Count(p => p is Citizen_Civilian));
		Time.timeScale = 1;

		Check(HouseInterior.Open(police), "The station opens");
		yield return Settle(1.5f);
		Call(Get(Object.FindAnyObjectByType<HouseInterior>(), "inspector"), "Select", ((IEnumerable)Get(police, "InteriorRooms")).Cast<object>().ElementAt(1));
		yield return Shoot("1-room");
		Tap("Workers");
		Check(WindowIsOpen, "The list of workers opens");
		yield return Shoot("2-slots");
		Tap("+  Add a worker");
		yield return Shoot("3-citizens");
		var chosen = Object.FindObjectsByType<Citizen_Civilian>().First(person => Call(T("CharacterNames"), "Of", person.gameObject) as string == TopRow());
		Tap(Call(T("CharacterNames"), "Of", chosen.gameObject) as string);
		yield return Settle();
		if (GameObject.Find("Question") != null) { Say("asked first"); yield return Shoot("3b-question"); Tap("Do it anyway"); }
		var post = Get(chosen, "KeptAt");
		Check(post != null && Get(post, "Place") as Building == police, $"{chosen.name} is kept at the station");
		yield return Shoot("4-kept");
		Time.timeScale = 8;
		yield return Until(() => Worker(post) == chosen && Get(post, "Worker.AtWork") is true, 120, "They come and take over the slot");
		Say("police " + State(police));
		chosen.stats.TakeDamage(chosen.stats.Health + 1);
		yield return Until(() => Worker(post) != chosen, 5, "Somebody kept who faints frees the slot for the time being");
		yield return Until(() => Worker(post) == chosen && Get(post, "Worker.AtWork") is true, 400, "They come back to their slot after they fainted");
		Say("police " + State(police));
		Time.timeScale = 1;
		Tap("First");
		Check(Get(Posts(police)[0], "Rule").ToString() == "First", "The first slot is filled first");
		yield return Settle();
		Say("police " + State(police));
		yield return Shoot("5-rules");
		Tap("Auto");
		yield return Settle();
		Tap("Close");
		yield return Settle();
		Check(!WindowIsOpen && HouseInterior.IsOpen, "Closing the window leads back to the room");
		Object.Destroy(Object.FindAnyObjectByType<HouseInterior>().gameObject);
		yield return Settle(1);

		Check((bool)Call(T("JobWindow"), "Open", power), "The plant's list opens");
		yield return Settle();
		Tap("Closed");
		yield return Shoot("6-warning");
		Check(Get(Posts(power)[0], "Rule").ToString() == "Automatic", "Nothing happens before the answer");
		Tap("Cancel");
		Tap("Close");
		yield return Settle();

		chosen = Object.FindObjectsByType<Citizen_Civilian>().First(person => person.stats.CurrentStatus == Status.Alive && !person.inBuilding && person != chosen);
		GameHandler.Instance.CameraController.Follow(chosen.transform);
		yield return Settle(3);
		Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(chosen.gameObject);
		yield return Settle(1);
		yield return Shoot("8-menu");
		Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(null);
		Call(Posts(power)[0], "TryKeep", chosen);
		Check((bool)Call(T("JobWindow"), "Open", chosen), "The citizen's jobs open");
		yield return Shoot("7-jobs");
		Tap("Let them choose their own job");
		yield return Settle();
		Check(Get(chosen, "KeptAt") == null && !WindowIsOpen, "They choose for themselves again");

		UnityEditor.PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
		UnityEditor.PlayModeWindow.SetCustomRenderingResolution(2560, 1600, "Tablet");
		yield return Settle();
		Call(T("JobWindow"), "Open", police);
		yield return Shoot("9-tablet");
		Tap("Close");
		UnityEditor.PlayModeWindow.SetCustomRenderingResolution(width, height, "Phone");
		yield return Settle();

		var shop = Object.FindObjectsByType<Building_Normal_Service>().First(one => Get(one, "Staff") != null);
		Call(T("JobWindow"), "Open", shop);
		yield return Settle();
		Tap("Closed");
		Tap("Close");
		Time.timeScale = 8;
		yield return Settle(3);
		Check(Worker(Posts(shop)[0]) == null && Get(shop, "Trading") is false, $"{shop.name} stays closed");
		Say("power " + State(power) + "  police " + State(police) + "  shop " + State(shop));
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
		Call(T("JobWindow"), "Open", person);
		yield return Settle();
		var row = Object.FindObjectsByType<Button>().Where(one => one.transform.parent.name == "Rows").Select(one => one.name).ToList();
		Say($"{person.name} could go to {string.Join(", ", row)}");
		Tap(row.Contains(placeName) ? placeName : "Planet Bank");
		yield return Settle();
		Check((GameObject.Find("Question") != null) == asked, what);
	}
}
