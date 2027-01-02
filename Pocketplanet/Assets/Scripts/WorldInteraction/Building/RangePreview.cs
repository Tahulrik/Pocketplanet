using Buildings;
using Citizens;
using UnityEngine;

/// <summary>Shows what a building would reach and change from the place where its card would land.</summary>
public sealed class RangePreview : MonoBehaviour
{
	const float EdgeOfScreen = .7f;
	const float DegreesPerSecond = 24f;
	const float SpareGround = 1.5f;

	ObjectSpawner spawner;
	Component building;
	EffectPreview preview;

	public static void Attach(ObjectSpawner spawner, GameObject prefab)
	{
		if (!prefab.TryGetComponent<Damageable>(out var building) || !EffectPreview.HasAny(building))
			return;
		var range = spawner.gameObject.AddComponent<RangePreview>();
		range.spawner = spawner;
		range.building = building;
	}

	void LateUpdate()
	{
		var spot = spawner.Spot;
		if (spot.Width <= 0f || !spawner.OverWorld || Reach.Land == null)
		{
			if (preview != null)
				preview.Hide();
			return;
		}
		if (preview == null)
			preview = EffectPreview.Open(building, SpareGround);
		TurnAtTheEdge();
		preview.Show(Reach.Frame.ToCoord(spot.Position).Arc, spot.Fits);
	}

	// The finger is busy, so the planet turns by itself when the card comes near the side of the screen.
	void TurnAtTheEdge()
	{
		float side = spawner.SpawnFinger.ScreenPosition.x / Screen.width * 2f - 1f;
		float push = Mathf.InverseLerp(EdgeOfScreen, 1f, Mathf.Abs(side));
		if (push > 0f && CameraRig.Controller != null)
			CameraRig.Controller.TurnOverview(-Mathf.Sign(side) * push * DegreesPerSecond * Time.unscaledDeltaTime);
	}

	void OnDestroy()
	{
		if (preview != null)
			Destroy(preview.gameObject);
	}
}
