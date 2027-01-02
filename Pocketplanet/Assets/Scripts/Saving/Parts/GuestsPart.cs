using System;
using Buildings;
using Citizens;

namespace Saving
{
	/// <summary>Special guests whose time is not up yet. They are back in their room when the city opens.</summary>
	internal sealed class GuestsPart : ISavedPart
	{
		const char Separator = ',';
		readonly CityGuests guests;

		public GuestsPart(GameHandler game) => guests = game.GetComponent<CityGuests>();

		public string Name => "Guests";

		public void Save(SavedSection to, SavedLinks links)
		{
			guests.Save(to.Values);
			foreach (var guest in guests.All)
			{
				if (!guest.IsStaying)
					continue;
				var record = to.AddRecord();
				record.Set("key", guest.name);
				links.Refer(record, "home", guest.Home.Building);
				record.Set("suite", guest.Home.Room?.Index ?? -1);
				record.Set("left", guest.SecondsLeft);
				record.Set("met", guest.Stay.Meetings);
				record.Set("presents", guest.Stay.Presents);
				record.Set("visited", string.Join(Separator, guest.Visited));
			}
		}

		public void Place(SavedSection from, CityLoad load) { }

		// The suites belong to rooms that the resorts only have once they are loaded.
		public void Restore(SavedSection from, CityLoad load)
		{
			load.Each(from, record => Return(record, load.Links));
			guests.Load(from.Values);
		}

		static bool Shares(Citizen_Guest other, string key, GuestProfile profile) =>
			profile.ComesTogether && other.Profile == profile && other.name != key;

		static void Return(SavedValues record, SavedLinks links)
		{
			string key = record.Text("key");
			IGuestHome home = links.Find<Building>(record, "home") switch
			{
				Resort resort => resort.Suites.In(record.Whole("suite", -1)),
				var own => own as IGuestHome
			};
			if (home == null || GuestProfile.Of(key) is not { } profile || home.Guest is { } other && !Shares(other, key, profile))
				return;
			Citizen_Guest.Create(key, profile, home).ResumeStay(record.Number("left"), record.Whole("met"), record.Whole("presents"),
				record.Text("visited", "").Split(Separator, StringSplitOptions.RemoveEmptyEntries));
		}
	}
}
