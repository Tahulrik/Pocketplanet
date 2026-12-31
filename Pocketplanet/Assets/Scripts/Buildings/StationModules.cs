using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Puts garage doors in a station's ground floor and helipads on its roof.</summary>
	internal static class StationModules
	{
		const string Folder = "StationVehicles/";
		const float FromCentre = .32f;
		const float RoofAboveWindows = .06f;

		public static Vehicle Build(EmergencyStation station, StationModule module, int place)
		{
			var facade = station.Facade;
			var bounds = facade.sprite.bounds;
			float side = (place == 0 ? -1f : 1f) * FromCentre * bounds.size.x;
			bool flies = module == StationModule.Helipad;
			var spot = Attach(facade, module.ToString(), new Vector2(side, bounds.min.y + (flies ? RoofHeight(facade.sprite) : 0f)));
			var picture = Resources.Load<Sprite>($"{Folder}{station.Livery}{(flies ? "Helicopter" : "Car")}");
			var vehicle = Vehicle.Create(flies ? VehicleModel.Helicopter(picture) : VehicleModel.Car(picture));
			vehicle.BelongsTo(station.transform, flies ? Deck(spot) : null);
			return vehicle;
		}

		// The sign in the middle stands higher than the roof beside it.
		static float RoofHeight(Sprite facade)
		{
			float top = 0f;
			foreach (var window in FacadeMap.For(facade.name).Windows)
				top = Mathf.Max(top, window.yMax);
			return top + RoofAboveWindows;
		}

		static Transform Attach(SpriteRenderer facade, string picture, Vector2 place)
		{
			var part = new GameObject(picture).AddComponent<SpriteRenderer>();
			part.gameObject.layer = facade.gameObject.layer;
			part.sprite = Resources.Load<Sprite>(Folder + picture);
			part.sortingLayerID = facade.sortingLayerID;
			part.sortingOrder = facade.sortingOrder + 1;
			if (facade.GetComponentInParent<RowDepthStyle>() is { } layer)
				layer.SetBaseColor(part, Color.white);
			part.transform.SetParent(facade.transform, false);
			part.transform.localPosition = place;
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
