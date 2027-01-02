using Buildings;
using Lean.Touch;
using UnityEngine;
using UnityEngine.UI;

public class DragObjectToWorld : MonoBehaviour
{
	[SerializeField] ObjectSpawner spawner;
	[SerializeField] Image icon;
	[SerializeField] Text price;

	GameObject prefab;
	ScrollRect scroller;
	Image selection;
	EventCost cost;
	ObjectSpawner placement;
	EventCategory category;
	CardFace face;
	readonly Vector3[] corners = new Vector3[4];

	internal CardInfo Info { get; private set; }
	internal bool CanPlace { get; private set; }
	internal int Price => cost.Cost;
	internal bool IsFire => category == EventCategory.Fire;
	internal Vector2 TopOnScreen
	{
		get
		{
			((RectTransform)transform).GetWorldCorners(corners);
			return (corners[1] + corners[2]) / 2f;
		}
	}

	public void Bind(GameObject item, ScrollRect tray)
	{
		prefab = item;
		Info = CardInfo.Of(item);
		scroller = tray;
		category = item.TryGetComponent<EventTypeTag>(out var tag) ? tag._EventType : EventCategory.Building;
		cost = item.GetComponentInChildren<EventCost>();
		selection = GetComponent<Image>();
		HudFrame.Apply(selection, HudFrame.Dark, 9f);
		face = new CardFace(transform, icon, item, Info.Name);
		face.Show(item);
		ShowAnyLook();
		price.text = cost.Cost.ToString();
		Refresh();
	}

	void OnEnable()
	{
		GameHandler.PointsRecieved += Refresh;
		GameHandler.PointsSpent += Refresh;
		Refresh();
	}

	void OnDisable()
	{
		GameHandler.PointsRecieved -= Refresh;
		GameHandler.PointsSpent -= Refresh;
		if (placement != null)
			placement.CancelPlacement();
	}

	public void BeginPlacement(LeanFinger finger)
	{
		if (!isActiveAndEnabled || !CanPlace || placement != null)
			return;

		placement = Instantiate(spawner);
		placement.currentType = category;
		placement.SpawnFinger = finger;
		placement.selection = selection;
		placement.prefab = prefab;
		placement.costScript = cost;
		placement.gameObject.AddComponent<PlacementShadow>();
		RangePreview.Attach(placement, prefab);
		LayerPicker.Attach(placement, prefab);
		scroller.enabled = false;
		Refresh();
	}

	public void EndPlacement()
	{
		placement = null;
		if (scroller != null)
			scroller.enabled = true;
		ShowAnyLook();
		Refresh();
	}

	// A home is built with the look on its card, which is a random one each time.
	void ShowAnyLook()
	{
		if (!prefab.TryGetComponent<Building_Normal_Residence>(out var home))
			return;
		prefab = HomeCatalog.AnyLook(home).gameObject;
		cost = prefab.GetComponentInChildren<EventCost>();
		face.Show(prefab);
	}

	void Refresh(int delta = 0)
	{
		if (cost == null || GameHandler.Instance == null || selection == null)
			return;

		CanPlace = GameHandler.Instance.gamePoints >= cost.Cost;
		selection.sprite = placement != null ? HudFrame.Selected : CanPlace ? HudFrame.Dark : HudFrame.Disabled;
		price.color = CanPlace ? HudFrame.Ink : new Color32(171, 53, 47, 255);
	}
}
