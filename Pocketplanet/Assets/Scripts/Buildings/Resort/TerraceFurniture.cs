using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Everything that stands on a terrace. Buildings in the back layers are drawn smaller but the coast is not,
	// so positions are stretched to keep their real distance to the water.
	internal sealed class TerraceFurniture
	{
		const float Buried = 0.01f;

		readonly List<(Transform Part, Vector2 Position)> parts = new();
		readonly List<SpriteRenderer> chairs = new();
		readonly BeachShape shape;
		readonly OutdoorSeats seats;
		readonly RowDepthStyle style;
		readonly Transform ground;
		readonly System.Func<SpriteRenderer> addSeat;
		float scale;

		public TerraceFurniture(BeachShape shape, OutdoorSeats seats, RowDepthStyle style, Transform ground,
			System.Func<SpriteRenderer> addSeat)
		{
			this.shape = shape;
			this.seats = seats;
			this.style = style;
			this.ground = ground;
			this.addSeat = addSeat;
		}

		public IReadOnlyList<SpriteRenderer> Seats => chairs;

		public Vector2 Local(Vector2 position) => position / RowDepth.Scale(style.Row);

		public void Stand(SpriteRenderer part, float x) =>
			parts.Add((part.transform, shape.OnSand(x) + Vector2.down * Buried));

		public void Fit(int count)
		{
			bool changed = scale != RowDepth.Scale(style.Row);
			seats.Count = count;
			while (chairs.Count < count)
			{
				var chair = addSeat();
				Stand(chair, seats.Place(chairs.Count));
				chairs.Add(chair);
				changed = true;
			}
			if (changed)
				Arrange();
		}

		void Arrange()
		{
			scale = RowDepth.Scale(style.Row);
			ground.localScale = Vector3.one / scale;
			foreach (var (part, position) in parts)
				part.localPosition = position / scale;
		}
	}
}
