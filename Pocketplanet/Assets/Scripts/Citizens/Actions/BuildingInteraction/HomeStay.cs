using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A special guest rests where they live during their visit.</summary>
	internal sealed class HomeStay : BuildingVisit, IRoomVisit
	{
		readonly IGuestHome home;

		public InteriorRoom Room => Inside ? home.Room : null;

		internal HomeStay(Citizen_Guest guest, IGuestHome home) : this(guest, home, Random.Range(15f, 25f)) { }

		internal HomeStay(Citizen_Guest guest, IGuestHome home, float seconds) : base(guest, home.Building, seconds) => this.home = home;

		protected override void OnDeparture(bool completed) { }
	}
}
