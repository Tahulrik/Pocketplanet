using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// A strip of ground with sun chairs, and the guests who rest there.
	public abstract class SunTerrace : ResortGrounds
	{
		const int GroundOrder = -10, PlantOrder = -9, ParasolOrder = -8, ChairOrder = -7;
		static readonly float[] PlantPlaces = { 0.44f, -1.12f };

		[SerializeField] Sprite chair;
		[SerializeField] Sprite cabana;
		[SerializeField] Sprite parasol;
		[SerializeField] Sprite palm;

		BeachShape beach;
		SunChairs seats;
		BeachFurniture furniture;
		readonly BeachDay[] days = new BeachDay[SunChairs.Most];
		float longestDay;

		internal override float StaySeconds(int outings) => outings * longestDay + Slack;

		private protected abstract GroundColors Colors { get; }
		/// <summary>Null when this kind of ground doesn't fit here.</summary>
		private protected abstract BeachShape ShapeGround(IPlanet planet);

		private protected float Width => PlanetFootprint.For(Owner.gameObject).Width;

		private protected override bool TryBuild(IPlanet planet)
		{
			beach = ShapeGround(planet);
			if (beach == null)
				return false;
			seats = new SunChairs(beach.SeaSide, Owner.Chairs);
			for (int seat = 0; seat < days.Length; seat++)
			{
				days[seat] = new BeachDay(beach, seats.Place(seat));
				longestDay = Mathf.Max(longestDay, days[seat].Duration);
			}
			Furnish();
			return true;
		}

		void Furnish()
		{
			var ground = AddPainted("Ground", BeachArt.Paint(beach, Colors), GroundOrder);
			furniture = new BeachFurniture(beach, seats, Style, ground.transform,
				(art, part) => Add(part, art, ChairOrder, Vector2.zero));
			foreach (float place in PlantPlaces)
				furniture.Stand(Add("Plant", palm, PlantOrder, Vector2.zero), place * beach.SeaSide);
			foreach (float place in BeachFurniture.Parasols)
				furniture.AddParasol(Add("Parasol", parasol, ParasolOrder, Vector2.zero), place * beach.SeaSide);
		}

		private protected override void Fit() =>
			furniture.Fit(Owner.Chairs, Owner.HasCabins, Owner.HasCabins ? cabana : chair);

		private protected override IMiniGuest Welcome(GameObject visitor) =>
			new MiniBather(transform, visitor, days, seats, furniture, Style);
	}
}
