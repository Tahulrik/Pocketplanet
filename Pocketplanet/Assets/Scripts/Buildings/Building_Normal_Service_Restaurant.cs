using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	public class Building_Normal_Service_Restaurant : Building_Normal_Service {
		
		internal override Goods Products => Goods.Food;

		// Use this for initialization
		protected override void Start () {
			base.Start ();
		}
		
		// Update is called once per frame
		protected override void Update () {
			base.Update ();
		}
	}
}
