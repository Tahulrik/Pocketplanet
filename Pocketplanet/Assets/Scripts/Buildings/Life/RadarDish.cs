using UnityEngine;

namespace Buildings
{
	// A mast with a dish that keeps turning. Every block narrows as the dish swings away from the viewer.
	internal sealed class RadarDish : RooftopPiece
	{
		const float TurnsPerSecond = .22f;
		const float MastHeight = .1f;
		const float Sunk = .1f;
		const float Narrowest = .02f;

		static readonly Color Mast = new Color32(41, 52, 81, 255);
		static readonly Color Metal = new Color32(126, 142, 150, 255);
		static readonly Color Bright = new Color32(214, 224, 224, 255);
		static readonly Color Lamp = new Color32(255, 190, 74, 255);

		static readonly (Rect Area, Color Color)[] Shape =
		{
			(new Rect(-.15f, .14f, .3f, .03f), Mast),
			(new Rect(-.13f, .11f, .26f, .03f), Mast),
			(new Rect(-.09f, .09f, .18f, .02f), Mast),
			(new Rect(-.14f, .145f, .28f, .02f), Bright),
			(new Rect(-.1f, .115f, .2f, .02f), Metal),
			(new Rect(-.01f, .17f, .02f, .05f), Mast),
			(new Rect(-.015f, .21f, .03f, .02f), Lamp)
		};

		readonly Transform[] parts = new Transform[Shape.Length];

		protected override void Assemble(SpriteRenderer facade)
		{
			Block("Mast", new Vector2(0f, (MastHeight - Sunk) / 2f), new Vector2(.03f, MastHeight + Sunk), Mast);
			for (int i = 0; i < Shape.Length; i++)
				parts[i] = Block("Dish", Shape[i].Area.center, Shape[i].Area.size, Shape[i].Color).transform;
		}

		protected override void Animate()
		{
			float facing = Mathf.Cos(Time.time * TurnsPerSecond * 2f * Mathf.PI);
			for (int i = 0; i < parts.Length; i++)
			{
				var size = Shape[i].Area.size;
				parts[i].localScale = new Vector3(Mathf.Max(Narrowest, size.x * Mathf.Abs(facing)), size.y, 1f);
			}
		}
	}
}
