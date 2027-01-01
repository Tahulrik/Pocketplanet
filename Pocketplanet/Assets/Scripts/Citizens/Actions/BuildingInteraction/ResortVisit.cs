using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	// A free stay. The hotel's dining hall and spa make guests happier, a plain lodge does not.
	public sealed class ResortVisit : BuildingVisit, IRoomVisit
	{
		const int MostOutings = 2;
		readonly Resort resort;
		readonly PersonMood mood;

		public InteriorRoom Room { get; private set; }
		internal float Remaining => actionTimer - timer;

		public ResortVisit(Citizen_Civilian person, Resort destination)
			: base(person, destination, destination.StaySeconds(Random.Range(1, MostOutings + 1)))
		{
			resort = destination;
			mood = person.mood;
		}

		protected override bool CanEnter => resort.HasRoom;
		protected override void OnArrival() => Room = resort.RoomForGuest();

		protected override void OnDeparture(bool completed)
		{
			Room = null;
			if (completed && mood != null)
				mood.EnjoyOuting(nameof(Resort), resort.HappinessBonus);
		}
	}
}
