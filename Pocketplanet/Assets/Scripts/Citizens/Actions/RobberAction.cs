using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Citizens;
using Buildings;

namespace Citizens.Actions
{
	public abstract class RobberAction : CitizenAction {

		public delegate void RobberCrime (GameObject GO);

		/// <summary>How long it takes to get what they came for.</summary>
		protected const float RobSeconds = 12f;

		protected override void OnUnreachable() => MonoBehaviour.Destroy(Self.gameObject);

		protected override void OnTurnedAway() => WaitOutside();


	}

}
