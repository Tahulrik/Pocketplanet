using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

// Cinemachine applies the follow camera at order 100. Project the anchor with that frame's lens.
[DefaultExecutionOrder(200)]
[RequireComponent(typeof(WorldTapSelector))]
public class ArcMenuView : MonoBehaviour, IContextMenu
{
	[SerializeField] int fontSize = 26;

	WorldTapSelector selector;
	CityHudLayout hud;
	bool trayOpen;
	Canvas canvas;
	RectTransform root;
	ActionArch arch;
	SelectionNameplate nameplate;
	WorkProgressBar progress;
	HealthArc health;
	InfoPanel info;
	ContextAction running;
	ContextAction infoOwner;
	bool dismissed;
	bool actionsDirty;
	bool conditionDirty;
	bool frameSelection;
	ArchShape shape;
	int actionState;
	bool keepZoom;
	float targetRadius;
	float targetHeight;
	Vector2 canvasSize;

	Selection Selection => selector != null ? selector.Selection : null;

	void Awake()
	{
		selector = GetComponent<WorldTapSelector>();
		canvas = OverlayFactory.CreateOverlay(transform, "ArcMenuCanvas", 55);
		root = OverlayFactory.CreateRect(canvas.transform, "ArcMenu");
		arch = new ActionArch(root, Run, ShowInfo, HideInfo);
		nameplate = new SelectionNameplate(root);
		progress = new WorkProgressBar(root);
		health = HealthArc.Create(root);
		info = new InfoPanel(root, fontSize);
		root.gameObject.SetActive(false);
	}

	void Start()
	{
		hud = FindAnyObjectByType<CityHudLayout>();
		Buildings.Building.ActionsChanged += OnBuildingChanged;
		Buildings.Building.ConditionChanged += OnConditionChanged;
		GameHandler.CapacityChanged += OnCapacityChanged;
		GameHandler.PointsSpent += OnPurchase;
		Selection.Changed += OnSelectionChanged;
		Selection.Reselected += OnReselected;
	}

	void OnBuildingChanged(Buildings.Building building)
	{
		if (Selection.Current == building.gameObject)
			actionsDirty = true;
	}

	void OnPurchase(int cost)
	{
		if (running != null && cost > 0)
			CityAudio.Current?.Feedback(CityCue.Accept);
	}

	void OnCapacityChanged() => actionsDirty = true;

	void OnConditionChanged(Buildings.Building building)
	{
		if (Selection.Current != building.gameObject)
			return;
		conditionDirty = true;
		nameplate.Show(building.gameObject);
	}

	// A hit must not close a panel the player is using.
	bool PanelOpen => arch.SubmenuOpen || info.IsOpen;

	void OnDestroy()
	{
		Buildings.Building.ActionsChanged -= OnBuildingChanged;
		Buildings.Building.ConditionChanged -= OnConditionChanged;
		GameHandler.CapacityChanged -= OnCapacityChanged;
		GameHandler.PointsSpent -= OnPurchase;
		if (Selection == null)
			return;
		Selection.Changed -= OnSelectionChanged;
		Selection.Reselected -= OnReselected;
	}

	public void ShowInfo(string text) => ShowInfo(text, null);

	public void ShowInfo(string text, Buildings.Building building)
	{
		bool again = info.Text == text || running != null && running == infoOwner;
		infoOwner = running;
		if (info.IsOpen && again)
		{
			HideInfo();
			return;
		}
		info.Show(text, building != null ? Buildings.BuildingNeeds.Of(building) : new List<Buildings.BuildingNeed>());
	}

	public void Close() => dismissed = true;

	void HideInfo() => info.Hide();

	void OnSelectionChanged()
	{
		CameraRig.Controller?.ReleaseShipFrame();
		arch.Clear();
		root.gameObject.SetActive(false);
		OnReselected();
	}

	void OnDisable()
	{
		arch.Collapse();
		ReleaseFrame();
	}

	void ReleaseFrame()
	{
		if ((frameSelection || root != null && root.gameObject.activeSelf) && CameraRig.Controller != null)
		{
			CameraRig.Controller.ReleaseShipFrame();
			CameraRig.Controller.ReleaseSelectionFrame();
		}
		frameSelection = false;
	}

	void OnReselected()
	{
		CityAudio.Current?.Inspect(Selection.Current);
		frameSelection = true;
		dismissed = false;
		arch.Collapse();
		HideInfo();
	}

	void LateUpdate()
	{
		var target = Selection?.Current;
		var camera = Camera.main;
		if (camera == null || !ShouldShow(target) || !Buried.TryFind(target, out _) && WorldPicker.VisibleBounds(target).size.sqrMagnitude == 0f)
		{
			ReleaseFrame();
			arch.Collapse();
			root.gameObject.SetActive(false);
			return;
		}
		var frame = PlanetHost.Active.Planet.Frame;
		var stand = new MenuStand(target, frame);
		if (stand.Hole != null && stand.Hole.ActionState != actionState)
		{
			actionState = stand.Hole.ActionState;
			conditionDirty = true;
		}
		if (actionsDirty || (conditionDirty && !PanelOpen) || !root.gameObject.activeSelf || stand.Shape != shape)
			Rebuild(target, stand);
		nameplate.Refresh();
		Place(camera, stand, frame.Center);
	}

	bool ShouldShow(GameObject target) =>
		!dismissed && !CityInterior.IsOpen && target != null && PlanetHost.Active != null
		&& CameraRig.IsInCityView() && RowDepthStyle.IsInteractiveObject(target)
		&& selector.Actions.HasActions(target);

	void Rebuild(GameObject target, MenuStand stand)
	{
		actionsDirty = conditionDirty = false;
		shape = stand.Shape;
		keepZoom = stand.Hole != null || target.TryGetComponent<Buildings.Building>(out _) ||
			target.TryGetComponent<Buildings.Building_ConstructionSite>(out _);
		(targetRadius, targetHeight) = stand.Measure();
		nameplate.Show(target);
		progress.Follow(target);
		arch.Clear();
		arch.Show(selector.Actions.For(target), ArchSector.Whole(shape));
		health.Follow(target, shape);
		HideInfo();
		root.gameObject.SetActive(true);
	}

	void Place(Camera camera, MenuStand stand, Vector2 planetCenter)
	{
		bool circular = shape == ArchShape.Circle;
		Vector2 screen = camera.WorldToScreenPoint(stand.Anchor);
		Vector2 radial = screen - (Vector2)camera.WorldToScreenPoint(planetCenter);
		root.SetPositionAndRotation(screen, stand.Rotation(radial));
		var size = ((RectTransform)canvas.transform).rect.size;
		if (size.x <= 0f || size.y <= 0f)
			return;
		var fit = new ActionArchFit(size, targetRadius, camera.orthographicSize,
			circular ? CameraRig.Controller.WidestCityOrtho : CameraRig.Controller.WidestSelectionOrtho,
			arch.HasSubmenu, shape,
			nameplate.Width, targetHeight, CameraRig.Controller.PlanetRadius,
			hud != null ? size.y * hud.MaxRadiusFraction : float.PositiveInfinity, nameplate.Height);
		UpdateFrame(camera, stand.Focus, screen, radial, fit, size);
		float planetOnScreen = circular ? 0f : radial.magnitude / canvas.scaleFactor;
		arch.Place(planetOnScreen, fit);
		health.Place(fit.Opening, planetOnScreen / fit.Scale);
		nameplate.Place(fit.NameOffset, shape == ArchShape.Hanging);
		PlaceInfo(screen, fit);
		PlaceProgress(screen, fit);
	}

	void UpdateFrame(Camera camera, Vector2 focus, Vector2 screen, Vector2 radial, ActionArchFit fit, Vector2 size)
	{
		var controller = CameraRig.Controller;
		bool open = hud != null && hud.TrayOpen;
		bool opening = open && !trayOpen;
		trayOpen = open;
		if (!frameSelection && controller.CurrentCameraState == CameraState.MovingTo)
			return;
		bool reframe = frameSelection || size != canvasSize;
		frameSelection = false;
		canvasSize = size;
		if (!reframe && !(keepZoom && opening))
			return;
		var target = Selection.Current;
		if (target.TryGetComponent<Buildings.AlienShip>(out var ship) && !ship.Hostile)
		{
			controller.FrameShip(ship.Facade.transform, fit.MinimumOrtho);
			return;
		}
		if (keepZoom)
		{
			float radius = fit.OuterEdge * fit.Scale * canvas.scaleFactor;
			float inset = hud != null ? hud.BottomInset(screen, radius) : 0f;
			if (fit.OverlapsTray(camera.pixelRect, screen, canvas.scaleFactor, radial, inset)
				|| reframe && (fit.ExtendsPastScreen(camera.pixelRect.size, screen, canvas.scaleFactor, radial)
					|| hud != null && hud.CoversHeader(screen, radius)))
				controller.PanToSelection(focus);
			else if (controller.CurrentCameraState == CameraState.MovingTo)
				controller.CancelMotion();
			return;
		}
		if (!controller.HasWideFrame && !fit.NeedsFraming(camera.pixelRect.size, screen, canvas.scaleFactor, camera.orthographicSize))
			return;
		if (target.TryGetComponent<Buildings.VesselTarget>(out var vessel) && vessel.Available && vessel.Journey.IsShip)
			controller.FrameShip(target.transform, fit.MinimumOrtho);
		else
			controller.FrameSelection(focus, fit.MinimumOrtho);
	}

	void PlaceInfo(Vector2 screen, ActionArchFit fit)
	{
		if (!info.IsOpen)
			return;
		float halfHeight = info.Size.y * 0.5f;
		float scale = canvas.scaleFactor * fit.Scale;
		bool roomBehind = shape switch
		{
			ArchShape.Hanging => RoomAbove(screen),
			ArchShape.Surface => RoomBelow(screen, info.Size.x * scale * .5f),
			_ => 0f
		} > scale * (2f * halfHeight + 64f);
		float edge = arch.SubmenuOpen ? fit.OuterEdge : fit.PrimaryEdge;
		bool roomAhead = canvas.pixelRect.height - screen.y > scale * (edge + 2f * halfHeight + 16f);
		info.Place(roomBehind ? Vector2.down * (halfHeight + 64f)
			: roomAhead || shape != ArchShape.Surface ? Vector2.up * (edge + halfHeight + 16f)
			: BesideMenu(screen, edge, scale));
	}

	Vector2 BesideMenu(Vector2 screen, float edge, float scale)
	{
		const float margin = 16f;
		float side = screen.x <= canvas.pixelRect.width * .5f ? 1f : -1f;
		float highest = (canvas.pixelRect.height - screen.y) / scale - info.Size.y * .5f - margin;
		return new Vector2(side * (edge + info.Size.x * .5f + margin), Mathf.Min(info.Size.y * .5f, highest));
	}

	void PlaceProgress(Vector2 screen, ActionArchFit fit)
	{
		float scale = canvas.scaleFactor * fit.Scale;
		float roomBehind = shape switch
		{
			ArchShape.Hanging => RoomAbove(screen),
			ArchShape.Surface => RoomBelow(screen, WorkProgressBar.Width * scale * .5f),
			_ => 0f
		};
		progress.Place(roomBehind, scale, arch.SubmenuOpen ? fit.OuterEdge : fit.PrimaryEdge, info.IsOpen);
	}

	float RoomAbove(Vector2 screen) => canvas.pixelRect.height - (hud != null ? hud.HeaderInset : 0f) - screen.y;

	float RoomBelow(Vector2 screen, float halfWidth) => screen.y - (hud != null ? hud.BottomInset(screen, halfWidth) : 0f);

	void Run(ContextAction action)
	{
		if (!action.IsAvailable || !ShouldShow(Selection.Current) || !WorldPicker.IsPickable(Selection.Current))
			return;
		running = action;
		action.Execute(this);
		running = null;
		if (action.ClosesMenu)
			Close();
	}
}
