using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Two fingertips that swipe up again and again, each time with the change of layers it causes.</summary>
internal sealed class LayerSwipeDemo : MonoBehaviour
{
	const float FingerSize = 110f;
	const float FingerGap = 150f;
	const float Travel = 420f;
	const float FirstWait = 1f;
	const float SwipeSeconds = .7f;
	const float RestSeconds = 1.1f;
	static readonly Color FingerColor = new(1f, 1f, 1f, .85f);

	SurfaceRow before;
	CanvasGroup look;
	RectTransform hand;
	float age = -FirstWait;
	bool changed;

	internal static void Play(Transform parent)
	{
		var hand = OverlayFactory.CreateRect(parent, "Two fingers");
		hand.SetSiblingIndex(0);
		hand.gameObject.AddComponent<LayerSwipeDemo>();
	}

	void Awake()
	{
		hand = (RectTransform)transform;
		look = gameObject.AddComponent<CanvasGroup>();
		look.alpha = 0f;
		look.blocksRaycasts = false;
		AddFinger(-FingerGap / 2f);
		AddFinger(FingerGap / 2f);
		if (BuildRowSelection.Active != null)
			before = BuildRowSelection.Active.Current;
	}

	void AddFinger(float side) => OverlayFactory.CreateImage(transform, "Finger", UiShapes.OutlinedDisc, Vector2.one * FingerSize, FingerColor)
		.rectTransform.anchoredPosition = Vector2.right * side;

	void Update()
	{
		age += Time.unscaledDeltaTime;
		float way = Mathf.Clamp01(age / SwipeSeconds);
		hand.anchoredPosition = Vector2.up * (Travel * (Mathf.SmoothStep(0f, 1f, way) - .25f));
		look.alpha = Mathf.Sin(Mathf.PI * way);
		if (way >= .5f && !changed)
			ChangeLayer();
		if (age < SwipeSeconds + RestSeconds)
			return;
		age = 0f;
		changed = false;
	}

	void ChangeLayer()
	{
		changed = true;
		if (BuildRowSelection.Active != null)
			BuildRowSelection.Active.PushBack();
	}

	void OnDestroy()
	{
		if (BuildRowSelection.Active != null)
			BuildRowSelection.Active.Select(before);
	}
}
