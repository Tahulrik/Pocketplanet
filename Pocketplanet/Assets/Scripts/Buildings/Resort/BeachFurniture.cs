using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Everything that stands on the sand. Buildings in the back layers are drawn smaller but the coast is not,
	// so positions are stretched to keep their real distance to the water.
	internal sealed class BeachFurniture
	{
		public const float ChairHeight = 0.05f;
		const float Buried = 0.01f;
		static readonly float[] ParasolPlaces = { 0.78f, -0.78f, 0.59f, -0.59f };

		readonly List<(Transform Part, Vector2 Position)> parts = new();
		readonly List<SpriteRenderer> chairs = new();
		readonly List<SpriteRenderer> parasols = new();
		readonly BeachShape beach;
		readonly SunChairs seats;
		readonly RowDepthStyle style;
		readonly Transform sand;
		readonly System.Func<Sprite, string, SpriteRenderer> addChair;
		float scale;

		public BeachFurniture(BeachShape beach, SunChairs seats, RowDepthStyle style, Transform sand,
			System.Func<Sprite, string, SpriteRenderer> addChair)
		{
			this.beach = beach;
			this.seats = seats;
			this.style = style;
			this.sand = sand;
			this.addChair = addChair;
		}

		public static IReadOnlyList<float> Parasols => ParasolPlaces;

		public Vector2 Local(Vector2 position) => position / RowDepth.Scale(style.Row);

		public void Stand(SpriteRenderer part, float x) =>
			parts.Add((part.transform, beach.OnSand(x) + Vector2.down * Buried));

		public void AddParasol(SpriteRenderer parasol, float x)
		{
			parasols.Add(parasol);
			Stand(parasol, x);
		}

		public void Fit(int count, bool shaded, Sprite art)
		{
			bool changed = scale != RowDepth.Scale(style.Row);
			seats.Count = count;
			while (chairs.Count < count)
			{
				var chair = addChair(art, "Sun chair");
				Stand(chair, seats.Place(chairs.Count));
				chairs.Add(chair);
				changed = true;
			}
			foreach (var chair in chairs)
				chair.sprite = art;
			foreach (var parasol in parasols)
				parasol.enabled = !shaded;
			if (changed)
				Arrange();
		}

		void Arrange()
		{
			scale = RowDepth.Scale(style.Row);
			sand.localScale = Vector3.one / scale;
			foreach (var (part, position) in parts)
				part.localPosition = position / scale;
		}
	}
}
