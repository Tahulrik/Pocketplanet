using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

public sealed class HouseInterior : MonoBehaviour
{
	static HouseInterior current;
	InteriorNavigation navigation;
	Building house;
	SitePlan plan;
	Household household;
	ParkView park;
	SiloBayMenu bays;
	internal static bool InPark => IsOpen && current.park?.Visible == true && !current.closing;
	RoomInspector inspector;
	JobMenu jobs;
	System.Action afterwards;
	bool editing;
	Camera view;
	HouseCamera focus;
	HouseCutaway cutaway;
	CityFade fade;
	CityHudVisibility city;
	RectTransform stage;
	RectTransform back;
	RectTransform people;
	CanvasGroup content;
	CanvasGroup rooms;
	Rect frame;
	Rect lastArea;
	float progress;
	float nextCheck;
	bool closing;

	public static bool IsOpen => current != null;
	internal static Building Observed => IsOpen && current.plan == null ? current.house : null;
	internal static float Openness => IsOpen ? current.progress : 0;
	internal static InteriorRoom InspectedRoom => IsOpen ? current.inspector?.Room : null;
	internal static bool AcceptsClick => IsOpen && !current.closing && current.progress == 1 && !current.navigation.BlocksClick;

	internal static bool Supports(Building building) => building != null && !building.IsAbandoned && building is Building_Normal_Residence or
		Building_Normal_Service_Store or Building_Normal_Service_Bank or Building_Normal_Service_Restaurant or UtilityPlant or
		Building_PublicService_Hospital or Building_PublicService_PoliceStation or Building_PublicService_FireDepartment or Building_PublicService_MilitaryBase or
		Building_PublicService_MissileSilo or Resort or Factory or SubwayStation or Terminal or RobotHangar or
		CleanPlant or AttractionBuilding or Office or BlockulaMansion or AlienShip { Hostile: false };

	internal static bool Available(Building house) =>
		house != null && Supports(house) && house.isActiveAndEnabled && !house.IsOnFire && !house.fromConstruction &&
		WorldPicker.IsPickable(house.gameObject);

	public static bool Open(Building house)
	{
		if (CityInterior.IsOpen || !Available(house) || CameraRig.Controller == null || CameraRig.Controller.MainCam == null)
			return false;
		var facade = house.transform.Find("Graphics/Building")?.GetComponent<SpriteRenderer>()
			?? house.GetComponentInChildren<SpriteRenderer>();
		if (facade == null || facade.sprite == null)
			return false;
		Create().Build(house, facade);
		return true;
	}

	internal static bool Open(Building_ConstructionSite site)
	{
		if (CityInterior.IsOpen || !SitePlan.Exists(site) || !WorldPicker.IsPickable(site.gameObject)
			|| CameraRig.Controller == null || CameraRig.Controller.MainCam == null)
			return false;
		var plan = new SitePlan(site);
		var view = Create();
		view.plan = plan;
		view.Build(plan.Building, plan.Facade);
		return true;
	}

	static HouseInterior Create()
	{
		var canvas = OverlayFactory.CreateOverlay(null, "Building Interior", 200);
		canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		return current = canvas.gameObject.AddComponent<HouseInterior>();
	}

	bool IsStanding => plan != null ? plan.IsStanding : Available(house);

	void Build(Building target, SpriteRenderer facade)
	{
		house = target;
		view = CameraRig.Controller.MainCam;
		focus = new HouseCamera(CameraRig.Controller);
		fade = new CityFade(view, plan == null ? target.transform.Find("Graphics") ?? facade.transform : facade.transform);
		city = new CityHudVisibility(GetComponent<Canvas>());
		var blocker = Panel(transform, "Block city input", 0, 0, 0, 0, Color.clear);
		blocker.rectTransform.anchorMin = Vector2.zero;
		blocker.rectTransform.anchorMax = Vector2.one;
		Click(blocker, () => DismissPopup());
		rooms = OverlayFactory.CreateRect(transform, "Cutaway").gameObject.AddComponent<CanvasGroup>();
		stage = OverlayFactory.CreateRect(transform, "House controls");
		content = stage.gameObject.AddComponent<CanvasGroup>();
		navigation = new InteriorNavigation(stage);
		BuildControls(facade);
		Layout();
		Animate();
	}

	void BuildControls(SpriteRenderer facade)
	{
		if (plan == null && house is ParkBuilding grounds)
			park = new ParkView(stage, grounds, () => DismissPopup());
		var cityButton = Frame(stage, "City", 0, 0, 184, 90, HudFrame.Light);
		back = cityButton.rectTransform;
		Click(cityButton, () => { DismissPopup(); closing = true; });
		Label(back, "<  City", 36, Ink, 5);
		var count = Frame(stage, "People", 0, 0, 570, 90, HudFrame.Dark);
		people = count.rectTransform;
		Panel(people, "Show household", 240, 5, 28, 18, Cream, UiShapes.Arrow).transform.localRotation = Quaternion.Euler(0, 0, 180);
		cutaway = new HouseCutaway(rooms.transform, facade, house, ShowRoom);
		jobs = new JobMenu(stage);
		inspector = new RoomInspector(stage, house, cutaway.Tiles, new InsidePersonScreen(house, jobs, () => DismissPopup(), LeaveFor));
		household = new Household(house, cutaway.Tiles, Label(people, "", 32, Cream, 5), Inspect);
		Click(count, () => { inspector.Dismiss(); jobs.Dismiss(); household.Toggle(); });
		if (plan == null && house is Building_PublicService_MissileSilo silo)
			bays = new SiloBayMenu(stage, silo, () => DismissPopup());
		if (park == null)
			household.Refresh();
	}

	void ShowRoom(InteriorRoom room)
	{
		DismissPopup();
		inspector.Select(room);
	}

	void Inspect(CitizenPortrait person, InteriorRoom room)
	{
		jobs.Dismiss();
		inspector.Inspect(person, room);
	}

	internal static void FinishUpgrade(Building building)
	{
		if (Observed == building && !current.closing)
			current.LeaveFor(null);
	}

	void LeaveFor(System.Action next)
	{
		DismissPopup();
		afterwards = next;
		closing = true;
	}

	/// <summary>Whether somebody's looks are being edited on top of this view.</summary>
	bool WaitForEditor()
	{
		if (CharacterEditor.IsOpen)
			return editing = true;
		if (!editing)
			return false;
		editing = false;
		DismissPopup();
		household.Redraw();
		return false;
	}

	bool StepBack() => jobs.StepBack() || inspector.CancelQuestion() || DismissPopup() || park?.Back() == true;

	bool DismissPopup() => jobs.Dismiss() | inspector.Dismiss() | household.Dismiss() | (bays?.Close() == true);

	void Layout()
	{
		lastArea = Screen.safeArea;
		bool wide = lastArea.width > lastArea.height * 1.32f;
		float scale = Mathf.Min(lastArea.width / (wide ? 2280 : 1080), lastArea.height / (wide ? 1120 : 1380));
		stage.localScale = Vector3.one * scale;
		stage.position = lastArea.center;
		Vector2 edge = lastArea.size / (2 * scale);
		park?.Layout(edge);
		bays?.Layout(edge);
		back.anchoredPosition = new Vector2(126 - edge.x, edge.y - 78);
		people.anchoredPosition = new Vector2(edge.x - 319, edge.y - 78);
		frame = Rect.MinMaxRect(lastArea.xMin + 42 * scale, lastArea.yMin + 54 * scale,
			lastArea.xMax - 42 * scale, lastArea.yMax - 160 * scale);
	}

	void Update()
	{
		if (!IsStanding || GameHandler.Instance == null || view == null || cutaway.Facade == null)
		{
			Destroy(gameObject);
			return;
		}
		if (WaitForEditor())
			return;
		UpdateTransition();
		if (closing && progress == 0f)
		{
			if (!navigation.Held)
				Destroy(gameObject);
			return;
		}
		if (park != null)
		{
			people.gameObject.SetActive(!park.Visible);
			if (park.Visible)
			{
				park.Tick();
				return;
			}
		}
		if (Time.unscaledTime >= nextCheck)
		{
			plan?.Refresh();
			cutaway.RefreshState();
			if (household.Refresh())
			{
				inspector.Layout();
				jobs.Layout();
			}
			nextCheck = Time.unscaledTime + .2f;
		}
		bays?.Refresh();
		inspector.Update();
		jobs.Update();
	}

	void UpdateTransition()
	{
		bool moved = navigation.Update(frame, progress == 1 && !closing, park?.Visible == true);
		if (!closing && navigation.Leaves)
		{
			DismissPopup();
			closing = true;
		}
		if (CancelInput.TryUse() && !StepBack())
			closing = true;
		bool resized = Screen.safeArea != lastArea;
		if (resized)
		{
			Layout();
			navigation.Resize(frame);
		}
		float next = Mathf.MoveTowards(progress, closing ? 0f : 1f, Time.unscaledDeltaTime / .5f);
		if (progress == next && !resized && !moved)
			return;
		progress = next;
		Animate();
	}

	void Animate()
	{
		float t = Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, progress * 1.2f));
		focus.Frame(cutaway.Facade, cutaway.Frame, navigation.Area(frame), t);
		fade.Fade(t);
		plan?.Show(t);
		city.Fade(t);
		cutaway.Project(view);
		inspector.Layout();
		jobs.Layout();
		rooms.alpha = content.alpha = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.48f, 1, progress));
		rooms.interactable = content.interactable = !closing && progress == 1;
	}

	void OnDestroy()
	{
		plan?.Discard();
		focus?.Restore();
		fade?.Restore();
		city?.Restore();
		if (current == this)
			current = null;
		if (gameObject.scene.isLoaded && CameraRig.Controller != null)
			afterwards?.Invoke();
	}
}
