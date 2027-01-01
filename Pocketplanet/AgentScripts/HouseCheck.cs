using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using Citizens.Actions;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class HouseCheck
{
	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		var game = GameHandler.Instance;
		var house = Object.Instantiate(game.LargeHouses[0]).GetComponent<Building_Normal_Residence>();
		Enrich(house);
		await Awaitable.WaitForSecondsAsync(.6f);
		Check(house.IsOperational, "Test house needs water and power");
		Check(house.PeopleInside.Count == house.Inhabitants.Count && house.PeopleInside.Count > 0, "Residents start at home");
		BuildRowSelection.Active.Select(house.GetComponent<RowDepthStyle>().Row);
		game.CameraController.FocusOn(house.transform);
		await Awaitable.WaitForSecondsAsync(2);
		var selector = Object.FindAnyObjectByType<WorldTapSelector>();
		selector.Selection.Select(house.gameObject);
		await Awaitable.WaitForSecondsAsync(.7f);
		await Capture("outside");
		var view = Camera.main;
		var cameraStart = new Pose(view.transform.position, view.transform.rotation);
		var ortho = view.orthographicSize;
		var facade = house.GetComponentInChildren<SpriteRenderer>();
		var neighbour = Object.FindObjectsByType<Building>().Where(b => b != house)
			.OrderBy(b => Vector3.Distance(b.transform.position, house.transform.position)).First();
		var separation = facade.transform.position - neighbour.transform.position;
		var size = facade.transform.lossyScale;
		var rotation = facade.transform.rotation;
		var sprite = facade.sprite;
		var followed = new GameObject("Moving camera target");
		followed.transform.position = house.transform.position;
		game.CameraController.Follow(followed.transform);
		await Tap("Inside");
		followed.transform.position = game.CameraController.transform.position + house.transform.right * 8;
		await Awaitable.WaitForSecondsAsync(.2f);
		CheckPose();
		await Awaitable.WaitForSecondsAsync(.5f);
		Check(HouseInterior.IsOpen, "Inside opens the cutaway");
		CheckPose();
		Check(view.orthographicSize < ortho, "The camera zooms in");
		CheckOpening(house);
		CheckNoPopup();
		Check(!GameObject.Find("Room name"), "No labels across the rooms");
		await Capture("home");
		await Tap("People");
		Check(Find("Member").interactable, "Roster shows residents");
		await Capture("roster");
		await Tap("Member");
		Check(Find("View room").interactable, "Roster opens person details");
		await Tap("Close details");
		CheckNoPopup();
		var resident = house.PeopleInside.First().GetComponent<Citizen_Civilian>();
		await Tap(resident.name);
		var residentRoom = ((HomeVisit)resident.CurrentAction).Room.Name;
		CheckPopup(residentRoom, resident.name);
		await Capture("resident");
		await Tap("View room");
		Check(Find("Room action").interactable, "View room opens upgrade dialog");
		CheckPopup(residentRoom);
		await Tap("Close details");
		foreach (var target in house.Rooms.All)
		{
			await Tap(target.Name);
			CheckPopup(target.Name);
			await Tap("Close details");
		}
		var room = house.Rooms[RoomKind.LivingRoom];
		await Tap("Living room");
		await Capture("details");
		game.SpendGamePoint(game.gamePoints);
		await Awaitable.NextFrameAsync();
		Check(!Find("Room action").interactable && !room.TryUpgrade(game), "Cannot overspend");
		game.AddGamePoints(3);
		await Awaitable.NextFrameAsync();
		await Tap("Room action");
		await Tap("Room action");
		await Capture("construction");
		room.FinishWork();
		await Awaitable.NextFrameAsync();
		await Tap("Room action");
		await Tap("Room action");
		room.FinishWork();
		Check(room.Level == 3 && !room.TryUpgrade(game) && game.gamePoints == 1, "Two paid upgrades capped at three");
		await Capture("improved");
		await TapOutside();
		CheckNoPopup();
		var lounging = house.PeopleInside.Select(p => p.GetComponent<Citizen_Civilian>())
			.First(p => (p.CurrentAction as HomeVisit)?.Room == room);
		Check(lounging.mood.Comfort == 6, "Comfort updates during a stay");
		var visit = (HomeVisit)resident.CurrentAction;
		await Tap(resident.name);
		var pending = Find("View room");
		var press = new PointerEventData(EventSystem.current) { position = pending.transform.position };
		ExecuteEvents.Execute(pending.gameObject, press, ExecuteEvents.pointerDownHandler);
		visit.StopAction();
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		ExecuteEvents.Execute(pending.gameObject, press, ExecuteEvents.pointerClickHandler);
		Check(game.gamePoints == 1, "Leaving during a press cannot buy furniture");
		CheckNoPopup();
		Check(!house.PeopleInside.Contains(resident.gameObject) && !resident.inBuilding, "Departure updates occupancy");
		await Tap("City");
		await Awaitable.WaitForSecondsAsync(.65f);
		Check(!HouseInterior.IsOpen && selector.Selection.Current == house.gameObject, "Return to selected house");
		Check(Mathf.Approximately(view.orthographicSize, ortho) &&
			Vector3.Distance(view.transform.position, cameraStart.position) < .02f &&
			Quaternion.Angle(view.transform.rotation, cameraStart.rotation) < .1f, "City camera restored after following a moving target");
		Object.Destroy(followed);
		selector.Selection.Clear();
		game.CameraController.SendMessage("SetZoomLevel", 1f);
		game.CameraController.SendMessage("PanHeight", 1.65f);
		await Awaitable.WaitForSecondsAsync(.6f);
		var beforePinch = view.orthographicSize;
		Check(HouseInterior.Open(house), "Open from maximum city zoom");
		await Awaitable.WaitForSecondsAsync(.7f);
		CheckOpening(house);
		await CheckPinch(house);
		await Awaitable.WaitForSecondsAsync(.65f);
		Check(!HouseInterior.IsOpen && selector.Selection.Current == null &&
			Mathf.Approximately(view.orthographicSize, beforePinch), "Pinch returns without a second city zoom");
		var point = VisibleTapPoint(house);
		var finger = new LeanFinger { ScreenPosition = point, TapCount = 1 };
		Check(!finger.IsOverGui && Camera.main.pixelRect.Contains(point), $"Unobstructed house at {point}");
		selector.SendMessage("OnTap", finger);
		Check(selector.Selection.Current == house.gameObject, "First tap selects the house");
		await Awaitable.NextFrameAsync();
		finger.TapCount = 2;
		selector.SendMessage("OnTap", finger);
		Check(HouseInterior.IsOpen && house.Rooms[RoomKind.LivingRoom].Level == 3, "Double tap reopens with furniture");
		await Awaitable.WaitForSecondsAsync(.2f);
		house.Kill();
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(!HouseInterior.IsOpen, "Demolition closes interior");
		Check(game.CameraController.CurrentCameraState == CameraState.CityView &&
			view.GetComponent<Unity.Cinemachine.CinemachineBrain>().enabled, "Camera controls restored after interruption");
		await CheckVisit(game);
		await CheckExpansion(game);
		var shortHouse = Object.Instantiate(game.SmallHouses[3]).GetComponent<Building_Normal_Residence>();
		await Awaitable.WaitForSecondsAsync(.3f);
		Check(HouseInterior.Open(shortHouse), "Inspect a short townhouse");
		await Awaitable.WaitForSecondsAsync(.7f);
		CheckOpening(shortHouse);
		await Capture("short");
		await Tap("City");
		await Awaitable.WaitForSecondsAsync(.6f);
		return "House checks passed";

		void CheckPose()
		{
			Check(facade.enabled && facade.sprite == sprite && facade.transform.lossyScale == size &&
				facade.transform.rotation == rotation && facade.transform.position - neighbour.transform.position == separation,
				"Original facade keeps its pose relative to its neighbour");
		}
	}

	static async Task CheckPinch(Building_Normal_Residence house)
	{
		await Tap("Kitchen");
		var level = house.Rooms[RoomKind.Kitchen].Level;
		var money = GameHandler.Instance.gamePoints;
		var row = BuildRowSelection.ActiveRow;
		var touch = LeanTouch.Instances[0];
		var zoom = Camera.main.orthographicSize;
		var centre = (Vector2)Find("Room action").transform.position;
		var distance = Vector2.left * Mathf.Min(Screen.width, Screen.height) * .32f;
		touch.enabled = false;
		LeanTouch.Instances.Add(touch);
		try
		{
			await Step(true, true, 1);
			await Step(true, true, .86f);
			Check(Camera.main.orthographicSize > zoom, "Pinch previews zooming out");
			await Step(true, false, .86f);
			await Step(true, false, .86f);
			await Tap("Room action");
			await Tap("Room action");
			await TapOutside();
			await Step(false, false, .86f);
			await Step(false, false, .86f);
			await Awaitable.WaitForSecondsAsync(.25f);
			Check(HouseInterior.IsOpen && Mathf.Approximately(Camera.main.orthographicSize, zoom)
				&& house.Rooms[RoomKind.Kitchen].Level == level && GameHandler.Instance.gamePoints == money,
				"Cancelled pinch preserves camera, points and level");
			CheckPopup("Kitchen");
			await Step(true, true, 1);
			await Step(true, true, 1.4f);
			Check(HouseInterior.IsOpen && Find("City").interactable, "Expanding fingers keeps the cutaway");
			await Step(true, true, .48f);
			await Awaitable.WaitForSecondsAsync(.7f);
			Check(HouseInterior.IsOpen && !GameObject.Find("Room details"), "Held pinch blocks city input after zoom");
			await Step(false, true, .48f);
			await Step(false, true, .38f);
			Check(HouseInterior.IsOpen && BuildRowSelection.ActiveRow == row, "One remaining finger cannot move the city");
			await Step(false, false, .38f);
			await Step(false, false, .38f);
		}
		finally
		{
			LeanTouch.Instances.Remove(touch);
			touch.enabled = true;
		}

		async Task Step(bool a, bool b, float scale)
		{
			void Call(string method, params object[] args) =>
				typeof(LeanTouch).GetMethod(method, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
					.Invoke(touch, args);
			Call("BeginFingers");
			Call("AddFinger", 31, centre, 1f, a);
			Call("AddFinger", 32, centre + distance * scale, 1f, b);
			Call("EndFingers");
			Call("UpdateEvents");
			await Awaitable.NextFrameAsync();
			await Awaitable.NextFrameAsync();
		}
	}

	static void CheckOpening(Building_Normal_Residence house)
	{
		var facade = house.GetComponentInChildren<SpriteRenderer>();
		var bounds = facade.localBounds;
		Vector2 bottom = Camera.main.WorldToScreenPoint(facade.transform.TransformPoint(bounds.min));
		Vector2 top = Camera.main.WorldToScreenPoint(facade.transform.TransformPoint(bounds.max));
		var corners = new Vector3[4];
		((RectTransform)Find("Kitchen").transform.parent).GetWorldCorners(corners);
		var middle = (Vector2)(corners[0] + corners[2]) / 2;
		Check(Screen.safeArea.Contains(bottom) && Screen.safeArea.Contains(top)
			&& corners[0].x > bottom.x && corners[0].y > bottom.y && corners[2].x < top.x && corners[2].y < top.y
			&& Mathf.Abs(middle.x - (top.x + bottom.x) / 2) < 1f && corners[2].x - corners[0].x > .8f * (top.x - bottom.x),
			$"{house.buildingSize} rooms align inside the original roof, sides and entrance");
	}

	static void CheckNoPopup()
	{
		Check(!GameObject.Find("Room details") && !Object.FindObjectsByType<Image>().Any(i => i.name == "Room light" && i.enabled),
			"Closed dialog leaves no selection");
	}

	static void CheckPopup(string room, string citizen = null)
	{
		var details = GameObject.Find("Room details").GetComponent<RectTransform>();
		var corners = new Vector3[4];
		details.GetWorldCorners(corners);
		var tile = Find(room).transform;
		var lights = Object.FindObjectsByType<Image>().Where(i => i.name == "Room light" && i.enabled).ToArray();
		Check(lights.Length == 1 && lights[0].transform.IsChildOf(tile), "Only the selected room is lit");
		var target = citizen == null ? tile : Find(citizen).transform;
		var halos = Object.FindObjectsByType<Image>().Where(i => i.name == "Citizen light").ToArray();
		Check(citizen == null ? halos.Length == 0 : halos.Length == 1 && halos[0].transform.IsChildOf(target),
			"Only an inspected person has a halo");
		var pointer = details.Find("Pointer");
		Check(Vector2.Angle(pointer.up, target.position - pointer.position) < 1f, "Pointer aims at " + target.name);
		Check(Screen.safeArea.Contains(corners[0]) && Screen.safeArea.Contains(corners[2]) &&
			!RectTransformUtility.RectangleContainsScreenPoint(details, target.position), "Dialog fits beside " + target.name);
	}

	static async Task TapOutside()
	{
		var data = new PointerEventData(EventSystem.current) { position = Screen.safeArea.min + Vector2.one * 8 };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(data, hits);
		Check(hits[0].gameObject.name == "Block city input", "Outside tap stays in the cutaway");
		ExecuteEvents.Execute(hits[0].gameObject, data, ExecuteEvents.pointerClickHandler);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
	}

	static Vector2 VisibleTapPoint(Building_Normal_Residence house)
	{
		var camera = Camera.main;
		var bounds = house.GetComponentInChildren<SpriteRenderer>().bounds;
		for (int i = 0; i <= 8; i++)
		{
			var sample = bounds.center + Vector3.up * ((i - 4) * .1f * bounds.size.y);
			Vector2 screen = camera.WorldToScreenPoint(sample);
			if (camera.pixelRect.Contains(screen) && !LeanTouch.PointOverGui(screen)
				&& WorldPicker.Pick(PlanetPlane.FromScreen(screen), camera.orthographicSize * .03f) == house.gameObject)
				return screen;
		}
		throw new Exception("No visible part of the house accepts world taps");
	}

	static async Task CheckVisit(GameHandler game)
	{
		var destination = Object.Instantiate(game.MediumHouses[2]).GetComponent<Building_Normal_Residence>();
		Enrich(destination);
		var origin = Object.Instantiate(game.SmallHouses[1]).GetComponent<Building_Normal_Residence>();
		Enrich(origin);
		await Awaitable.WaitForSecondsAsync(.4f);
		var guest = origin.PeopleInside.First().GetComponent<Citizen_Civilian>();
		guest.CurrentAction.StopAction();
		guest.transform.position = destination.transform.position;
		guest.CurrentAction = new HomeVisit(guest, destination);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(destination.PeopleInside.Contains(guest.gameObject) && !origin.PeopleInside.Contains(guest.gameObject)
			&& !destination.Inhabitants.Contains(guest.gameObject), "Visitor is only in the destination");
		var visit = (HomeVisit)guest.CurrentAction;
		Check(HouseInterior.Open(destination), "Inspect a visiting guest");
		await Awaitable.WaitForSecondsAsync(.7f);
		CheckOpening(destination);
		await Tap(guest.name);
		CheckPopup(visit.Room.Name, guest.name);
		await Capture("visitor");
		await Tap("City");
		await Awaitable.WaitForSecondsAsync(.6f);
		game.AddGamePoints(4);
		Check(visit.Room.TryUpgrade(game), "Upgrade occupied room");
		visit.Room.FinishWork();
		var before = guest.mood.Happiness;
		visit.StopAction();
		Check(!guest.inBuilding && guest.mood.Happiness == before && guest.mood.Comfort == 0, "Interrupt without reward");
		foreach (var member in destination.PeopleInside.Skip(1).ToArray())
		{
			var citizen = member.GetComponent<Citizen_Civilian>();
			var stay = (HomeVisit)citizen.CurrentAction;
			var room = stay.Room;
			room.TryUpgrade(game);
			room.FinishWork();
			typeof(CitizenAction).GetField("timer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
				.SetValue(stay, 30f);
			int expected = Mathf.Min(100, citizen.mood.Happiness + (room.Benefit == RoomBenefit.Happiness ? room.Bonus : 0));
			await Awaitable.NextFrameAsync();
			await Awaitable.NextFrameAsync();
			Check(citizen.mood.Happiness == expected && !citizen.inBuilding, "Complete " + room.Name);
		}
		guest.CurrentAction = new HomeVisit(guest, destination);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(destination.PeopleInside.Contains(guest.gameObject), "Return visit");
		guest.CurrentAction = new StunAction(guest, guest.gameObject, .1f, guest.transform.position, guest.CurrentAction);
		await Awaitable.WaitForSecondsAsync(.35f);
		Check(guest.inBuilding && destination.PeopleInside.Count == 2, "Visit resumes after a stun");
		origin.Kill();
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(destination.PeopleInside.Count == 2 && destination.PeopleInside.All(person => person != null), "Visitor stays after losing their home");
		var customer = destination.PeopleInside[0].GetComponent<Citizen_Civilian>();
		customer.CurrentAction.StopAction();
		var bank = Object.FindAnyObjectByType<Building_Normal_Service_Bank>();
		customer.transform.position = bank.transform.position;
		customer.CurrentAction = new BuyFromStore(customer, bank);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(customer.inBuilding && bank.PeopleInside.Contains(customer.gameObject), "Customer enters bank");
		customer.CurrentAction = new WaitAction(customer, customer.gameObject, 1);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		Check(!customer.inBuilding && !bank.PeopleInside.Contains(customer.gameObject), "Interrupted errand releases customer");
	}

	static async Task CheckExpansion(GameHandler game)
	{
		var small = Object.Instantiate(game.SmallHouses[0]).GetComponent<Building_Normal_Residence>();
		Enrich(small);
		await Awaitable.WaitForSecondsAsync(.3f);
		game.AddGamePoints(1);
		Check(small.Rooms[RoomKind.Kitchen].TryUpgrade(game), "Furnish small house");
		small.Rooms[RoomKind.Kitchen].FinishWork();
		Check(HouseInterior.Open(small), "Inspect a townhouse");
		await Awaitable.WaitForSecondsAsync(.7f);
		CheckOpening(small);
		await Capture("townhouse");
		await Tap("Kitchen");
		CheckPopup("Kitchen");
		await Capture("kitchen");
		await Tap("Living room");
		CheckPopup("Living room");
		await Tap("City");
		await Awaitable.WaitForSecondsAsync(.6f);
		var rooms = small.Rooms;
		Check(game.ConstructionHandler.UpgradeSelectedBuilding(small, game.MediumHouses[0]), "Start expansion");
		small.GetComponent<UpgradeWork>().Resume(1);
		await Awaitable.WaitForSecondsAsync(.3f);
		Check(small.buildingSize == BuildingSize.Medium && small.Rooms == rooms
			&& small.Rooms[RoomKind.Kitchen].Level == 2, "Expansion retains kitchen");
	}

	static Button Find(string name) => Object.FindObjectsByType<Button>().First(b => b.name == name);

	static async Task Tap(string name)
	{
		var button = Find(name);
		var data = new PointerEventData(EventSystem.current) { position = button.transform.position };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(data, hits);
		Check(hits.Count > 0 && hits[0].gameObject == button.gameObject, $"Hit {name} at {data.position} ({string.Join(", ", hits.Select(hit => hit.gameObject.name))})");
		ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
	}

	static async Task Capture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/{name}.png");
		await Awaitable.WaitForSecondsAsync(.35f);
	}

	// Rooms only get better in homes of people who can afford it.
	static void Enrich(Building home)
	{
		const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
		var wealth = typeof(Building).GetProperty("Wealth", any).GetValue(home);
		wealth.GetType().GetMethod("Set", any).Invoke(wealth, new object[] { 100f });
	}

	static void Check(bool success, string message)
	{
		if (!success)
			throw new Exception(message);
		Debug.Log("HOUSE PASS " + message);
	}
}
