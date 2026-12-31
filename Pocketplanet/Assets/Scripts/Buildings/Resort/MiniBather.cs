using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// A small copy of a visitor. It waits in the resort for a free sun chair, then has its day at the beach.
	internal sealed class MiniBather : IMiniGuest
	{
		const int Order = -6;
		const float BodyDepth = 0.04f, FeetToMiddle = 0.07f;
		const float SwimDepth = 0.075f, Bob = 0.008f, BobsPerSecond = 0.8f;
		const float StepHeight = 0.012f, StepsPerSecond = 3f;

		readonly IReadOnlyList<BeachDay> days;
		readonly SunChairs seats;
		readonly BeachFurniture furniture;
		readonly MiniFigure figure;
		readonly CitizenBehaviour person;
		BeachDay day;
		float time;
		int seat;

		public GameObject Visitor { get; }

		public MiniBather(Transform ground, GameObject visitor, IReadOnlyList<BeachDay> days, SunChairs seats, BeachFurniture furniture, RowDepthStyle style)
		{
			this.days = days;
			this.seats = seats;
			this.furniture = furniture;
			Visitor = visitor;
			person = visitor.GetComponent<CitizenBehaviour>();
			figure = new MiniFigure(ground, visitor, "Bather", Order, style);
		}

		public void Advance(float seconds)
		{
			if (day == null && !TryGoOut())
				return;
			time += seconds;
			if (time < day.Duration)
				Pose();
			else
				GoIn();
		}

		public void Remove()
		{
			if (day != null)
				GoIn();
			figure.Remove();
		}

		bool TryGoOut()
		{
			if (person.CurrentAction is not ResortVisit visit || !seats.TryTake(out seat))
				return false;
			var plan = days[seat];
			if (visit.Remaining < plan.Duration)
			{
				seats.Release(seat);
				return false;
			}
			day = plan;
			time = 0f;
			figure.Show(true);
			return true;
		}

		void GoIn()
		{
			seats.Release(seat);
			day = null;
			figure.Show(false);
		}

		void Pose()
		{
			var (position, facingLeft, move) = day.At(time);
			var root = figure.Root;
			bool lying = move == BeachMove.Lying;
			root.localPosition = furniture.Local(position) + move switch
			{
				BeachMove.Lying => new Vector2(-FeetToMiddle, BeachFurniture.ChairHeight + BodyDepth),
				BeachMove.Swimming => Vector2.up * (Bob * Mathf.Sin(time * BobsPerSecond * 2f * Mathf.PI) - SwimDepth),
				_ => Vector2.up * (StepHeight * Mathf.Abs(Mathf.Sin(time * StepsPerSecond * Mathf.PI)))
			};
			root.localRotation = Quaternion.Euler(0f, 0f, lying ? -90f : 0f);
			root.localScale = new Vector3(facingLeft && !lying ? -1f : 1f, 1f, 1f) * MiniFigure.Size;
		}
	}
}
