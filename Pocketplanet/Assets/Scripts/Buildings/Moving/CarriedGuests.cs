using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	/// <summary>The people hidden in a building, who come out where it stands now.</summary>
	internal sealed class CarriedGuests
	{
		readonly Transform building;
		readonly List<(Transform Person, Vector3 Place)> guests = new();

		public CarriedGuests(Building building)
		{
			this.building = building.transform;
			foreach (var guest in building.Hidden)
				if (guest != null)
					guests.Add((guest.transform, this.building.InverseTransformPoint(guest.transform.position)));
		}

		public void Follow()
		{
			foreach (var (person, place) in guests)
			{
				var now = building.TransformPoint(place);
				now.z = person.position.z;
				person.SetPositionAndRotation(now, building.rotation);
			}
		}
	}
}
