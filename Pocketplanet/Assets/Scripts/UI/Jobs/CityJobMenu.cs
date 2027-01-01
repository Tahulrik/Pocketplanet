using Citizens;
using Citizens.Jobs;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>The small menu about somebody's job while they walk through the city.</summary>
internal sealed class CityJobMenu : MonoBehaviour
{
	const int AboveCity = 200;
	const float Body = .35f;
	static CityJobMenu current;
	Citizen_Civilian person;
	RectTransform stage;
	RectTransform spot;
	JobMenu menu;

	public static bool IsOpen => current != null;

	public static bool Open(Citizen_Civilian person)
	{
		if (CityInterior.IsOpen || person == null || !LabourMarket.StaffNeeded || Camera.main == null)
			return false;
		var canvas = OverlayFactory.CreateOverlay(null, "Job", AboveCity);
		canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		current = canvas.gameObject.AddComponent<CityJobMenu>();
		current.Build(person);
		return true;
	}

	void Build(Citizen_Civilian whose)
	{
		person = whose;
		GameHandler.Instance.CameraController?.CancelMotion();
		var outside = Panel(transform, "Outside", 0, 0, 0, 0, Color.clear);
		outside.rectTransform.anchorMin = Vector2.zero;
		outside.rectTransform.anchorMax = Vector2.one;
		Click(outside, () => menu.Dismiss());
		stage = OverlayFactory.CreateRect(transform, "Stage");
		spot = OverlayFactory.CreateRect(stage, "Person");
		Follow();
		menu = new JobMenu(stage, () => Destroy(gameObject));
		menu.Open(new WorkplaceCard(person, menu), spot);
	}

	void Follow()
	{
		var area = Screen.safeArea;
		bool wide = area.width > area.height * 1.32f;
		stage.localScale = Vector3.one * Mathf.Min(area.width / (wide ? 2280 : 1080), area.height / (wide ? 1120 : 1380));
		stage.position = area.center;
		var camera = Camera.main;
		var feet = person.transform;
		spot.position = (Vector2)camera.WorldToScreenPoint(feet.position + feet.up * Body / 2);
		spot.sizeDelta = Vector2.one * (Body * camera.pixelHeight / (2 * camera.orthographicSize) / stage.localScale.x);
	}

	void LateUpdate()
	{
		if (person == null || Camera.main == null || GameHandler.Instance == null)
		{
			Destroy(gameObject);
			return;
		}
		if (CancelInput.TryUse())
		{
			menu.StepBack();
			return;
		}
		Follow();
		menu.Update();
		menu.Layout();
	}

	void OnDestroy()
	{
		if (current == this)
			current = null;
	}
}
