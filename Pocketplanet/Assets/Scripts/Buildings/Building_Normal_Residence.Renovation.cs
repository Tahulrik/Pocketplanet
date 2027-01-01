using System.Linq;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	public partial class Building_Normal_Residence
	{
		UpgradeWork renovation;

		/// <summary>The prefab of the house it is being turned into, or null.</summary>
		internal Building_Normal_Residence Planned { get; private set; }
		internal override IWorkInProgress Work => renovation != null ? renovation : base.Work;
		internal bool CanRenovate => Ready && !IsOnFire && !IsUnderWork;

		internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade && Planned != null
			? WorkScaffold.Raise(this, purpose, HouseFront.Bigger(this, Planned))
			: base.RaiseCover(purpose);

		/// <summary>Its residents go on living here until it is done, and after.</summary>
		internal void Renovate(GameObject prefab)
		{
			Planned = prefab.GetComponent<Building_Normal_Residence>();
			renovation = UpgradeWork.Begin(this, WorkTimes.ToRenovate(buildingSize, Planned.buildingSize), EndRenovation);
			RefreshActions();
			RefreshCondition();
		}

		void EndRenovation(bool completed)
		{
			var plan = Planned;
			Planned = null;
			renovation = null;
			if (!completed)
				return;
			bool hasOtherSize = MaxInhabitants != plan.MaxInhabitants;
			bool isSmaller = plan.MaxInhabitants < MaxInhabitants;
			HouseFront.Become(this, plan);
			if (isSmaller)
				LetGoOfTheRest();
			populated &= !hasOtherSize;
			RefreshActions();
			RefreshCondition();
		}

		void LetGoOfTheRest()
		{
			foreach (var resident in Inhabitants.Where(person => person != null && person.TryGetComponent<Citizen_Civilian>(out _))
				.Skip(MaxInhabitants + Rooms.Places).ToList())
			{
				Inhabitants.Remove(resident);
				if (Rehousing.Current != null)
					Rehousing.Current.Displace(resident.GetComponent<Citizen_Civilian>());
			}
		}
	}
}
