using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

namespace Buildings
{
	/// <summary>A traveling circus and the home of its artists. It stays for a while, and moves on once it is empty, they are back and nobody is looking.</summary>
	public sealed class Circus : AttractionBuilding, ITemporaryBuilding, IGuestHome
	{
		const float StaySeconds = 600f;
		const string Left = "circusLeft";
		const string Expected = "artistsExpected";

		readonly List<Citizen_Guest> artists = new();
		float secondsLeft = StaySeconds;
		bool bringsArtists = true;

		internal override float Appeal => 2f;
		// The other room is for the artists.
		internal override InteriorRoom RoomForVisitor => InteriorRooms[0];
		internal override bool IsOpen => secondsLeft > 0f;

		Building IGuestHome.Building => this;
		InteriorRoom IGuestHome.Room => InteriorRooms[1];
		Citizen_Guest IGuestHome.Guest => artists.Find(artist => artist != null);
		bool IGuestHome.Stands => this != null && Ready && IsOpen;
		bool IGuestHome.LetsIn => IsOperational && !IsOnFire;
		float IGuestHome.VisitSeconds => secondsLeft;
		void IGuestHome.CheckIn(Citizen_Guest artist) => artists.Add(artist);
		// The circus waits for them, so they stay on the list until they are really gone.
		void IGuestHome.CheckOut(Citizen_Guest artist) { }

		protected override void Update()
		{
			base.Update();
			if (!Ready || CitySaver.IsLoading)
				return;
			if (bringsArtists)
			{
				bringsArtists = false;
				GuestArrival.ReceiveOwners(this);
			}
			secondsLeft = Mathf.Max(0f, secondsLeft - Time.deltaTime);
			if (!IsOpen && PeopleInside.Count == 0 && artists.TrueForAll(artist => artist == null) && !CityInterior.IsOpen && IsUnseen)
				Vanish();
		}

		private protected override void SaveUpgrades(SavedValues to)
		{
			base.SaveUpgrades(to);
			to.Set(Left, secondsLeft);
			if (bringsArtists)
				to.Set(Expected, true);
		}

		// In a saved city the artists come back by themselves, if they were here already.
		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			bringsArtists = from.Flag(Expected);
			if (from.Has(Left))
				secondsLeft = from.Number(Left);
		}
	}
}
