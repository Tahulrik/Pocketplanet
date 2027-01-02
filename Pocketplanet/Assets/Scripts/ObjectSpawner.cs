using Lean.Touch;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSpawner : MonoBehaviour {

	public delegate void ReleasedObject(EventCategory type, Vector2 PlacementPos, GameObject prefab, bool fromPlayer);

	public static event ReleasedObject Released;

	[HideInInspector]
	public LeanFinger SpawnFinger;
	[HideInInspector]
	public EventCategory currentType;
	[HideInInspector]
	public GameObject prefab;
	[HideInInspector]
	public Image selection;
	[HideInInspector]
	public EventCost costScript;

	protected SpriteRenderer CursorSprite;
	protected Sprite SelectedSprite;

	const int AboveUnderground = UndergroundMap.SortingOrder + 1;

	/// <summary>The card being held, if any.</summary>
	public static ObjectSpawner Active { get; private set; }
	public bool OverWorld => SpawnFinger != null && !SpawnFinger.IsOverGui;

	Vector3 cursorBaseScale;
	IBuildSite site;

	public BuildSpot Spot { get; private set; }

	protected virtual void OnEnable()
	{
		Active = this;
		LeanTouch.OnFingerUp += OnFingerUp;
	}

	protected virtual void OnDisable()
	{
		if (Active == this)
			Active = null;
		LeanTouch.OnFingerUp -= OnFingerUp;
	}

	void Start()
	{
		site = CreateSite();
		CursorSprite = GetComponent<SpriteRenderer> ();
		SelectedSprite = prefab.GetComponentInChildren<SpriteRenderer>().sprite;
		if (SelectedSprite.bounds.extents.magnitude < 0.5f && currentType != EventCategory.Building)
			gameObject.transform.localScale = Vector3.one * Mathf.Clamp(10 * GameHandler.Instance.CameraController.ZoomedOutAmount, 1, Mathf.Infinity);
		CursorSprite.sprite = SelectedSprite;
		CursorSprite.sortingOrder = AboveUnderground;
		CursorSprite.enabled = site is not BuriedSite;
		cursorBaseScale = transform.localScale;
	}

	protected virtual void Update()
	{
		if (SpawnFinger == null)
			return;
		if (CancelInput.TryUse())
		{
			CancelPlacement();
			return;
		}

		transform.position = PlanetPlane.FromScreen (SpawnFinger.ScreenPosition);
		Planet.RotateObjectToSurface (gameObject);

		Spot = site.Find (transform.position);
		CursorSprite.sprite = Spot.Picture != null ? Spot.Picture : SelectedSprite;
		CursorSprite.color = Spot.Fits ? GameHandler.Instance.selectionAvailable : GameHandler.Instance.selectionUnavailable;
		if (currentType == EventCategory.Building)
			PreviewRowDepth ();
	}

	void PreviewRowDepth()
	{
		var row = Spot.Row;
		if (!row.HasValue || prefab.TryGetComponent<PocketPlanet.Planet.IStandsAcrossLayers>(out _))
			return;
		transform.localScale = cursorBaseScale * PocketPlanet.Planet.RowDepth.Scale (row.Value);
		CursorSprite.color *= PocketPlanet.Planet.RowDepth.Tint (row.Value);
	}

	void OnFingerUp(LeanFinger finger)
	{
		if (finger != SpawnFinger)
			return;

		if (!finger.IsOverGui && (currentType == EventCategory.Building || GodMode.Enabled))
		{
			if (GameHandler.Instance.gamePoints >= costScript.Cost)
				Place();
			else
				CityAudio.Current?.Feedback(CityCue.Reject);
		}

		CancelPlacement ();
	}

	void Place()
	{
		if (site == null)
			return;
		Spot = site.Find(PlanetPlane.FromScreen(SpawnFinger.ScreenPosition));
		if (Spot.Fits && MayPlace() && site.Build(Spot))
		{
			GameHandler.Instance.SpendGamePoint(costScript.Cost);
			GameHandler.Instance.Reserve.Take(prefab.name);
			CityAudio.Current?.Feedback(currentType == EventCategory.Building ? CityCue.Place : CityCue.Accept);
		}
		else
			CityAudio.Current?.Feedback(CityCue.Reject);
	}

	IBuildSite CreateSite()
	{
		if (currentType == EventCategory.Fire)
			return new FireSite();
		if (currentType != EventCategory.Building)
			return new EventSite(Release);
		var districts = PlanetDistricts.Current;
		if (districts != null && prefab.TryGetComponent<BuriedBuilding>(out var room))
			return new BuriedSite(districts, room);
		return new SurfaceSite(PocketPlanet.Planet.PlanetHost.Active.Planet, prefab, Release);
	}

	bool MayPlace() => currentType switch
	{
		EventCategory.Building => !StandingBuildings.Duplicate(prefab),
		EventCategory.BlockMan => GodMode.Enabled && HeroIdentity.CanChoose,
		_ => GodMode.Enabled
	};

	void Release(Vector2 position) => Released?.Invoke (currentType, position, prefab, true);

	public void CancelPlacement()
	{
		SpawnFinger = null;
		var dragHandler = selection != null ? selection.GetComponent<DragObjectToWorld> () : null;
		if (dragHandler != null)
			dragHandler.EndPlacement();
		Destroy (gameObject);
	}
}
