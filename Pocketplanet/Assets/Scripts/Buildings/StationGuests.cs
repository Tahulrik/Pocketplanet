using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using UnityEngine;

namespace Buildings
{
	/// <summary>People who stay inside a station for a while: patients in their beds, prisoners in their cells.</summary>
	internal abstract class StationGuests
	{
		internal const int StartingPlaces = 2;

		readonly Building station;
		readonly float staySeconds;
		readonly List<Stay> stays = new();
		readonly List<CitizenBehaviour> sent = new();

		sealed class Stay
		{
			public CitizenBehaviour Guest;
			public float Remaining;
		}

		protected StationGuests(Building station, float staySeconds)
		{
			this.station = station;
			this.staySeconds = staySeconds;
		}

		public int ExtraPlaces { get; set; }
		public int Places => StartingPlaces + ExtraPlaces;
		public int Count => stays.Count;

		/// <summary>Whether one more fits, next to those inside and those the rest of the crew is bringing.</summary>
		public bool HasRoom(CitizenBehaviour asking = null)
		{
			sent.RemoveAll(crew => crew == null || crew.Errand is not PublicServantAction { BringsGuest: true });
			int coming = asking != null && sent.Contains(asking) ? sent.Count - 1 : sent.Count;
			return stays.Count + coming < Places;
		}

		public void Expect(CitizenBehaviour crew)
		{
			if (!sent.Contains(crew))
				sent.Add(crew);
		}

		public void Admit(CitizenBehaviour guest) => AdmitFor(guest, staySeconds);

		internal float TimeLeft(CitizenBehaviour guest)
		{
			foreach (var stay in stays)
				if (stay.Guest == guest)
					return stay.Remaining;
			return 0;
		}

		internal void AdmitFor(CitizenBehaviour guest, float remaining)
		{
			stays.Add(new Stay { Guest = guest, Remaining = remaining });
			station.PeopleInside.Add(guest.gameObject);
			guest.CurrentAction?.StopAction();
			guest.CurrentAction = null;
			guest.CurrentState = ActionState.Idle;
			guest.inBuilding = true;
			guest.SetPersonActive(false);
		}

		public void Tick(float elapsed)
		{
			for (int i = stays.Count - 1; i >= 0; i--)
			{
				var stay = stays[i];
				if (stay.Guest == null)
				{
					stays.RemoveAt(i);
					station.PeopleInside.RemoveAll(person => person == null);
					continue;
				}
				Watch(stay.Guest);
				stay.Remaining -= elapsed;
				if (stay.Remaining > 0)
					continue;
				stays.RemoveAt(i);
				BringOutside(stay.Guest);
				Finish(stay.Guest);
			}
		}

		public void Evacuate()
		{
			foreach (var stay in stays)
			{
				if (stay.Guest == null)
					continue;
				BringOutside(stay.Guest);
				CutShort(stay.Guest);
			}
			stays.Clear();
		}

		protected virtual void Watch(CitizenBehaviour guest) { }
		protected abstract void Finish(CitizenBehaviour guest);
		protected abstract void CutShort(CitizenBehaviour guest);

		void BringOutside(CitizenBehaviour guest)
		{
			station.PeopleInside.Remove(guest.gameObject);
			guest.transform.position = station.transform.position;
			guest.inBuilding = false;
			guest.SetPersonActive(true);
			DoorstepWalk.Out(guest, station);
		}
	}
}
