using System.Collections.Generic;
using Citizens;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(200)]
[RequireComponent(typeof(WorldTapSelector))]
public class SelectionHighlight : MonoBehaviour
{
	[SerializeField] Color color = new Color(1f, 0.9f, 0.52f, 0.75f);

	readonly List<SpriteRenderer> sprites = new List<SpriteRenderer>();
	WorldTapSelector selector;
	Canvas canvas;
	SelectionMask mask;
	Material outline;
	RawImage image;
	Image marker;

	void Awake()
	{
		selector = GetComponent<WorldTapSelector>();
		canvas = OverlayFactory.CreateOverlay(transform, "SelectionHighlightCanvas", 54);
		image = OverlayFactory.CreateRect(canvas.transform, "Highlight").gameObject.AddComponent<RawImage>();
		image.raycastTarget = false;
		mask = new SelectionMask();
		outline = new Material(Resources.Load<Shader>("SelectionOutline"));
		image.material = outline;
		image.texture = mask.Texture;
		image.color = color;
		image.gameObject.SetActive(false);
		marker = OverlayFactory.CreateImage(canvas.transform, "Location", UiShapes.Arrow, new Vector2(26f, 18f), color);
		marker.raycastTarget = false;
		marker.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 180f);
		marker.gameObject.SetActive(false);
	}

	void OnDestroy()
	{
		mask?.Dispose();
		Destroy(outline);
	}

	void LateUpdate()
	{
		var target = selector != null ? selector.Selection?.Current : null;
		var camera = Camera.main;
		bool selected = !CityInterior.IsOpen && target != null && camera != null && !Buried.TryFind(target, out _);
		var bounds = selected ? WorldPicker.CollectVisibleSprites(target, sprites) : default;
		Vector2 position = selected ? camera.WorldToScreenPoint(bounds.center) : Vector3.zero;
		bool onScreen = selected && camera.pixelRect.Contains(position);
		bool visible = onScreen && bounds.size.sqrMagnitude > 0f;
		image.gameObject.SetActive(visible);
		marker.gameObject.SetActive(onScreen && !visible && target.TryGetComponent<CitizenBehaviour>(out _));
		if (!visible)
		{
			marker.rectTransform.position = position + Vector2.up * (18f * canvas.scaleFactor);
			return;
		}

		float pixelsPerUnit = camera.pixelHeight / (2f * camera.orthographicSize);
		float pixels = ((Vector2)bounds.size).magnitude * pixelsPerUnit + 20f;
		image.rectTransform.position = position;
		image.rectTransform.sizeDelta = Vector2.one * (pixels / canvas.scaleFactor);
		outline.SetFloat("_Thickness", Mathf.Clamp(canvas.scaleFactor * 3f, 1.6f, 4f) / pixels);
		mask.Draw(sprites, bounds.center, camera.transform.rotation, pixels / pixelsPerUnit);
	}
}
