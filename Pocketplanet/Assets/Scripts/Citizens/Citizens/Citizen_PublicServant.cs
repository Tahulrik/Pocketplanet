using UnityEngine;

namespace Citizens
{
	public class Citizen_PublicServant : CitizenBehaviour {

		// Crew actions pick their next job themselves. The default wait would strand them away from their station.
		protected override void TargetDestroyed(GameObject building) { }
	}
}
