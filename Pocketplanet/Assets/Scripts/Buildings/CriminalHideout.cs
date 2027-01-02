using Citizens;
using UnityEngine;

namespace Buildings
{
	internal sealed class CriminalHideout
	{
		internal const int OperationPrice = 1;

		internal static event System.Action<CriminalHideout> Appeared;

		internal Building_Normal Place { get; }
		internal int Room { get; }
		internal bool IsFamily => Place is Building_Normal_Service_Restaurant;
		internal bool Active => Place != null && !Place.IsAbandoned && Place.Hideout == this;
		internal string Name => IsFamily ? "Family hideout" : "Criminal den";

		CriminalHideout(Building_Normal place, int room)
		{
			Place = place;
			Room = room;
		}

		internal static string Appear(bool family)
		{
			if (GodMode.ProtectCity)
				return null;
			Building_Normal chosen = null;
			int count = 0;
			foreach (var building in Object.FindObjectsByType<Building_Normal>())
			{
				if (!(family ? building is Building_Normal_Service_Restaurant : building is Building_Normal_Residence)
					|| !building.Ready || building.IsOnFire || building.Hideout != null || building.InteriorRooms.Count == 0)
					continue;
				if (Random.Range(0, ++count) == 0)
					chosen = building;
			}
			if (chosen == null)
				return null;
			var site = Establish(chosen, Random.Range(0, chosen.InteriorRooms.Count));
			EventJingles.Play(family ? Jingle.FamilyHideout : Jingle.CriminalDen);
			ArrivalNotice.Show(chosen, site.Name, "Tap to locate. Police need Dispatch level 3.");
			Appeared?.Invoke(site);
			return site.Name;
		}

		internal static CriminalHideout Establish(Building_Normal place, int room)
		{
			if (place.Hideout != null)
				return place.Hideout;
			var site = new CriminalHideout(place, room);
			place.Hideout = site;
			if (Saving.CitySaver.IsLoading)
				return site;
			foreach (var actor in WorldObjects.People)
				if (actor is Citizen_Civilian person && person != null)
					site.Recruit(person);
			place.RefreshActions();
			return site;
		}

		internal void Recruit(Citizen_Civilian person)
		{
			if (!Active || (IsFamily ? person.Job?.Place : person.HomeBuilding) != Place)
				return;
			person.Crime ??= new CriminalRecord();
			person.Crime.Join(this);
		}

		bool CanRaid()
		{
			if (!Active || !Place.Ready)
				return false;
			foreach (var station in EmergencyStation.All)
				if (station is Building_PublicService_PoliceStation police && police != null && police.CanRaid(Place))
					return true;
			return false;
		}

		internal bool Clear()
		{
			var payer = GameHandler.Instance;
			if (!CanRaid() || !UpgradePrice.CanPay(payer, OperationPrice))
				return false;
			Disband();
			UpgradePrice.Pay(payer, OperationPrice);
			return true;
		}

		internal static string LuckyBreak()
		{
			CriminalHideout chosen = null;
			int count = 0;
			foreach (var home in Building_Normal_Residence.All)
				Consider(home);
			foreach (var service in GameHandler.Instance.Finances.Services)
				Consider(service);
			if (chosen == null)
				return null;
			chosen.Disband();
			return $"{chosen.Name} cleared";

			void Consider(Building_Normal place)
			{
				if (place != null && place.Ready && place.Hideout is { Active: true } site && Random.Range(0, ++count) == 0)
					chosen = site;
			}
		}

		void Disband()
		{
			Place.Hideout = null;
			EventJingles.Play(Jingle.HideoutCleared);
			Place.RefreshActions();
		}
	}
}
