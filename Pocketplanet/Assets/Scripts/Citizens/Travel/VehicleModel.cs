using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>What a vehicle looks like, how fast it is and which ways are open to it.</summary>
	internal sealed class VehicleModel
	{
		const float CarSpeed = 4f;
		const float HelicopterSpeed = 5.3f;

		VehicleModel(Sprite picture, float speed, bool flies)
		{
			Picture = picture;
			Speed = speed;
			Flies = flies;
		}

		public Sprite Picture { get; }
		public float Speed { get; }
		public bool Flies { get; }

		public static VehicleModel Car(Sprite picture) => new(picture, CarSpeed, false);
		public static VehicleModel Helicopter(Sprite picture) => new(picture, HelicopterSpeed, true);

		/// <summary>Infinite when there is no way.</summary>
		public float Distance(float from, float to) => Flies
			? ArcRange.Distance(from, Reach.Land.Shore(to), Reach.Frame.Circumference)
			: Reach.Roads.Walk(from, to);
	}
}
