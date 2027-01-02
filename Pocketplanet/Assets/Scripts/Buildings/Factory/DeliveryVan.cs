using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Drives from the factory to one shop and back, then on to the next one.
	internal sealed class DeliveryVan : MonoBehaviour
	{
		const float Speed = 1.2f;
		const float LoadSeconds = 3f;
		const float UnloadSeconds = 1.5f;

		Factory factory;
		SpriteRenderer picture;
		Building_Normal_Service customer;
		float arc;
		float height;
		float pause;
		bool isAway;
		int number;
		bool isSurplus;

		/// <summary>It sets out behind the vans before it, so they don't drive on top of each other.</summary>
		internal static void Park(Factory factory, int before)
		{
			var van = new GameObject("Delivery van").AddComponent<DeliveryVan>();
			van.factory = factory;
			van.number = before;
			van.picture = van.gameObject.AddComponent<SpriteRenderer>();
			van.picture.sprite = factory.Van;
			van.picture.enabled = false;
			RoadLayer.Attach(van.gameObject);
			van.pause = LoadSeconds * (before + 1);
		}

		void Update()
		{
			isSurplus |= factory != null && number >= factory.Vans;
			if (factory == null || isSurplus && !isAway)
			{
				Destroy(gameObject);
				return;
			}
			if (isAway && Reach.Roads.IsSea(arc))
				LeaveBrokenBridge();
			if (pause > 0f)
				pause -= Time.deltaTime;
			else if (isAway)
				Drive(customer != null ? Reach.ArcOf(customer) : Reach.ArcOf(factory), Speed * Time.deltaTime);
			else if (factory.Running)
				SetOut();
		}

		void SetOut()
		{
			pause = LoadSeconds;
			customer = factory.NextCustomer();
			if (customer == null)
				return;
			pause = 0f;
			isAway = true;
			arc = Reach.ArcOf(factory);
			height = RoadLanes.Kerb;
			Place();
			picture.enabled = true;
			CityAudio.Current?.At(CityCue.Cargo, transform.position, .14f, 2);
		}

		void LeaveBrokenBridge()
		{
			arc = Reach.Roads.Shore(arc);
			Place();
		}

		void Drive(float goal, float distance)
		{
			float heading = Reach.Roads.Heading(arc, goal);
			float left = Reach.Roads.Walk(arc, goal);
			if (heading == 0f || left <= distance)
			{
				Arrive(Reach.Roads.SameLand(arc, goal));
				return;
			}
			height = RoadLanes.Steer(height, heading, left, Time.deltaTime);
			arc = ArcRange.Wrap(arc + heading * distance, Reach.Frame.Circumference);
			picture.flipX = heading > 0f;
			Place();
			CityAudio.Current?.Track(CityCue.Traffic, transform.position, .105f, .84f);
		}

		// Without a way there, because a bridge fell, it gives up the trip.
		void Arrive(bool madeIt)
		{
			if (customer != null)
			{
				if (madeIt && customer.Open)
				{
					customer.Delivered.Fill(factory.StockBonus, Time.time);
					CityAudio.Current?.At(CityCue.Cargo, transform.position, .14f, 2);
				}
				customer = null;
				pause = UnloadSeconds;
				return;
			}
			isAway = false;
			picture.enabled = false;
			pause = LoadSeconds;
		}

		void Place()
		{
			transform.position = Reach.Frame.ToWorld(new PlanetCoord(arc, height));
			transform.rotation = Reach.Frame.UprightRotation(arc);
			picture.sortingOrder = RoadLanes.OrderAt(height);
		}
	}
}
