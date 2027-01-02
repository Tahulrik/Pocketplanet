using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// A strip of ground with seats, and the guests who rest there.
	public abstract class OutdoorTerrace : ResortGrounds
	{
		const int GroundOrder = -10, PlantOrder = -9;
		static readonly float[] PlantPlaces = { 0.44f, -1.12f };

		[SerializeField] Sprite palm;

		BeachShape shape;
		OutdoorSeats seats;
		BeachDay[] days;
		float longestDay;

		internal override float StaySeconds(int outings) => outings * longestDay + Slack;

		private protected virtual Sprite Plant => palm;
		private protected abstract GroundColors Colors { get; }
		private protected abstract IReadOnlyList<float> SeatPlaces { get; }
		/// <summary>Null when this kind of ground doesn't fit here.</summary>
		private protected abstract BeachShape ShapeGround(IPlanet planet);
		private protected abstract void Furnish();
		private protected abstract SpriteRenderer AddSeat();
		private protected abstract IMiniGuest Welcome(GameObject visitor, Outings outings);

		private protected TerraceFurniture Furniture { get; private set; }
		private protected float Width => PlanetFootprint.For(Owner.gameObject).Width;

		private protected override bool TryBuild(IPlanet planet)
		{
			shape = ShapeGround(planet);
			if (shape == null)
				return false;
			seats = new OutdoorSeats(SeatPlaces, shape.SeaSide, Owner.Chairs);
			days = new BeachDay[seats.Most];
			for (int seat = 0; seat < days.Length; seat++)
			{
				days[seat] = new BeachDay(shape, seats.Place(seat));
				longestDay = Mathf.Max(longestDay, days[seat].Duration);
			}
			var ground = AddPainted("Ground", BeachArt.Paint(shape, Colors), GroundOrder);
			Furniture = new TerraceFurniture(shape, seats, Style, ground.transform, AddSeat);
			foreach (float place in PlantPlaces)
				Stand("Plant", Plant, PlantOrder, place);
			Furnish();
			return true;
		}

		private protected SpriteRenderer Stand(string part, Sprite sprite, int order, float place)
		{
			var picture = Add(part, sprite, order, Vector2.zero);
			Furniture.Stand(picture, place * shape.SeaSide);
			return picture;
		}

		private protected override void Fit() => Furniture.Fit(Owner.Chairs);

		private protected override IMiniGuest Welcome(GameObject visitor) => Welcome(visitor, new Outings(visitor, days, seats));
	}
}
