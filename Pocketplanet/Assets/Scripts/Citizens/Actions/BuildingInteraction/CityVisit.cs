using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A special guest drops in at a home or a shop to see how people live here.</summary>
	internal sealed class CityVisit : BuildingVisit
	{
		const float Shortest = 8f, Longest = 14f;
		const float FarthestWalk = 14f;

		readonly Citizen_Guest guest;

		internal Building Destination { get; }

		internal CityVisit(Citizen_Guest guest, Building building) : this(guest, building, Random.Range(Shortest, Longest)) { }

		internal CityVisit(Citizen_Guest guest, Building building, float seconds) : base(guest, building, seconds)
		{
			this.guest = guest;
			Destination = building;
		}

		/// <summary>Any home or shop around here where they haven't been yet, or null.</summary>
		internal static Building FindBuilding(Citizen_Guest guest)
		{
			if (Reach.Land == null)
				return null;
			float from = Reach.ArcOf(guest);
			Building picked = null;
			int count = 0;
			foreach (var building in Object.FindObjectsByType<Building_Normal>())
				if (building.IsOperational && !building.IsOnFire && !guest.Stay.HasSeen(building)
					&& Reach.Land.Walk(from, Reach.ArcOf(building)) <= FarthestWalk && Random.Range(0, ++count) == 0)
					picked = building;
			return picked;
		}

		protected override void OnDeparture(bool completed)
		{
			if (completed)
				guest.See(Destination);
		}
	}
}
