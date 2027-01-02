using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// A small copy of a visitor. It waits in the lodge for a free chair, then does a lap.
	internal sealed class MiniSkier : IMiniGuest
	{
		const float TiltShare = 0.75f;
		const float MostTilt = 32f;
		const float Crouch = 0.12f;
		const float CrouchesPerSecond = 1.3f;
		const int Order = -5, SprayOrder = -4;

		readonly SkiRun run;
		readonly ChairLift lift;
		readonly LiftCars cars;
		readonly SnowSpray spray;
		readonly MiniFigure figure;
		readonly CitizenBehaviour person;
		float untilStart;
		float lapTime;
		int pass;
		bool booked;

		public GameObject Visitor { get; }

		public MiniSkier(Transform slope, GameObject visitor, SkiRun run, ChairLift lift, Sprite skis, LiftCars cars, RowDepthStyle style)
		{
			this.run = run;
			this.lift = lift;
			this.cars = cars;
			spray = new SnowSpray(slope, SprayOrder, style);
			Visitor = visitor;
			person = visitor.GetComponent<CitizenBehaviour>();
			figure = new MiniFigure(slope, visitor, "Skier", Order, style);
			figure.Wear("Skis", skis);
		}

		public void Advance(float seconds)
		{
			spray.Advance(seconds);
			if (!booked && !Book())
				return;
			if (untilStart > 0f)
			{
				untilStart -= seconds;
				return;
			}
			lapTime += seconds;
			booked = lapTime < run.Duration;
			figure.Show(booked);
			if (booked)
				Pose(seconds);
			else
				lift.Release(pass);
		}

		public void Remove()
		{
			if (booked)
				lift.Release(pass);
			spray.Remove();
			figure.Remove();
		}

		bool Book()
		{
			if (person.CurrentAction is not ResortVisit visit
				|| !lift.TryBook(run.SecondsToLift, visit.Remaining - run.Duration, out untilStart, out pass))
				return false;
			lapTime = 0f;
			return booked = true;
		}

		void Pose(float seconds)
		{
			var (position, facingLeft, move) = run.At(lapTime);
			float side = facingLeft ? -1f : 1f;
			var root = figure.Root;
			root.localPosition = move == SkiMove.Riding ? position + Vector2.up * cars.SeatHeight : position;
			bool skiing = move == SkiMove.Skiing;
			float crouch = skiing ? Crouch * Mathf.PingPong(lapTime * CrouchesPerSecond * 2f, 1f) : 0f;
			root.localScale = new Vector3(side, 1f - crouch, 1f) * MiniFigure.Size;
			root.localRotation = Quaternion.Euler(0f, 0f, skiing ? -side * Mathf.Min(MostTilt, TiltShare * run.SteepnessAt(lapTime)) : 0f);
			if (skiing)
				spray.Throw(position, side, seconds);
		}
	}
}
