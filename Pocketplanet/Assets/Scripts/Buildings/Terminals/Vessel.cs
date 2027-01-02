using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// A ship or plane seen from the side, with whoever sits in it behind the windows.
	internal sealed class Vessel
	{
		const int GearOrder = -10, CabinOrder = -9, FaceOrder = -8, HullOrder = -7;

		readonly Vector2[] seats;
		readonly FigureCrowd riders;
		readonly GameObject gear;

		public Vessel(Transform root, RowDepthStyle style, VesselLook look, int orderShift)
		{
			Root = root;
			seats = look.Seats;
			if (look.Gear != null)
				gear = SlopePart.Add(root, style, "Gear", look.Gear, GearOrder + orderShift, Vector2.zero).gameObject;
			SlopePart.Add(root, style, "Cabin", look.Cabin, CabinOrder + orderShift, Vector2.zero);
			SlopePart.Add(root, style, "Hull", look.Hull, HullOrder + orderShift, Vector2.zero);
			riders = new FigureCrowd(root, style, FaceOrder + orderShift);
		}

		public Transform Root { get; }

		public void LowerGear(float extension)
		{
			if (gear == null)
				return;
			gear.SetActive(extension > 0f);
			gear.transform.localPosition = Vector3.up * (.14f * (1f - extension));
		}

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
