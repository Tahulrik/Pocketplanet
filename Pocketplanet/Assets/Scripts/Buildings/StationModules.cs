using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>The garage doors in a station's ground floor and the helipads on its roof.</summary>
	internal sealed class StationModules
	{
		internal const string Folder = "StationVehicles/";
		const float FromCentre = .32f;
		const float RoofAboveWindows = .06f;

		readonly struct Part
		{
			public readonly StationModule Module;
			public readonly float Side;
			public readonly Transform Spot;

			public Part(StationModule module, float side, Transform spot)
			{
				Module = module;
				Side = side;
				Spot = spot;
			}
		}

		readonly EmergencyStation station;
		readonly List<Part> parts = new();

		public StationModules(EmergencyStation station) => this.station = station;

		public StationVehicle Build(StationModule module)
		{
			var part = new Part(module, FreeSide(module), Attach(station.Facade, module.ToString()));
			parts.Add(part);
			Put(part);
			return station.Equip(module, module == StationModule.Helipad ? Deck(part.Spot) : null);
		}

		/// <summary>For a station that got another front.</summary>
		public void Refit()
		{
			foreach (var part in parts)
				Put(part);
		}

		// Two of a kind never share a side. Otherwise they alternate.
		float FreeSide(StationModule module)
		{
			float usual = parts.Count % 2 == 0 ? -1f : 1f;
			foreach (var part in parts)
				if (part.Module == module)
					return -part.Side;
			return usual;
		}

		void Put(Part part)
		{
			var front = station.Facade.sprite;
			float roof = part.Module == StationModule.Helipad ? RoofHeight(front) : 0f;
			part.Spot.localPosition = new Vector2(part.Side * FromCentre * front.bounds.size.x, front.bounds.min.y + roof);
		}

		// The helipads sit on the side wings below the central tower.
		internal static float RoofHeight(Sprite facade)
		{
			float top = 0f;
			foreach (var window in FacadeMap.For(facade.name).Windows)
				top = Mathf.Max(top, window.yMax);
			return top + RoofAboveWindows;
		}

		static Transform Attach(SpriteRenderer facade, string picture)
		{
			var part = new GameObject(picture).AddComponent<SpriteRenderer>();
			part.gameObject.layer = facade.gameObject.layer;
			part.sprite = Resources.Load<Sprite>(Folder + picture);
			part.sortingLayerID = facade.sortingLayerID;
			part.sortingOrder = facade.sortingOrder + 2;
			if (facade.GetComponentInParent<RowDepthStyle>() is { } layer)
				layer.SetBaseColor(part, Color.white);
			part.transform.SetParent(facade.transform, false);
			return part.transform;
		}

		static Transform Deck(Transform pad)
		{
			var deck = new GameObject("Deck").transform;
			deck.SetParent(pad, false);
			deck.localPosition = Vector3.up * pad.GetComponent<SpriteRenderer>().sprite.bounds.max.y;
			return deck;
		}
	}
}
