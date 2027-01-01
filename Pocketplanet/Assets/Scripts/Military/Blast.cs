using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>A blocky explosion. It is drawn in the order it is given, so it can go off behind a monster.</summary>
	internal sealed class Blast : MonoBehaviour
	{
		const float Seconds = .55f;
		const int Sparks = 9;
		static readonly Color32 White = new(255, 248, 224, 255);
		static readonly Color32 Yellow = new(255, 190, 74, 255);
		static readonly Color32 Red = new(226, 92, 58, 255);
		static readonly Color32 Smoke = new(92, 88, 96, 255);

		EffectMesh drawing;
		float size;
		float age;
		float turn;

		internal static void At(Vector2 place, float size, int order)
		{
			var blast = new GameObject("Blast").AddComponent<Blast>();
			blast.transform.position = place;
			blast.size = size;
			blast.turn = Random.value * Mathf.PI;
			blast.drawing = EffectMesh.Create(blast.transform, "Blast", order);
			blast.Draw();
			AudioManager.Active?.At(Cue.Impact, place, .34f, .08f);
		}

		void Update()
		{
			age += Time.deltaTime / Seconds;
			if (age >= 1f)
				Destroy(gameObject);
			else
				Draw();
		}

		void Draw()
		{
			for (int i = 0; i < Sparks; i++)
			{
				float angle = turn + i * 2f * Mathf.PI / Sparks;
				float reach = size * Mathf.Sqrt(age) * (i % 2 == 0 ? 1f : .65f);
				float width = size * .42f * (1f - age);
				drawing.Block(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach, width, width, i % 3 == 0 ? Smoke : i % 2 == 0 ? Red : Yellow);
			}
			float core = size * Mathf.Max(0f, 1f - 1.8f * age);
			drawing.Block(Vector2.zero, core, core, Yellow);
			drawing.Block(Vector2.zero, core * .6f, core * .6f, White);
			drawing.Present();
		}
	}
}
