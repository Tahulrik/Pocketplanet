using Buildings;
using UnityEngine;

namespace Citizens
{
	/// <summary>A resident's own car. It is always in one place: in the garage, parked at the kerb, or driving.</summary>
	internal sealed class PrivateCar
	{
		const float LongWay = 3f;
		const float FetchRange = 4f;
		const float GarageRange = 1.5f;
		const float KerbNear = .2f;
		const float KerbFar = .35f;
		static Sprite[] pictures;

		readonly Vehicle vehicle;
		bool isGaraged = true;

		internal PrivateCar(Citizen_Civilian owner)
		{
			pictures ??= Resources.LoadAll<Sprite>("ResidentCars");
			vehicle = Vehicle.Create(VehicleModel.Car(pictures[Random.Range(0, pictures.Length)]));
			vehicle.ParkBesideDoors(Random.Range(KerbNear, KerbFar) * (Random.value < .5f ? -1f : 1f));
			vehicle.Assign(owner);
			CarWindow.Fit(vehicle);
			vehicle.PutAside(Reach.Land.Ashore(Reach.ArcOf(owner)));
		}

		/// <summary>Null for everyone without one.</summary>
		internal static PrivateCar Of(Component person) => person is Citizen_Civilian owner ? owner.Car : null;

		internal float Arc => vehicle.Arc;
		internal string Whereabouts => vehicle.IsMoving ? "driving" : isGaraged ? "in the garage" : "parked";

		/// <summary>Whether they can walk to it and then drive there.</summary>
		internal bool CanDrive(float from, float to) => !float.IsPositiveInfinity(Distance(from, to));

		/// <summary>Whether a train, ship or plane leads back to it, and the road from there.</summary>
		internal bool CanDriveAfterRide(float from, float to) => IsJoinedByRide(from) && !float.IsPositiveInfinity(Reach.Roads.Walk(Arc, to));

		/// <summary>On the road, or infinite when they can't drive there.</summary>
		internal float Distance(float from, float to) =>
			Reach.Land.SameLand(from, Arc) ? Reach.Roads.Walk(Arc, to) : float.PositiveInfinity;

		/// <summary>Whether it beats the other way there, which may be infinitely long.</summary>
		internal bool IsWorthIt(float from, float to, float otherSeconds, float walkingSpeed)
		{
			if (Reach.Land.Walk(from, to) <= LongWay)
				return false;
			if (float.IsPositiveInfinity(otherSeconds))
				return CanDrive(from, to) || CanDriveAfterRide(from, to);
			float fetch = Reach.Land.Walk(from, Arc);
			float road = Reach.Roads.Walk(Arc, to);
			return fetch <= FetchRange && road > LongWay && fetch / walkingSpeed + road / vehicle.Model.Speed < otherSeconds;
		}

		internal void Drive(CitizenBehaviour owner, Transform goal)
		{
			isGaraged = false;
			vehicle.Carry(owner, goal, null);
		}

		/// <summary>Its owner is home. A car left somewhere else stays there, unless they could never get to it again.</summary>
		internal void PutAway(Building home)
		{
			float garage = Reach.ArcOf(home);
			bool isLost = !Reach.Land.SameLand(garage, Arc) && !IsJoinedByRide(garage);
			if (vehicle.IsMoving || !isLost && Reach.Land.Walk(garage, Arc) > GarageRange)
				return;
			isGaraged = true;
			vehicle.PutAside(Reach.Land.Ashore(garage));
		}

		/// <summary>The garage stands somewhere else now, with the car inside.</summary>
		internal void MoveWith(Building home)
		{
			if (isGaraged && !vehicle.IsMoving)
				vehicle.PutAside(Reach.Land.Ashore(Reach.ArcOf(home)));
		}

		bool IsJoinedByRide(float from) => Reach.Transit is { } transit && transit.Connects(from, Arc);

		internal void Retire()
		{
			if (vehicle != null)
				vehicle.Retire();
		}
	}
}
