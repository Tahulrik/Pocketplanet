using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A guest walks into somebody's home without asking and smashes the pots. There is always something in them.</summary>
	internal sealed class PotHunt : BuildingVisit
	{
		const float Shortest = 6f, Longest = 9f;
		const float Dust = .1f;

		readonly Citizen_Guest hunter;
		readonly Building_Normal_Residence home;

		internal PotHunt(Citizen_Guest hunter, Building_Normal_Residence home) : base(hunter, home, Random.Range(Shortest, Longest))
		{
			this.hunter = hunter;
			this.home = home;
		}

		/// <summary>The nearest home where they haven't been yet, or null.</summary>
		internal static Building_Normal_Residence FindHome(Citizen_Guest hunter)
		{
			Building_Normal_Residence nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var home in Building_Normal_Residence.All)
			{
				if (!home.IsOperational || home.IsOnFire || hunter.HasSearched(home) || !Reach.CanReach(hunter, home))
					continue;
				float squared = (home.transform.position - hunter.transform.position).sqrMagnitude;
				if (squared >= distance)
					continue;
				nearest = home;
				distance = squared;
			}
			return nearest;
		}

		protected override void OnDeparture(bool completed)
		{
			if (!completed)
				return;
			GroundImpact.Play(home.transform, Dust);
			hunter.FindPoints(home);
		}
	}
}
