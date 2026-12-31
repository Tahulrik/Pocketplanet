using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	// A small copy of how a visitor looks. The style shades it with its building, if it has one.
	internal sealed class MiniFigure
	{
		public const float Size = 0.9f;
		readonly RowDepthStyle style;
		readonly List<SpriteRenderer> layers = new();
		readonly List<Color> colors = new();

		public Transform Root { get; }
		public float Height { get; private set; }

		public MiniFigure(Transform ground, GameObject visitor, string name, int order, RowDepthStyle style)
		{
			this.style = style;
			Root = new GameObject(name).transform;
			Root.gameObject.layer = ground.gameObject.layer;
			Root.SetParent(ground, false);
			Root.gameObject.AddComponent<SortingGroup>().sortingOrder = order;
			Copy(visitor.transform.GetChild(0));
			Root.gameObject.SetActive(false);
		}

		public void Show(bool visible) => Root.gameObject.SetActive(visible);

		/// <summary>For figures that leave the layer of their building, such as people in flight.</summary>
		public void Tint(Color shade)
		{
			for (int i = 0; i < layers.Count; i++)
				layers[i].color = colors[i] * shade;
		}

		public SpriteRenderer Wear(string name, Sprite sprite)
		{
			var layer = AddLayer(name, sprite, Color.white, int.MaxValue);
			layer.transform.localScale = Vector3.one / Size;
			return layer;
		}

		public void Remove()
		{
			foreach (var layer in layers)
				if (style != null)
					style.Forget(layer);
			Object.Destroy(Root.gameObject);
		}

		void Copy(Transform body)
		{
			float feet = float.PositiveInfinity;
			float head = float.NegativeInfinity;
			foreach (var source in CitizenLayers.Visible(body))
			{
				var layer = AddLayer(source.name, source.sprite, source.color, source.sortingOrder);
				var relative = body.worldToLocalMatrix * source.transform.localToWorldMatrix;
				layer.transform.localPosition = (Vector2)relative.GetPosition();
				layer.transform.localRotation = relative.rotation;
				layer.transform.localScale = relative.lossyScale;
				feet = Mathf.Min(feet, relative.MultiplyPoint3x4(source.sprite.bounds.min).y);
				head = Mathf.Max(head, relative.MultiplyPoint3x4(source.sprite.bounds.max).y);
			}
			foreach (var layer in layers)
				layer.transform.localPosition += Vector3.down * feet;
			Height = Mathf.Max(.01f, head - feet);
		}

		SpriteRenderer AddLayer(string name, Sprite sprite, Color color, int order)
		{
			var layer = new GameObject(name).AddComponent<SpriteRenderer>();
			layer.gameObject.layer = Root.gameObject.layer;
			layer.transform.SetParent(Root, false);
			layer.sprite = sprite;
			layer.sortingOrder = Mathf.Min(order, short.MaxValue);
			if (style != null)
				style.SetBaseColor(layer, color);
			else
				layer.color = color;
			layers.Add(layer);
			colors.Add(color);
			return layer;
		}
	}
}
