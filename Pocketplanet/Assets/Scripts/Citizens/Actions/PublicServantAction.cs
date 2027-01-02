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

		const float TakeoverInterval = .5f;
		float nextTakeoverCheck;

		/// <summary>Whether another crew has taken this job while they stood outside.</summary>
		protected virtual bool IsTakenOver => false;
		protected virtual void TakeNextJob() { }

		protected override void OnTurnedAway()
		{
			WaitOutside();
			if (Time.time < nextTakeoverCheck)
				return;
			nextTakeoverCheck = Time.time + TakeoverInterval;
			if (IsTakenOver)
				TakeNextJob();
		}

		// A crew stuck at a full waiting room doesn't keep one on the other side from going.
		protected bool IsAnswering(Component target, Component asker) =>
			!Self.Travel.IsTurnedAway || Reach.SameLand(Self, target) || !Reach.SameLand(asker, target);

		// With no way home, the crew reports back at the station instead of standing at the shore for good.
		protected void ReturnAtOnce() => Self.transform.position = Self.HomeBuilding.transform.position;
	}
}
