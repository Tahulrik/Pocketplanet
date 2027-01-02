using System.Collections;
using System.Collections.Generic;
using Buildings;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;

public enum CameraState
{
    PlanetView, //Used when the camera is zoomed out viewing the planet
    CityView, //Used when the camera is near the city
    Zooming, //Used when the camera is currently zooming
    MovingTo, //Used When Camera must move towards a position - either from snapping or from double click zoom
    EventView //Used When Camera must move to look at an event happening
}

public class CameraController : MonoBehaviour
{
    const float MinZoomLevel = 0.1f;

    public LeanFingerFilter Use = new LeanFingerFilter(true);

    public float PlanetRadius = 8;

    public float FarthestZoom;
    public float NearestZoom;
    public Unity.Cinemachine.CinemachineVirtualCamera VCam;

    public GameObject CameraHolder;
    public GameObject CameraTarget;
    public Camera MainCam;
    [Range(0.1f, 1)]
    public float CurrentZoomAmount = 0.1f;
    [Range(0.15f, 0.95f), Tooltip("Below this zoom level the camera snaps back out to the whole planet when released.")]
    public float ZoomLevelSnapThreshold = 0.5f;
    [Tooltip("How far below and above the surface the camera can pan, in world units.")]
    public float CameraMinMoveHeight = 0f, CameraMaxMoveHeight = 6f;

    [SerializeField, Range(0.5f, 1f), Tooltip("Zoom level used when double-tapping into the city or following someone.")]
    float comfortableZoom = 0.72f;
    [SerializeField, Range(0.5f, 1f), Tooltip("Zoom level used to show the player somebody small.")]
    float closeUpZoom = 0.93f;
    [SerializeField, Range(0.02f, 0.5f), Tooltip("View size change per mouse wheel notch.")]
    float wheelZoomStep = 0.18f;
    [SerializeField] float zoomSnapSeconds = 0.8f;
    [SerializeField, Tooltip("How long the camera takes to zoom out while a building looks for a place, and back.")]
    float overviewSeconds = 0.45f;
    [SerializeField, Tooltip("How long the camera takes to show the player something while the game waits.")]
    float placeSeconds = 1f;
    [SerializeField, Tooltip("Pause after the last wheel notch before a zoom below the snap threshold settles in or out.")]
    float wheelSettleSeconds = 0.4f;

    public CameraState CurrentCameraState;

    [Tooltip("This is set to true the frame a multi-tap occurs.")]
    public bool MultiTap;
    [Tooltip("This is set to the current multi-tap count.")]
    public int MultiTapCount;
    [Tooltip("Highest number of fingers held down during this multi-tap.")]
    public int HighestFingerCount;

    float age;
    int lastFingerCount;
    float lastWheelTime = float.NegativeInfinity;
    float lastWheelDirection;
    const float RoadDepth = .3f;
    Transform followTarget;
    RouteMiniature followedRoute;
    bool framingShip;
    ZoomScale zoomScale;
    float selectionFloor = 1f;
    float overviewFloor = 1f;
    bool inOverview;
    CameraView? beforeOverview;
    Transform followedBefore;
    CameraView? shownPlace;
    readonly SurfaceStop surfaceStop = new SurfaceStop();
    readonly ViewSpring surfaceGive = new ViewSpring();
    readonly SpinGlide glide = new SpinGlide();
    const float SecondFingerSeconds = .3f;
    bool twoFingers;
    (Quaternion turn, float height, float time)? beforeDrag;

    /// <summary>The height the camera rests at, without <see cref="SurfaceGive"/>.</summary>
    internal float PannedHeight => CameraTarget.transform.localPosition.y;
    /// <summary>How far a pull through the surface draws the camera from where it rests.</summary>
    internal float SurfaceGive => surfaceGive.Offset;
    public float ZoomedOutAmount => 1f - CurrentZoomAmount;

    /// <summary>Whether it is not on its way anywhere, and no overview waits to be closed.</summary>
    internal bool IsAtRest => IsCurrentActionManual && !inOverview && beforeOverview == null;

    bool IsCurrentActionManual => CurrentCameraState != CameraState.EventView && CurrentCameraState != CameraState.MovingTo;

    float CityFloor => Mathf.Min(ZoomLevelSnapThreshold, Mathf.Min(selectionFloor, overviewFloor));
    public bool HasWideFrame => selectionFloor < ZoomLevelSnapThreshold;
    public bool IsZoomedIn => CurrentZoomAmount >= CityFloor;
    public float WidestCityOrtho => zoomScale.OrthoAt(ZoomLevelSnapThreshold);
    public float WidestSelectionOrtho => Mathf.Min(WidestCityOrtho * 2.4f, zoomScale.OrthoAt(MinZoomLevel + 0.1f));

    void OnEnable()
    {
        LeanTouch.OnFingerDown += CommandSetFinger;
        LeanTouch.OnFingerUp += CommandRemoveFinger;
    }

    void OnDisable()
    {
        LeanTouch.OnFingerDown -= CommandSetFinger;
        LeanTouch.OnFingerUp -= CommandRemoveFinger;
    }

    void Start()
    {
        InteractionTypes.InteractionType.ChangeModeToCamera();
        FitToPlanet();
        MainCam = Camera.main;
        VCam = GetComponentInChildren<Unity.Cinemachine.CinemachineVirtualCamera>();
        zoomScale = new ZoomScale(NearestZoom, FarthestZoom, MinZoomLevel);
        SetZoomLevel(CurrentZoomAmount);
    }

    void FitToPlanet()
    {
        var planetPosition = Planet.PlanetObject.transform.position;
        transform.position = new Vector3(planetPosition.x, planetPosition.y, transform.position.z);
        FarthestZoom = PlanetScale.FromReference(FarthestZoom, PlanetRadius, Planet.Radius);
        PlanetRadius = Planet.Radius;
    }

    float ChosenZoom => !inOverview && beforeOverview is { } view ? view.Zoom : IsZoomedIn ? CurrentZoomAmount : comfortableZoom;

    /// <summary>Zooms out until this much ground to each side is in view, here or around another place. The view from before comes back with <see cref="CloseOverview"/>.</summary>
    internal void OpenOverview(float reach, bool keepHeight, float? around = null)
    {
        if (CityInterior.IsOpen || !IsZoomedIn || !isActiveAndEnabled)
            return;
        if (beforeOverview == null)
        {
            beforeOverview = new CameraView(transform.rotation, Mathf.Max(CurrentZoomAmount, ZoomLevelSnapThreshold), PannedHeight);
            followedBefore = followTarget;
        }
        inOverview = true;
        var fit = OverviewFit.Around(reach, PlanetRadius, MainCam.aspect);
        float level = Mathf.Min(CurrentZoomAmount, zoomScale.LevelAt(Mathf.Min(fit.Ortho, WidestSelectionOrtho)));
        float height = keepHeight ? PannedHeight : Mathf.Clamp(fit.Height, CameraMinMoveHeight, CameraMaxMoveHeight);
        overviewFloor = Mathf.Min(level, zoomScale.LevelAt(WidestSelectionOrtho));
        selectionFloor = 1f;
        StopForViewChange();
        var turn = around is { } arc ? TurnTo(arc) : transform.rotation;
        StartCoroutine(ChangeView(new CameraView(turn, level, height), overviewSeconds));
    }

    Quaternion TurnTo(float arc) => TurnTo(Citizens.Reach.Frame.ToWorld(new PlanetCoord(arc, 0f)));

    Quaternion TurnTo(Vector2 place) => Quaternion.LookRotation(Vector3.forward, place - (Vector2)transform.position);

    internal void CloseOverview()
    {
        if (!inOverview)
            return;
        inOverview = false;
        if (isActiveAndEnabled && !CityInterior.IsOpen && beforeOverview is { } view)
        {
            StopForViewChange();
            StartCoroutine(ReturnTo(view));
        }
        else
            SetCameraZoomState();
    }

    void StopForViewChange()
    {
        glide.Stop();
        StopFollowing();
        StopAllCoroutines();
    }

    IEnumerator ReturnTo(CameraView view)
    {
        yield return ChangeView(view, overviewSeconds);
        Track(followedBefore);
    }

    // Whatever needs the camera at once finds it where the player left it.
    void FinishReturn()
    {
        if (!inOverview && beforeOverview is { } view)
            Apply(view);
    }

    /// <summary>Turns the planet under the overview, for a place outside the screen.</summary>
    internal void TurnOverview(float degrees)
    {
        if (inOverview && CurrentCameraState == CameraState.CityView)
            Spin(degrees);
    }

    public void Follow(Transform target)
    {
        if (CityInterior.IsOpen)
            return;
        Track(target);
        glide.Stop();
        StopAllCoroutines();
        SetZoomLevel(ChosenZoom);
        SetCameraZoomState();
    }

    void Track(Transform target)
    {
        StopFollowing();
        if (target != null && target.TryGetComponent<VesselTarget>(out var vessel))
        {
            if (!vessel.Available)
                return;
            followedRoute = vessel.Journey;
            target = followedRoute.transform;
            if (followedRoute.IsShip)
            {
                surfaceGive.Clear();
                SetCameraHeight(0);
            }
        }
        followTarget = target;
    }

    /// <summary>Also while an overview is open that comes back to them.</summary>
    internal bool IsFollowing(Transform subject) => followTarget == subject || beforeOverview != null && followedBefore == subject;
    internal bool WatchingNow(Transform subject) => !inOverview && followTarget == subject;

    public void StopFollowing()
    {
        framingShip = false;
        followTarget = null;
        if (ReferenceEquals(followedRoute, null))
            return;
        followedRoute = null;
        PlaceHolder();
        VCam.PreviousStateIsValid = false;
    }

    internal void SetHeightLimits(float lowest, float highest)
    {
        CameraMinMoveHeight = lowest;
        CameraMaxMoveHeight = highest;
    }

    /// <summary>Turns to a place and comes close to it, also while the game is paused and higher up than the player can look.</summary>
    internal void ShowPlace(Vector2 place, bool isCloseUp)
    {
        CancelMotion();
        // The round menu lets go of its wide frame when it closes, which must not stop this.
        overviewFloor = CityFloor;
        selectionFloor = 1f;
        float zoom = Mathf.Max(CurrentZoomAmount, comfortableZoom);
        float height = StayAboveRoad((place - (Vector2)transform.position).magnitude - PlanetRadius);
        shownPlace = new CameraView(TurnTo(place), zoom, height);
        StartCoroutine(ChangeView(new CameraView(TurnTo(place), isCloseUp ? Mathf.Max(zoom, closeUpZoom) : zoom, height), placeSeconds));
    }

    /// <summary>Comes back from <see cref="ShowPlace"/> to the usual distance, and down to the ground from where the player can't look.</summary>
    internal void LeavePlace()
    {
        if (shownPlace is not { } view)
            return;
        shownPlace = null;
        bool isWithinLimits = view.Height >= CameraMinMoveHeight && view.Height <= CameraMaxMoveHeight;
        float height = isWithinLimits ? view.Height : StayAboveRoad(0f);
        if (isWithinLimits && view.Zoom == CurrentZoomAmount)
            return;
        StopForViewChange();
        StartCoroutine(ChangeView(new CameraView(view.Turn, view.Zoom, height), placeSeconds));
    }

    public void FocusOn(Transform target) => FocusOn(target.position);

    public void FocusOn(Vector2 point)
    {
        if (CityInterior.IsOpen)
            return;
        StopFollowing();
        StopAllCoroutines();
        StartCoroutine(MoveCameraTo(point, ChosenZoom, aimHeight: true));
    }

    public void FrameSelection(Vector2 surfacePoint, float minimumOrtho)
    {
        float level = Mathf.Clamp(zoomScale.LevelAt(minimumOrtho), zoomScale.LevelAt(WidestSelectionOrtho),
            Mathf.Max(ChosenZoom, ZoomLevelSnapThreshold));
        MoveToSelection(surfacePoint, level);
    }

    internal void FrameShip(Transform ship, float minimumOrtho)
    {
        bool alreadyFollowing = followTarget == ship && !framingShip;
        Follow(ship);
        framingShip = !alreadyFollowing;
        SetZoomLevel(Mathf.Clamp(zoomScale.LevelAt(minimumOrtho), ZoomLevelSnapThreshold, CurrentZoomAmount));
    }

    internal void ReleaseShipFrame()
    {
        if (framingShip)
            StopFollowing();
    }

    internal void PanToSelection(Vector2 surfacePoint) => MoveToSelection(surfacePoint, ChosenZoom);

    void MoveToSelection(Vector2 surfacePoint, float level)
    {
        if (CityInterior.IsOpen)
            return;
        selectionFloor = Mathf.Min(level, CurrentZoomAmount);
        StopFollowing();
        StopAllCoroutines();
        StartCoroutine(MoveCameraTo(surfacePoint, level, aimHeight: true, duration: 0.35f));
    }

    public void ReleaseSelectionFrame()
    {
        // Keep the focus curve continuous if a pinch has already started leaving the city.
        if (!isActiveAndEnabled || !HasWideFrame || !IsZoomedIn)
            return;
        if (CurrentCameraState == CameraState.MovingTo)
            StopAllCoroutines();
        if (CurrentZoomAmount < ZoomLevelSnapThreshold)
            StartCoroutine(AnimateZoomTo(ZoomLevelSnapThreshold, 0.3f));
        else
            SetCameraZoomState();
    }

    internal void CancelMotion()
    {
        glide.Stop();
        StopFollowing();
        StopAllCoroutines();
        FinishReturn();
        SetCameraZoomState();
    }

    void LateUpdate()
    {
        if (LeanTouch.Fingers.Count == 0)
            EndTouch();
        if (CityInterior.IsOpen || !IsCurrentActionManual)
        {
            glide.Stop();
            surfaceStop.BeginDrag();
        }
        if (CityInterior.IsOpen)
            return;
        HandleWheelZoom();
        switch (CurrentCameraState)
        {
            case CameraState.CityView:
                DragAroundPlanet(allowHeight: true);
                Glide();
                FollowTarget();
                break;
            case CameraState.PlanetView:
                var fingers = Use.GetFingers(true);
                if (CheckForDoubleTap() && fingers.Count > 0)
                {
                    var targetPos = fingers[0].GetWorldPosition(0f);
                    targetPos.z = 0;
                    StartCoroutine(MoveCameraTo(targetPos, comfortableZoom));
                    break;
                }
                DragAroundPlanet(allowHeight: false);
                Glide();
                break;
            case CameraState.Zooming:
                ZoomCamera();
                break;
        }
        SpringAtSurface();
    }

    void CommandSetFinger(LeanFinger finger)
    {
        glide.Stop();
        if (LeanTouch.Fingers.Count <= 1)
            BeginTouch();
        else
            BeginTwoFingers();
        if (CityInterior.IsOpen || !IsCurrentActionManual)
            return;
        if (LeanTouch.Fingers.Count > 1)
            CurrentCameraState = CameraState.Zooming;
    }

    void BeginTouch()
    {
        surfaceStop.BeginDrag();
        twoFingers = false;
        beforeDrag = (transform.rotation, PannedHeight, Time.unscaledTime);
    }

    // Two fingers never land or lift at exactly the same time. What the first one dragged before the second
    // came is taken back, and the one that stays longest drags nothing.
    void BeginTwoFingers()
    {
        twoFingers = true;
        surfaceStop.BeginDrag();
        if (beforeDrag is { } start && Time.unscaledTime - start.time < SecondFingerSeconds
            && IsCurrentActionManual && !CityInterior.IsOpen)
        {
            transform.rotation = start.turn;
            SetCameraHeight(start.height);
            surfaceGive.Clear();
        }
        beforeDrag = null;
    }

    void EndTouch()
    {
        twoFingers = false;
        beforeDrag = null;
        surfaceStop.BeginDrag();
    }

    void CommandRemoveFinger(LeanFinger finger)
    {
        if (CityInterior.IsOpen || !IsCurrentActionManual)
            return;
        if (!twoFingers && !finger.StartedOverGui)
            glide.Release();
        ReleaseZoom();
    }

    void ZoomCamera()
    {
        if (BuildRowSwipeInput.IsSwiping)
            return;
        var pinch = LeanGesture.GetPinchScale(PinchFingers());
        if (pinch != 1f && pinch > 0f)
            ScaleView(1f / pinch);
    }

    // A pinch counts as long as one finger started on the world; a second finger landing on
    // on-screen UI (common with the editor's mirrored pinch simulation) must not cancel it.
    static List<LeanFinger> PinchFingers()
    {
        var fingers = LeanTouch.GetFingers(false, false);
        foreach (var finger in fingers)
            if (!finger.StartedOverGui)
                return fingers;
        return new List<LeanFinger>();
    }

    void HandleWheelZoom()
    {
        if (!IsCurrentActionManual || BuildRowDesktopInput.IsLayerWheelHeld || LeanTouch.Fingers.Count > 0
            || LeanTouch.PointOverGui(Input.mousePosition))
            return;
        var wheel = Input.mouseScrollDelta.y;
        if (wheel != 0f)
        {
            ScaleView(Mathf.Pow(1f - wheelZoomStep, wheel));
            lastWheelTime = Time.unscaledTime;
            lastWheelDirection = Mathf.Sign(wheel);
            SetCameraZoomState();
        }
        else if (!IsZoomedIn && CurrentZoomAmount > MinZoomLevel
            && Time.unscaledTime - lastWheelTime > wheelSettleSeconds)
        {
            StartCoroutine(AnimateZoomTo(lastWheelDirection > 0f ? comfortableZoom : MinZoomLevel));
        }
    }

    void ScaleView(float orthoFactor) => SetZoomLevel(zoomScale.LevelAfterScaling(CurrentZoomAmount, orthoFactor));

    void SetZoomLevel(float newZoomLevel)
    {
        CurrentZoomAmount = Mathf.Max(zoomScale.ClampLevel(newZoomLevel), inOverview ? overviewFloor : 0f);
        PlaceHolder();
        VCam.m_Lens.OrthographicSize = zoomScale.OrthoAt(CurrentZoomAmount);

        if (!IsZoomedIn)
        {
            CentreCameraOnOrigin();
            StopFollowing();
        }
    }

    void PlaceHolder()
    {
        // The ocean is on the planet's face. Lower the focus radius without panning into the subway.
        float radius = followedRoute != null && followedRoute.IsShip && IsZoomedIn
            ? Vector2.Distance(followedRoute.transform.position, transform.position)
            : FocusHeightAt(CurrentZoomAmount) + surfaceGive.Offset;
        CameraHolder.transform.localPosition = Vector3.up * radius;
    }

    // The whole-planet view looks at the centre; every zoom that can be kept (at or above the snap
    // threshold) looks at the surface, and zooms in between glide from one to the other.
    float FocusHeightAt(float level)
    {
        var towardsSurface = Mathf.InverseLerp(MinZoomLevel, CityFloor, level);
        return PlanetRadius * Mathf.SmoothStep(0f, 1f, towardsSurface);
    }

    // One finger grabs the planet: moving around the centre spins the view, moving up or down the screen changes height.
    void DragAroundPlanet(bool allowHeight)
    {
        var fingers = Use.GetFingers(true);
        if (fingers.Count != 1 || twoFingers)
            return;

        var finger = fingers[0];
        if (finger.ScreenDelta == Vector2.zero)
            glide.Track(0f, 0f, 0f, Time.unscaledDeltaTime);
        else
            Drag(finger, allowHeight);
    }

    void Drag(LeanFinger finger, bool allowHeight)
    {
        StopFollowing();
        Vector2 center = transform.position;
        Vector2 from = PlanetPlane.FromScreen(finger.LastScreenPosition);
        Vector2 to = PlanetPlane.FromScreen(finger.ScreenPosition);

        float turn = -Vector2.SignedAngle(from - center, to - center);
        float reach = (from - center).magnitude;
        float viewWidth = 2f * MainCam.orthographicSize * MainCam.aspect;
        glide.Track(turn, turn * Mathf.Deg2Rad * reach / viewWidth, ((to - center).magnitude - reach) / viewWidth, Time.unscaledDeltaTime);
        Spin(turn);
        if (allowHeight)
            PanHeight(Vector2.Dot(from - to, transform.up), Vector2.Dot(from - to, transform.right));
    }

    void Glide()
    {
        if (glide.Moving)
            Spin(glide.Advance(Time.unscaledDeltaTime));
    }

    void Spin(float degrees)
    {
        transform.Rotate(0f, 0f, degrees);
        // The camera would trail behind a quick turn, cut through the ground and keep going after it was stopped.
        VCam.PreviousStateIsValid = false;
    }

    void PanHeight(float rise, float slide)
    {
        float from = PannedHeight;
        float to = surfaceStop.Move(from, rise, slide, 2f * MainCam.orthographicSize);
        SetCameraHeight(Mathf.Clamp(to, CameraMinMoveHeight, CameraMaxMoveHeight));
        if (surfaceStop.BrokeThrough)
            surfaceGive.RestMoved(PannedHeight - from);
    }

    void SpringAtSurface()
    {
        float before = surfaceGive.Offset;
        surfaceGive.Step(surfaceStop.Stretch, Time.unscaledDeltaTime);
        if (surfaceGive.Offset == before)
            return;
        PlaceHolder();
        VCam.PreviousStateIsValid = false;
    }

    void FollowTarget()
    {
        if (!ReferenceEquals(followedRoute, null) && (followedRoute == null || !followedRoute.HasVehicle))
            StopFollowing();
        if (followTarget == null)
            return;
        if (WorldPicker.HiddenWithRoad(followTarget.gameObject))
        {
            StopFollowing();
            return;
        }
        Vector2 offset = followTarget.position - transform.position;
        if (offset.sqrMagnitude > .0001f)
            transform.rotation = Quaternion.LookRotation(Vector3.forward, offset);
        if (followedRoute != null && followedRoute.IsShip)
            PlaceHolder();
        else
            SetCameraHeight(HeightToSee(followTarget.position));
        // Without this the camera glides after a fast train and loses it.
        VCam.PreviousStateIsValid = false;
    }

    float HeightToSee(Vector2 worldPoint)
    {
        float distance = (worldPoint - (Vector2)transform.position).magnitude;
        var heightAboveCameraBase = PlanetRadius + StayAboveRoad(distance - PlanetRadius) - FocusHeightAt(CurrentZoomAmount);
        return Mathf.Clamp(heightAboveCameraBase, CameraMinMoveHeight, CameraMaxMoveHeight);
    }

    // Cars drive a little below the surface line, which is no dive into the ground.
    static float StayAboveRoad(float height) => height >= 0f ? height
        : Mathf.Lerp(0f, height, Mathf.InverseLerp(-RoadDepth, -2f * RoadDepth, height));

    void SetCameraHeight(float height)
    {
        var local = CameraTarget.transform.localPosition;
        local.y = height;
        CameraTarget.transform.localPosition = local;
    }

    void ReleaseZoom()
    {
        if (IsZoomedIn || CurrentZoomAmount <= MinZoomLevel)
        {
            SetCameraZoomState();
            return;
        }
        StartCoroutine(AnimateZoomTo(MinZoomLevel));
    }

    IEnumerator AnimateZoomTo(float level, float? duration = null)
    {
        CurrentCameraState = CameraState.MovingTo;
        var start = CurrentZoomAmount;
        for (float t = 0f; t < 1f; t += Time.deltaTime / (duration ?? zoomSnapSeconds))
        {
            SetZoomLevel(Mathf.Lerp(start, level, Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
        SetZoomLevel(level);
        SetCameraZoomState();
    }

    IEnumerator MoveCameraTo(Vector2 targetPosition, float zoomLevel, bool aimHeight = false, float duration = 1.5f)
    {
        CurrentCameraState = CameraState.MovingTo;
        var startRotation = transform.rotation;
        var endRotation = Quaternion.LookRotation(Vector3.forward, targetPosition - (Vector2)transform.position);
        var startZoom = CurrentZoomAmount;
        var startHeight = CameraTarget.transform.localPosition.y;
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            var eased = Mathf.SmoothStep(0f, 1f, t);
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, eased);
            SetZoomLevel(Mathf.Lerp(startZoom, zoomLevel, eased));
            if (aimHeight && IsZoomedIn)
                SetCameraHeight(Mathf.Lerp(startHeight, HeightToSee(targetPosition), eased));
            yield return null;
        }
        transform.rotation = endRotation;
        SetZoomLevel(zoomLevel);
        SetCameraZoomState();
        if (aimHeight && IsZoomedIn)
            SetCameraHeight(HeightToSee(targetPosition));
    }

    IEnumerator ChangeView(CameraView view, float seconds)
    {
        CurrentCameraState = CameraState.MovingTo;
        var start = new CameraView(transform.rotation, CurrentZoomAmount, PannedHeight);
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / seconds)
        {
            Apply(CameraView.Between(start, view, Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
        Apply(view);
        SetCameraZoomState();
    }

    void Apply(CameraView view)
    {
        transform.rotation = view.Turn;
        SetZoomLevel(view.Zoom);
        SetCameraHeight(view.Height);
        VCam.PreviousStateIsValid = false;
    }

    void SetCameraZoomState()
    {
        if (CurrentZoomAmount <= MinZoomLevel || CurrentZoomAmount >= ZoomLevelSnapThreshold)
            selectionFloor = 1f;
        else if (!inOverview && IsZoomedIn && CurrentCameraState == CameraState.MovingTo)
            selectionFloor = CurrentZoomAmount;
        if (!inOverview)
        {
            overviewFloor = 1f;
            beforeOverview = null;
        }
        if (IsZoomedIn)
        {
            CurrentCameraState = CameraState.CityView;
        }
        else
        {
            CurrentCameraState = CameraState.PlanetView;
            CentreCameraOnOrigin();
        }
    }

    void CentreCameraOnOrigin() => CameraTarget.transform.localPosition = Vector3.zero;

    bool CheckForDoubleTap()
    {
        var result = false;
        var fingerCount = GetFingerCount(Use.GetFingers());

        if (fingerCount > 0)
        {
            if (lastFingerCount == 0)
            {
                age = 0.0f;
                HighestFingerCount = fingerCount;
            }
            else if (fingerCount > HighestFingerCount)
            {
                HighestFingerCount = fingerCount;
            }
        }

        age += Time.unscaledDeltaTime;

        if (age <= LeanTouch.CurrentTapThreshold)
        {
            if (fingerCount == 0 && lastFingerCount > 0)
            {
                MultiTapCount += 1;
                result = MultiTapCount == 2;
            }
        }
        else
        {
            MultiTapCount = 0;
            HighestFingerCount = 0;
            MultiTap = false;
        }

        lastFingerCount = fingerCount;
        return result;
    }

    static int GetFingerCount(List<LeanFinger> fingers)
    {
        var count = 0;
        foreach (var finger in fingers)
            if (!finger.Up)
                count++;
        return count;
    }
}
