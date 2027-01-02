using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class CityFade
{
	readonly SpriteRenderer shade;
	readonly SortingGroup exterior;
	readonly Camera camera;

	public CityFade(Camera camera, Transform facade)
	{
		this.camera = camera;
		shade = new GameObject("City fade").AddComponent<SpriteRenderer>();
		shade.sprite = SolidSprite.White;
		shade.sortingOrder = 30000;
		shade.transform.SetParent(camera.transform, false);
		shade.transform.localPosition = Vector3.forward * (camera.nearClipPlane + 1);

		// The root sorting group also contains the underground foundation. Keep that behind the planet.
		exterior = facade.gameObject.AddComponent<SortingGroup>();
		exterior.sortAtRoot = true;
		exterior.sortingOrder = shade.sortingOrder + 1;
	}

	public void Fade(float amount)
	{
		var height = camera.orthographicSize * 2f;
		shade.transform.localScale = new Vector3(height * camera.aspect, height, 1);
		shade.color = new Color(.038f, .075f, .155f, .68f * amount);
	}

	public void Restore()
	{
		if (shade != null)
			Object.Destroy(shade.gameObject);
		if (exterior != null)
			Object.Destroy(exterior);
	}
}
