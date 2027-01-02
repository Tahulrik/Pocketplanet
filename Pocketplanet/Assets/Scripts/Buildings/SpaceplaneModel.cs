using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	internal sealed class SpaceplaneModel
	{
		const int FlightOrder = 160;
		const float OrbitScale = 1.74f;
		const float DegreesPerSecond = 240f;
		const float FlameSize = 1.5f;
		const int FlameLayer = 0, CabinLayer = 1, UpperRowLayer = 2, LowerCabinLayer = 3, LowerRowLayer = 4, HelmetLayer = 5, HullLayer = 6;

		readonly SpriteRenderer facade;
		readonly RowDepthStyle row;
		readonly SpriteRenderer[] parts;
		readonly SpriteRenderer flame;
		readonly SpaceplaneWindows windows;
		readonly SortingGroup sorting;
		readonly Vector3 stand;
		readonly float height;

		Transform Root => sorting.transform;

		// The silo changes size and shade with its layer, also while the plane is away.
		public Vector2 PadCentre => facade.transform.TransformPoint(stand + Vector3.up * height / 2);
		public Vector2 Centre => Root.TransformPoint(Vector3.up * height / 2);

		public SpaceplaneModel(SpriteRenderer facade, RowDepthStyle row, int slot)
		{
			this.facade = facade;
			this.row = row;
			stand = SiloParts.SpaceplanePoint(facade, slot);
			sorting = new GameObject($"Spaceplane {slot + 1}").AddComponent<SortingGroup>();
			sorting.gameObject.layer = facade.gameObject.layer;
			sorting.sortingLayerID = facade.sortingLayerID;
			flame = Picture("Flame", "RocketFlame", FlameLayer);
			var hull = Picture("Hull", "Spaceplane", HullLayer);
			// The lower cabin hides the legs of the row above it.
			parts = new[] { Picture("Cabin", "SpaceplaneCabin", CabinLayer), Picture("Lower cabin", "SpaceplaneLowerCabin", LowerCabinLayer), hull };
			height = hull.sprite.bounds.size.y;
			windows = new SpaceplaneWindows(Root, row, LowerRowLayer, UpperRowLayer, HelmetLayer);
			Settle();
		}

		public void Seat(IReadOnlyList<CitizenBehaviour> riders)
		{
			if (!flame.enabled)
				windows.Tint(RowDepth.Tint(row.Row));
			windows.Seat(riders);
		}

		public void Settle()
		{
			sorting.gameObject.SetActive(true);
			sorting.sortingOrder = facade.sortingOrder + 2;
			flame.enabled = false;
			Root.SetParent(facade.transform, false);
			Root.localPosition = stand;
			Root.localRotation = Quaternion.identity;
			Root.localScale = Vector3.one;
			foreach (var part in parts)
				row.SetBaseColor(part, Color.white);
		}

		internal void Plunge(CrashDive dive, float seconds)
		{
			flame.enabled = false;
			if (dive.Heading.sqrMagnitude > 0)
				Root.rotation = Quaternion.RotateTowards(Root.rotation,
					Quaternion.LookRotation(Vector3.forward, dive.Heading), DegreesPerSecond * seconds);
			Root.position = dive.Place - (Vector2)Root.up * (height * Root.localScale.y / 2);
		}

		public void LiftOff()
		{
			foreach (var part in parts)
				row.Forget(part);
			Root.SetParent(null, true);
			sorting.sortingOrder = FlightOrder;
			flame.enabled = true;
		}

		// Climbed runs from 0 on the pad to 1 at the station.
		public void Fly(Vector2 centre, Quaternion upright, float climbed, float burn, float seconds)
		{
			float scale = Mathf.SmoothStep(facade.transform.lossyScale.x, OrbitScale, climbed);
			Root.localScale = Vector3.one * scale;
			Root.rotation = Quaternion.RotateTowards(Root.rotation, upright, DegreesPerSecond * seconds);
			Root.position = centre - (Vector2)Root.up * (height * scale / 2);
			var tint = Color.Lerp(RowDepth.Tint(row.Row), Color.white, climbed);
			foreach (var part in parts)
				part.color = tint;
			windows.Tint(tint);
			flame.transform.localScale = new Vector3(1f, burn * (.8f + .4f * Mathf.PerlinNoise(Time.time * 14f, 0f)), 1f) * FlameSize;
		}

		public void Remove()
		{
			if (sorting == null)
				return;
			windows.Clear();
			sorting.gameObject.SetActive(false);
			Object.Destroy(sorting.gameObject);
		}

		SpriteRenderer Picture(string name, string art, int order)
		{
			var picture = new GameObject(name).AddComponent<SpriteRenderer>();
			picture.gameObject.layer = facade.gameObject.layer;
			picture.transform.SetParent(Root, false);
			picture.sprite = SiloParts.Art(art);
			picture.sortingOrder = order;
			return picture;
		}
	}
}
