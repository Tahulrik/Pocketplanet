using System;
using UnityEngine;

namespace Buildings
{
	/// <summary>Lets a building come out of thin air or go back into it. It flickers, a little stronger or weaker each time.</summary>
	internal sealed class Fade : MonoBehaviour
	{
		const float Seconds = 6f;
		const int Pulses = 4;

		SpriteRenderer picture;
		SpriteRenderer plaque;
		Action ended;
		bool leaving;
		float age;

		/// <summary>Until it is there it counts as under construction.</summary>
		internal static void In(Building building)
		{
			building.fromConstruction = true;
			Begin(building, false, building.BuildingConstructed);
		}

		internal static void Out(Building building, Action ended) => Begin(building, true, ended);

		static void Begin(Building building, bool leaving, Action ended)
		{
			var fade = building.gameObject.AddComponent<Fade>();
			fade.picture = building.Facade;
			fade.plaque = BuildingPlaque.Fit(building);
			fade.leaving = leaving;
			fade.ended = ended;
			fade.Show();
		}

		// The shade of its row is set earlier in the frame.
		void LateUpdate()
		{
			age += Time.deltaTime;
			Show();
			if (age < Seconds)
				return;
			Destroy(this);
			ended();
		}

		void Show()
		{
			float there = Mathf.Clamp01(leaving ? 1f - age / Seconds : age / Seconds);
			float dip = .5f - .5f * Mathf.Cos(there * Pulses * 2f * Mathf.PI);
			var color = picture.color;
			color.a = there * (1f - dip * (1f - there));
			picture.color = color;
			if (plaque)
				plaque.color = color;
		}
	}
}
