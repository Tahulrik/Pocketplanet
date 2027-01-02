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
		[SerializeField] Sprite deck;
		[SerializeField] Sprite shelter;
		[SerializeField] Sprite flag;
		[SerializeField] Sprite cactus;
		[SerializeField] Sprite canopy;

		MountainTrail trail;
		SpriteRenderer pavilion;
		SpriteRenderer pennant;

		readonly List<SpriteRenderer> fires = new();
		readonly List<SpriteRenderer> tents = new();

		bool InDesert => Owner.Kind == ResortKind.Desert;
		private protected override Sprite Plant => InDesert ? cactus : base.Plant;
		private protected override GroundColors Colors => InDesert ? GroundColors.Sand : GroundColors.Lawn;
		private protected override IReadOnlyList<float> SeatPlaces => OutdoorSeats.CampLogs;

		private protected override BeachShape ShapeGround(IPlanet planet) =>
			new BeachShape(Width, 1, planet.Frame.Radius, hasSea: false);

		private protected override void Furnish()
		{
			if (Owner.TryGetComponent<PlanetOccupant>(out var plot) && plot.OnMountain)
			{
				var planet = PlanetHost.Active.Planet;
				var arc = planet.Frame.ToCoord(Owner.transform.position).Arc;
				if (planet.Surface.MountainAt(Style.Row, arc) is { IsSnowy: false } mountain)
					BuildLookout(mountain);
			}
			foreach (float place in new[] { OutdoorSeats.Campfire, -OutdoorSeats.Campfire })
			{
				tents.Add(Stand("Tent", tent, TentOrder, place));
				Stand("Firewood", firewood, FireOrder, place);
				fires.Add(Stand("Campfire", flames[0], FlameOrder, place));
			}
		}

		void BuildLookout(MountainFeature mountain)
		{
			trail = new MountainTrail(mountain);
			AddPainted("Trail", trail.Draw(), -8);
			var top = Vector2.up * mountain.Height;
			Add("Lookout", deck, -10, top - Vector2.up * .15f);
			pavilion = Add("Shelter", InDesert ? canopy : shelter, -11, top + Vector2.left * .165f);
			pennant = Add("Summit flag", flag, -11, top + new Vector2(-.09f, InDesert ? .30f : .32f));
		}

		private protected override SpriteRenderer AddSeat() => Add("Log", log, LogOrder, Vector2.zero);

		private protected override void Fit()
		{
			base.Fit();
			if (trail != null)
			{
				pavilion.enabled = Owner.Level != ResortLevel.Lodge;
				pennant.enabled = Owner.Level == ResortLevel.GrandHotel;
			}
			foreach (var campTent in tents)
				campTent.enabled = Owner.HasCabins;
			bool burning = Owner.Open && Owner.PeopleInside.Count > 0;
			int frame = (int)(Time.time * FlamesPerSecond);
			for (int i = 0; i < fires.Count; i++)
			{
				fires[i].enabled = burning;
				fires[i].sprite = flames[(frame + i) % flames.Length];
			}
		}

		private protected override IMiniGuest Welcome(GameObject visitor, Outings outings) =>
			new MiniCamper(transform, outings, Furniture, Style, marshmallow, trail);
	}
}
