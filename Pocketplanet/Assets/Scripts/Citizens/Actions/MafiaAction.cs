using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Citizens;
using Buildings;

namespace Citizens.Actions
{
	public abstract class MafiaAction : CitizenAction {

		public delegate void MafiaCrime (GameObject GO);

		protected override void OnUnreachable() => ((Citizen_Criminal)Self).LayLow();

		protected override void OnTurnedAway() => WaitOutside();

		protected ParticleSystem Gunparticle;


	}
}
