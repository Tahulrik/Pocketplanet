using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	public sealed class HomeVisit : BuildingVisit
	{
		readonly Building_Normal_Residence house;
		readonly HostileCitizenTarget target;
		bool wasTargetable;

		public HomeRoom Room { get; private set; }

		public HomeVisit(Citizen_Civilian person, Building_Normal_Residence destination)
			: base(person, destination, Random.Range(14f, 26f))
		{
			house = destination;
			target = person.GetComponent<HostileCitizenTarget>();
			Self.CurrentState = ActionState.Visiting;
		}

		protected override bool CanEnter => Self.HomeBuilding == house || CanHost(house);

		public static bool CanHost(Building_Normal_Residence home)
		{
			bool residentHome = false;
			foreach (var guest in home.PeopleInside)
			{
				if (!home.Inhabitants.Contains(guest))
					return false;
				residentHome = true;
			}
			return residentHome && home.IsOperational && !home.IsOnFire;
		}

		protected override void OnArrival()
		{
			Room = ChooseRoom();
			if (Self.HomeBuilding == house)
				PrivateCar.Of(Self)?.PutAway(house);
			wasTargetable = target.GetValidTarget();
			target.SetValidTarget(false);
			Self.mood.BeginVisit(Room);
		}

		HomeRoom ChooseRoom()
		{
			var rooms = house.Rooms.All;
			var counts = new int[rooms.Count];
			foreach (var guest in house.PeopleInside)
				if (guest != null && guest.TryGetComponent<CitizenBehaviour>(out var person)
					&& person.CurrentAction is HomeVisit visit && visit.Room != null)
					counts[(int)visit.Room.Kind]++;
			int best = Random.Range(0, rooms.Count);
			for (int i = 0; i < counts.Length; i++)
				if (rooms[best].IsUnderConstruction || (counts[i] < counts[best] && !rooms[i].IsUnderConstruction))
					best = i;
			return rooms[best];
		}

		protected override void OnDeparture(bool completed)
		{
			Self.mood.EndVisit(completed);
			Room = null;
			if (wasTargetable)
				target.SetValidTarget(true);
		}
	}
}
