using Buildings;
using Lean.Touch;
using UnityEngine;
using UnityEngine.UI;

public class DragObjectToWorld : MonoBehaviour
{
	const float NoneLeft = .5f;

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
	CanvasGroup look;
	readonly Vector3[] corners = new Vector3[4];

	internal CardInfo Info { get; private set; }
	internal bool CanPlace { get; private set; }
	internal int Price => cost.Cost;
	internal bool IsFire => category == EventCategory.Fire;
	internal bool NeedsHero => category == EventCategory.BlockMan && !HeroIdentity.CanChoose;
	internal bool AlreadyHere { get; set; }
	internal string PrefabName => prefab.name;
	/// <summary>How many of a special building can be built.</summary>
	internal int Available => GameHandler.Instance.Reserve.CountOf(prefab.name);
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
		if (Info.IsReserved)
			MakeCounter();
		Refresh();
	}

	// The price tag has the symbol for points in its picture, which would make the number look like a price.
	void MakeCounter()
	{
		HudFrame.Apply(price.transform.parent.GetComponent<Image>(), HudFrame.Light, 6f);
		price.rectTransform.anchoredPosition = Vector2.zero;
		price.rectTransform.sizeDelta = new Vector2(-20f, -18f);
		look = transform.parent.gameObject.AddComponent<CanvasGroup>();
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

	internal void Refresh(int delta = 0)
	{
		if (cost == null || GameHandler.Instance == null || selection == null)
			return;

		CanPlace = !AlreadyHere && GameHandler.Instance.gamePoints >= cost.Cost && (!Info.IsReserved || Available > 0 || GodMode.Enabled);
		if (look != null)
			look.alpha = CanPlace ? 1f : NoneLeft;
		if (Info.IsReserved)
			price.text = Available > 0 || !CanPlace ? $"×{Available}" : "Free";
		selection.sprite = placement != null ? HudFrame.Selected : CanPlace ? HudFrame.Dark : HudFrame.Disabled;
		price.color = CanPlace ? HudFrame.Ink : new Color32(171, 53, 47, 255);
	}
}
