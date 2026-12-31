using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	internal sealed class SpaceplaneModel
	{
		const int FlightOrder = 160;
		const float OrbitScale = 3.4f;
		const float DegreesPerSecond = 240f;

		readonly SpriteRenderer facade;
		readonly RowDepthStyle row;
		readonly SpriteRenderer body;
		readonly SpriteRenderer flame;
		readonly SortingGroup inFlight;
		readonly Vector3 stand;
		readonly float height;

		Transform Root => body.transform;

		// The silo changes size and shade with its layer, also while the plane is away.
		public Vector2 PadCentre => facade.transform.TransformPoint(stand + Vector3.up * height / 2);
		public Vector2 Centre => Root.TransformPoint(Vector3.up * height / 2);

		public SpaceplaneModel(SpriteRenderer facade, RowDepthStyle row, int slot)
		{
			this.facade = facade;
			this.row = row;
			stand = SiloParts.SpaceplanePoint(facade, slot);
			body = Picture($"Spaceplane {slot + 1}", "Spaceplane", facade.transform, facade.sortingOrder + 2);
			height = body.sprite.bounds.size.y;
			flame = Picture("Flame", "RocketFlame", Root, body.sortingOrder - 1);
			inFlight = body.gameObject.AddComponent<SortingGroup>();
			inFlight.sortingOrder = FlightOrder;
			Settle();
		}

		public void Settle()
		{
			inFlight.enabled = false;
			flame.enabled = false;
			Root.SetParent(facade.transform, false);
			Root.localPosition = stand;
			Root.localRotation = Quaternion.identity;
			Root.localScale = Vector3.one;
			row.SetBaseColor(body, Color.white);
		}

		public void LiftOff()
		{
			row.Forget(body);
			Root.SetParent(null, true);
			inFlight.enabled = true;
			flame.enabled = true;
		}

		// Climbed runs from 0 on the pad to 1 at the station.
		public void Fly(Vector2 centre, Quaternion upright, float climbed, float burn, float seconds)
		{
			float scale = Mathf.SmoothStep(facade.transform.lossyScale.x, OrbitScale, climbed);
			Root.localScale = Vector3.one * scale;
			Root.rotation = Quaternion.RotateTowards(Root.rotation, upright, DegreesPerSecond * seconds);
			Root.position = centre - (Vector2)Root.up * (height * scale / 2);
			body.color = Color.Lerp(RowDepth.Tint(row.Row), Color.white, climbed);
			flame.transform.localScale = new Vector3(1f, burn * (.8f + .4f * Mathf.PerlinNoise(Time.time * 14f, 0f)), 1f);
		}

		public void Remove()
		{
			if (body == null)
				return;
			body.gameObject.SetActive(false);
			Object.Destroy(body.gameObject);
		}

		SpriteRenderer Picture(string name, string art, Transform parent, int order)
		{
			var picture = new GameObject(name).AddComponent<SpriteRenderer>();
			picture.gameObject.layer = facade.gameObject.layer;
			picture.transform.SetParent(parent, false);
			picture.sprite = SiloParts.Art(art);
			picture.sortingLayerID = facade.sortingLayerID;
			picture.sortingOrder = order;
			return picture;
		}
	}
}
