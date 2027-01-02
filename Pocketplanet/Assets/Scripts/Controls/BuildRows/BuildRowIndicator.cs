using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BuildRowSelection))]
public class BuildRowIndicator : MonoBehaviour
{
	[SerializeField] string dockPanelName = "Money";
	[SerializeField] float dockOverlap = 12f;
	[SerializeField] Vector2 cornerOffset = new Vector2(40f, -40f);

	const float Width = 204f;
	const float RowHeight = 62f;
	RectTransform frame;
	BuildRowSelection selection;

	void Awake()
	{
		selection = GetComponent<BuildRowSelection>();
		var dock = GameObject.Find(dockPanelName)?.transform as RectTransform;
		var parent = dock != null ? dock : OverlayFactory.CreateOverlay(transform, "BuildRowIndicator", 55).transform;
		var rows = SurfaceRows.FrontToBack;
		var size = new Vector2(Width, RowHeight * rows.Count + 50f);
		var box = OverlayFactory.CreateImage(parent, "LayerSelector", null, size, Color.white);
		box.raycastTarget = false;
		HudFrame.Apply(box, HudFrame.Light, 10f);
		frame = box.rectTransform;
		Position(dock);
		for (int slot = 0; slot < rows.Count; slot++)
			CreateRow(rows[rows.Count - 1 - slot], slot);
	}

	void Position(RectTransform dock)
	{
		if (dock != null)
		{
			frame.anchorMin = frame.anchorMax = new Vector2(0f, 0.5f);
			frame.pivot = new Vector2(1f, 0.5f);
			frame.anchoredPosition = new Vector2(dockOverlap, 0f);
			return;
		}
		frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0f, 1f);
		frame.anchoredPosition = cornerOffset;
	}

	void CreateRow(SurfaceRow row, int slot)
	{
		var hit = OverlayFactory.CreateImage(frame, $"{row} layer", null, new Vector2(Width, RowHeight), Color.clear);
		hit.rectTransform.anchorMin = hit.rectTransform.anchorMax = new Vector2(0.5f, 1f);
		hit.rectTransform.anchoredPosition = Vector2.down * (20f + RowHeight * (slot + 0.5f));
		var button = hit.gameObject.AddComponent<Button>();
		button.transition = Selectable.Transition.None;
		button.navigation = new Navigation { mode = Navigation.Mode.None };
		button.onClick.AddListener(() =>
		{
			if (!CityInterior.IsOpen && selection != null && selection.isActiveAndEnabled)
				selection.Select(row);
		});
		hit.gameObject.AddComponent<BuildRowBar>().Bind(row);
	}

	void OnEnable()
	{
		if (frame != null)
			frame.gameObject.SetActive(true);
	}

	void OnDisable()
	{
		if (frame != null)
			frame.gameObject.SetActive(false);
	}

	void OnDestroy()
	{
		if (frame != null)
			Destroy(frame.gameObject);
	}
}
