using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

namespace Buildings
{
	/// <summary>The time traveler's home during a visit. It fades in with its guest, and is gone again once they left and nobody is looking.</summary>
	public sealed class TimeMachine : Building, ILandmark, ITemporaryBuilding, IGuestHome
	{
		const string Expected = "guestExpected";

		bool bringsGuest = true;
		bool isLeaving;

		protected override bool CanBurn => false;
		internal override bool TakesDamage => false;
		internal override bool CanBeDemolished => false;
		public override bool IsOperational => Ready;

		internal Citizen_Guest Guest { get; private set; }
		Citizen_Guest IGuestHome.Guest => Guest;
		Building IGuestHome.Building => this;
		InteriorRoom IGuestHome.Room => null;
		bool IGuestHome.Stands => this != null && Ready && !isLeaving;
		bool IGuestHome.LetsIn => Ready && !isLeaving;

		void IGuestHome.CheckIn(Citizen_Guest guest) => Guest = guest;

		// It waits for the guest, who is only forgotten once they are really gone.
		void IGuestHome.CheckOut(Citizen_Guest guest) { }

		void IComesByItself.Appear() => Fade.In(this);

		private protected override void SaveUpgrades(SavedValues to)
		{
			base.SaveUpgrades(to);
			if (bringsGuest)
				to.Set(Expected, true);
		}

		// In a saved city the guest comes back by themself, if they were here already.
		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			bringsGuest = from.Flag(Expected);
		}

		protected override void Update()
		{
			base.Update();
			if (!Ready || isLeaving || CitySaver.IsLoading)
				return;
			if (bringsGuest)
			{
				bringsGuest = false;
				GuestArrival.ReceiveOwners(this);
			}
			else if (Guest == null && PeopleInside.Count == 0 && IsUnseen)
				Vanish();
		}

		internal bool CanLeave => Ready && !isLeaving;

		/// <summary>The player ends the visit. The guest is taken along from wherever they are.</summary>
		internal void SendAway()
		{
			if (!CanLeave)
				return;
			isLeaving = true;
			bringsGuest = false;
			if (Guest != null)
				Guest.LeaveAtOnce();
			Fade.Out(this, Vanish);
		}
	}
}
