using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Flakes thrown up behind a skier. They keep falling for a moment after the skier has moved on.
	internal sealed class SnowSpray
	{
		const int Flakes = 8;
		const float Lifetime = 0.45f;
		const float Gravity = 0.9f;
		const float Size = 0.024f;

		readonly SpriteRenderer[] flakes = new SpriteRenderer[Flakes];
		readonly Vector2[] speeds = new Vector2[Flakes];
		readonly float[] ages = new float[Flakes];
		readonly RowDepthStyle style;
		float untilNext;
		int next;

		public SnowSpray(Transform slope, int order, RowDepthStyle style)
		{
			this.style = style;
			for (int i = 0; i < Flakes; i++)
			{
				var flake = new GameObject("Snow").AddComponent<SpriteRenderer>();
				flake.gameObject.layer = slope.gameObject.layer;
				flake.transform.SetParent(slope, false);
				flake.sprite = SolidSprite.White;
				flake.sortingOrder = order;
				flake.enabled = false;
				style.SetBaseColor(flake, Color.white);
				flakes[i] = flake;
			}
		}

		public void Throw(Vector2 from, float side, float seconds)
		{
			untilNext -= seconds;
			if (untilNext > 0f)
				return;
			untilNext = Lifetime / Flakes;
			ages[next] = 0f;
			speeds[next] = new Vector2(-side * Random.Range(0.05f, 0.25f), Random.Range(0.15f, 0.4f));
			flakes[next].transform.localPosition = from;
			flakes[next].enabled = true;
			next = (next + 1) % Flakes;
		}

		public void Advance(float seconds)
		{
			for (int i = 0; i < Flakes; i++)
			{
				if (!flakes[i].enabled)
					continue;
				ages[i] += seconds;
				flakes[i].enabled = ages[i] < Lifetime;
				speeds[i] += Vector2.down * (Gravity * seconds);
				flakes[i].transform.localPosition += (Vector3)(speeds[i] * seconds);
				flakes[i].transform.localScale = Vector3.one * (Size * (1f - ages[i] / Lifetime));
			}
		}

		public void Remove()
		{
			foreach (var flake in flakes)
			{
				style.Forget(flake);
				Object.Destroy(flake.gameObject);
			}
		}
	}
}
