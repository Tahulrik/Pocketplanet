using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Citizens;

public class CitizenAnimationManager : MonoBehaviour {

	CitizenBehaviour behaviour;
	bool flies;
	// Use this for initialization
	void Start () {
		behaviour = GetComponent<CitizenBehaviour> ();	
		flies = behaviour is Citizen_Blockman;
		if (!flies)
			gameObject.AddComponent<CitizenGait> ();
		gameObject.AddComponent<CitizenLife> ();
		gameObject.AddComponent<CitizenCheer> ();
	}
	
	// Update is called once per frame
	void Update () {
		if (behaviour.stats.CurrentStatus == Status.Alive) {

			if (behaviour.anim.isInitialized) {
				behaviour.anim.SetBool ("IsIncapacitated", false);
				behaviour.anim.SetBool ("IsDead", false);

			}

			if (flies && behaviour.CurrentSubState == SubState.Moving)
				behaviour.anim.SetInteger ("Movement", (int)behaviour.CurrentMoveSpeed);

		} 
		else if(behaviour.stats.CurrentStatus == Status.Incapacitated)
		{
			if (behaviour.anim.isInitialized) {
				behaviour.anim.SetBool ("IsIncapacitated", true);
			}
		}
		else if(behaviour.stats.CurrentStatus == Status.Dead)
		{
			if (behaviour.anim.isInitialized) {
				behaviour.anim.SetBool ("IsDead", true);

			}
		}
	}
}
