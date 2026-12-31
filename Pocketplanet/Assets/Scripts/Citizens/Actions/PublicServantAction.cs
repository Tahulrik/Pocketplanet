using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;
namespace Citizens.Actions
{
	public class PublicServantAction : CitizenAction {


		/// <summary>Whoever they bring along, who needs a seat of their own on the subway.</summary>
		internal virtual CitizenBehaviour Passenger => null;

		/// <summary>Whether the station they work for goes that far and has room for them.</summary>
		protected bool IsServed(Component target) => Self.HomeBuilding is EmergencyStation station
			&& station.HasRoomFor(target, Self) && CrewRoute.Allows(station, Self, target);

		/// <summary>Whether they are on the way to somebody who will need a bed or a cell, or bringing them in.</summary>
		internal virtual bool BringsGuest => false;

		// With no way home, the crew reports back at the station instead of standing at the shore for good.
		protected void ReturnAtOnce() => Self.transform.position = Self.HomeBuilding.transform.position;
	}
}
