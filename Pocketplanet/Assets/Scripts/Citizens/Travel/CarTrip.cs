using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	/// <summary>How somebody uses their own car for one errand: decided once, fetched on foot, driven once.</summary>
	internal sealed class CarTrip
	{
		CitizenAction errand;
		bool isDecided;

		/// <summary>Whether they are on their way to the car.</summary>
		internal bool IsFetching { get; private set; }

		internal void Follow(CitizenAction current)
		{
			if (current == errand)
				return;
			errand = current;
			isDecided = !(current is BuildingVisit);
			IsFetching = false;
		}

		/// <summary>Gives up on the car when a bridge on the way is gone.</summary>
		internal void Check(PrivateCar car, float from, float to)
		{
			if (IsFetching && (car == null || !car.CanDrive(from, to) && !car.CanDriveAfterRide(from, to)))
				IsFetching = false;
		}

		internal void Decide(PrivateCar car, float from, float to, float otherSeconds, float walkingSpeed)
		{
			if (isDecided)
				return;
			isDecided = true;
			IsFetching = car != null && car.IsWorthIt(from, to, otherSeconds, walkingSpeed);
		}

		internal void SetOff(PrivateCar car, CitizenBehaviour owner, Transform goal)
		{
			IsFetching = false;
			car.Drive(owner, goal);
		}
	}
}
