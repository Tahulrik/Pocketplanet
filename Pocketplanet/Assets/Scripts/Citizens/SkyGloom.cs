using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	internal sealed class SkyGloom : MonoBehaviour, IWorldMoodEffect
	{
		const string AirPath = "Background/Sky";
		static readonly Color Gloom = new(.34f, .27f, .32f);

		SpriteRenderer air;
		WorldMoodController controller;
		Color clear;

		void Start()
		{
			var sky = GameObject.Find(AirPath);
			if (sky == null || PlanetHost.Active == null || !sky.TryGetComponent(out air))
				return;
			clear = air.color;
			controller = PlanetHost.Active.GetComponent<WorldMoodController>();
			if (controller != null)
				controller.Register(this);
		}

		public void Apply(float mood)
		{
			if (air != null)
				air.color = Color.Lerp(clear, clear * Gloom, -mood);
		}

		void OnDestroy()
		{
			if (controller != null)
				controller.Unregister(this);
		}
	}
}
