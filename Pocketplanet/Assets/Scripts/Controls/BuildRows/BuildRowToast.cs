using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

public class BuildRowToast : MonoBehaviour
{
	[SerializeField] float holdSeconds = 0.9f;
	[SerializeField] float fadeSeconds = 0.5f;
	[SerializeField] int fontSize = 36;

	CanvasGroup group;
	RectTransform panel;
	Text label;
	float shownAt = float.NegativeInfinity;

	void Awake()
	{
		var canvas = OverlayFactory.CreateOverlay(transform, "BuildRowToast", 60);
		var pill = OverlayFactory.CreateImage(canvas.transform, "Pill", null, new Vector2(320f, 84f), Color.white);
		HudFrame.Apply(pill, HudFrame.Dark, 6f);
		pill.raycastTarget = false;
		panel = pill.rectTransform;
		label = OverlayFactory.CreateText(pill.transform, "", fontSize);
		label.color = HudFrame.Gold;
		label.rectTransform.anchoredPosition = Vector2.up * 5f;
		group = pill.gameObject.AddComponent<CanvasGroup>();
		group.alpha = 0f;
		group.blocksRaycasts = false;
	}

	void OnEnable() => BuildRowSelection.ActiveRowChanged += Show;

	void OnDisable() => BuildRowSelection.ActiveRowChanged -= Show;

	void Show(SurfaceRow row)
	{
		if (label == null || BuildRowSelection.Active == null || Time.timeSinceLevelLoad < 0.1f)
			return;
		var anchor = new Vector2(0.5f, Screen.width > Screen.height ? 0.62f : 0.74f);
		panel.anchorMin = panel.anchorMax = anchor;
		label.text = $"{row} layer";
		shownAt = Time.unscaledTime;
	}

	void Update()
	{
		var age = Time.unscaledTime - shownAt;
		group.alpha = age < holdSeconds ? 1f : Mathf.Clamp01(1f - (age - holdSeconds) / fadeSeconds);
	}
}
