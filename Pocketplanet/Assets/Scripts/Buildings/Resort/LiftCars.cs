using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The open chairs or closed cabins hanging from the lift's cable.
	internal sealed class LiftCars
	{
		const int DescendingOrder = -7, ChairOrder = -6, CabinOrder = -4;
		const float ChairSeat = 0.1f, CabinFloor = 0.01f;

		readonly List<SpriteRenderer> cars = new();
		readonly Transform slope;
		readonly RowDepthStyle style;
		readonly SkiRun run;
		readonly ChairLift lift;
		readonly Sprite chair;
		readonly Sprite cabin;
		bool closed;

		public LiftCars(Transform slope, RowDepthStyle style, SkiRun run, ChairLift lift, Sprite chair, Sprite cabin)
		{
			this.slope = slope;
			this.style = style;
			this.run = run;
			this.lift = lift;
			this.chair = chair;
			this.cabin = cabin;
		}

		// How far above the line of the lift a rider's feet are.
		public float SeatHeight => closed ? CabinFloor : ChairSeat;
		Sprite Art => closed ? cabin : chair;

		public void Fit(int places, bool cabins)
		{
			if (cars.Count == places && closed == cabins)
				return;
			closed = cabins;
			lift.Chairs = places;
			while (cars.Count < places)
				cars.Add(SlopePart.Add(slope, style, "Chair", Art, ChairOrder, Vector2.zero));
			foreach (var car in cars)
				car.sprite = Art;
			Move();
		}

		public void Move()
		{
			float top = Art.bounds.max.y;
			for (int i = 0; i < cars.Count; i++)
			{
				var (share, up) = lift.Chair(i);
				var place = Vector2.Lerp(run.Base, run.Top, share) + Vector2.up * (SkiSlope.CableHeight - top);
				cars[i].transform.localPosition = up ? place : place + SkiSlope.ReturnCable;
				cars[i].sortingOrder = !up ? DescendingOrder : closed ? CabinOrder : ChairOrder;
			}
		}
	}
}
