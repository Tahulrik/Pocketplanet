using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The sand between a resort and the sea, with sun chairs.
	public sealed class BeachFront : OutdoorTerrace
	{
		public const float ChairHeight = 0.05f;
		const int ParasolOrder = -8, ChairOrder = -7;
		static readonly float[] ParasolPlaces = { 0.78f, -0.78f, 0.59f, -0.59f };

		[SerializeField] Sprite chair;
		[SerializeField] Sprite cabana;
		[SerializeField] Sprite parasol;

		readonly List<SpriteRenderer> parasols = new();

		private protected override GroundColors Colors => GroundColors.Sand;
		private protected override IReadOnlyList<float> SeatPlaces => OutdoorSeats.SunChairs;

		private protected override BeachShape ShapeGround(IPlanet planet)
		{
			var profile = planet.Surface.Profile;
			var range = ArcRange.Centered(planet.Frame.ToCoord(Owner.transform.position).Arc, Width, profile.Circumference);
			// Arcs grow counter-clockwise, which is to the left for someone standing on the planet.
			int seaSide = -Beaches.SeaSide(profile, range);
			return seaSide == 0 ? null : new BeachShape(range.Length, seaSide, planet.Frame.Radius);
		}

		private protected override void Furnish()
		{
			foreach (float place in ParasolPlaces)
				parasols.Add(Stand("Parasol", parasol, ParasolOrder, place));
		}

		private protected override SpriteRenderer AddSeat() => Add("Sun chair", chair, ChairOrder, Vector2.zero);

		private protected override void Fit()
		{
			base.Fit();
			bool shaded = Owner.HasCabins;
			foreach (var seat in Furniture.Seats)
				seat.sprite = shaded ? cabana : chair;
			foreach (var shade in parasols)
				shade.enabled = !shaded;
		}

		private protected override IMiniGuest Welcome(GameObject visitor, Outings outings) =>
			new MiniBather(transform, outings, Furniture, Style);
	}
}
