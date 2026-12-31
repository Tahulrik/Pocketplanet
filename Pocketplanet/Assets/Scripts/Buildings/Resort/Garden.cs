using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The lawn around a hotel on green land, with campfires to sit around.
	public sealed class Garden : OutdoorTerrace
	{
		const int TentOrder = -8, FireOrder = -6, FlameOrder = -5, LogOrder = -4;
		const float FlamesPerSecond = 7f;

		[SerializeField] Sprite log;
		[SerializeField] Sprite firewood;
		[SerializeField] Sprite[] flames;
		[SerializeField] Sprite tent;
		[SerializeField] Sprite marshmallow;

		readonly List<SpriteRenderer> fires = new();
		readonly List<SpriteRenderer> tents = new();

		private protected override GroundColors Colors => GroundColors.Lawn;
		private protected override IReadOnlyList<float> SeatPlaces => OutdoorSeats.CampLogs;

		private protected override BeachShape ShapeGround(IPlanet planet) =>
			new BeachShape(Width, 1, planet.Frame.Radius, hasSea: false);

		private protected override void Furnish()
		{
			foreach (float place in new[] { OutdoorSeats.Campfire, -OutdoorSeats.Campfire })
			{
				tents.Add(Stand("Tent", tent, TentOrder, place));
				Stand("Firewood", firewood, FireOrder, place);
				fires.Add(Stand("Campfire", flames[0], FlameOrder, place));
			}
		}

		private protected override SpriteRenderer AddSeat() => Add("Log", log, LogOrder, Vector2.zero);

		private protected override void Fit()
		{
			base.Fit();
			foreach (var shelter in tents)
				shelter.enabled = Owner.HasCabins;
			bool burning = Owner.Open && Owner.PeopleInside.Count > 0;
			int frame = (int)(Time.time * FlamesPerSecond);
			for (int i = 0; i < fires.Count; i++)
			{
				fires[i].enabled = burning;
				fires[i].sprite = flames[(frame + i) % flames.Length];
			}
		}

		private protected override IMiniGuest Welcome(GameObject visitor, Outings outings) =>
			new MiniCamper(transform, outings, Furniture, Style, marshmallow);
	}
}
