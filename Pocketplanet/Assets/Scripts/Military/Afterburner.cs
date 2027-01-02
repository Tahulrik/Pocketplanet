using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>The flames of a jet: behind it in flight, below it while it lifts off.</summary>
	internal sealed class Afterburner
	{
		const float Flicker = 30f;
		static readonly Vector2 Tail = new(-.24f, .055f);
		static readonly Vector2 Belly = new(-.02f, .005f);
		static readonly Color32 Hot = new(255, 236, 170, 255);
		static readonly Color32 Cool = new(240, 130, 62, 255);

		readonly EffectMesh flames;
		readonly Renderer picture;

		Afterburner(EffectMesh flames)
		{
			this.flames = flames;
			picture = flames.GetComponent<Renderer>();
		}

		internal static Afterburner Fit(Transform jet) => new(EffectMesh.Create(jet, "Afterburner", 0));

		internal void Burn(int order, bool downwards)
		{
			picture.sortingOrder = order;
			float length = .09f + .03f * Mathf.Sin(Time.time * Flicker);
			if (downwards)
			{
				Flame(Belly + .1f * Vector2.left, Vector2.down, length);
				Flame(Belly + .1f * Vector2.right, Vector2.down, length);
			}
			else
				Flame(Tail, Vector2.left, length);
			flames.Present();
		}

		internal void Off() => flames.Present();

		void Flame(Vector2 root, Vector2 away, float length)
		{
			Ray(root, away, length, .04f, Cool);
			Ray(root, away, length * .55f, .02f, Hot);
		}

		void Ray(Vector2 root, Vector2 away, float length, float width, Color32 colour)
		{
			var side = Vector2.Perpendicular(away) * (width / 2f);
			flames.Quad(root - side, root + side, root + away * length + side * .5f, root + away * length - side * .5f, colour);
		}
	}
}
