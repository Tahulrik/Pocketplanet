using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A good time at an attraction. Residents are happier afterwards, a special guest stays in the city longer.</summary>
	internal sealed class AttractionTrip : BuildingVisit, IRoomVisit
	{
		const float Shortest = 32f, Longest = 45f;
		readonly AttractionBuilding attraction;

		public InteriorRoom Room { get; private set; }

		internal AttractionTrip(CitizenBehaviour person, AttractionBuilding attraction)
			: this(person, attraction, Random.Range(Shortest, Longest)) { }

		internal AttractionTrip(CitizenBehaviour person, AttractionBuilding attraction, float seconds)
			: base(person, attraction, seconds) => this.attraction = attraction;

		internal AttractionBuilding Destination => attraction;
		protected override bool CanEnter => attraction.TakesVisitors && (attraction.HasRoom || Self is Citizen_Guest);
		protected override void OnArrival() => Room = attraction.RoomForVisitor;

		protected override void OnDeparture(bool completed)
		{
			Room = null;
			if (!completed)
				return;
			if (Self is Citizen_Guest guest)
				guest.Enjoy(attraction);
			else
				Self.mood.EnjoyOuting(attraction.Key, attraction.Fun);
		}
	}
}
