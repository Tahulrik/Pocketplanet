using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The full-size ship or plane at a terminal, with whoever sits in it behind the windows.
	internal sealed class Vessel
	{
		readonly Vector2[] seats;
		readonly FigureCrowd riders;

		public Vessel(Transform root, RowDepthStyle style, Vector2[] seats, int faceOrder)
		{
			Root = root;
			this.seats = seats;
			riders = new FigureCrowd(root, style, faceOrder);
		}

		public Transform Root { get; }

		public void Seat(TransitTrain vehicle)
		{
			riders.Begin();
			for (int seat = 0; vehicle != null && seat < vehicle.Seats.Count && seat < seats.Length; seat++)
				if (PersonIn(vehicle, seat) is { } person)
					riders.Place(person, seats[seat]);
			riders.Finish();
		}

		// A party of two holds two seats: the first gets the first person, the second the other.
		static CitizenBehaviour PersonIn(TransitTrain vehicle, int seat)
		{
			var trip = vehicle.Seats[seat];
			if (trip == null)
				return null;
			int index = 0;
			for (int earlier = 0; earlier < seat; earlier++)
				if (vehicle.Seats[earlier] == trip)
					index++;
			var party = ((SubwayRide)trip.Party).Riders;
			return index < party.Count && party[index].Exists ? party[index].Person : null;
		}
	}
}
