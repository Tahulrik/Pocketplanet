using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Brings a building up from behind the rim, shaking, in a cloud of dust. Until it is up it counts as under construction.</summary>
	internal sealed class HangarRise : MonoBehaviour
	{
		const float Seconds = 6f;
		const float DustSeconds = .55f;
		const float Shake = .012f;
		const float ShakesPerSecond = 14f;

		Building building;
		Transform graphics;
		float depth;
		float width;
		float age;
		float nextDust;

		internal static void Begin(Building building)
		{
			var rise = building.gameObject.AddComponent<HangarRise>();
			building.fromConstruction = true;
			rise.building = building;
			rise.graphics = building.Facade.transform.parent;
			rise.depth = building.Facade.sprite.bounds.size.y;
			rise.width = building.Facade.sprite.bounds.size.x;
			rise.Show();
		}

		void Update()
		{
			if (building.Plot == null)
			{
				Destroy(this);
				return;
			}
			age += Time.deltaTime;
			Show();
			if (age >= Seconds)
				Arrive();
			else if (age >= nextDust)
				Rumble();
		}

		void Show()
		{
			float left = 1f - Mathf.SmoothStep(0f, 1f, age / Seconds);
			float shake = left > 0f ? Shake * Mathf.Sin(age * ShakesPerSecond * 2f * Mathf.PI) : 0f;
			graphics.localPosition = new Vector3(shake, -depth * left);
		}

		void Rumble()
		{
			nextDust += DustSeconds;
			GroundImpact.Play(transform, width * .6f);
			AudioManager.Active?.At(Cue.Stomp, transform.position, .15f, DustSeconds);
		}

		void Arrive()
		{
			GroundImpact.Play(transform, width);
			AudioManager.Active?.At(Cue.Stomp, transform.position, .4f);
			building.BuildingConstructed();
			Destroy(this);
		}
	}
}
