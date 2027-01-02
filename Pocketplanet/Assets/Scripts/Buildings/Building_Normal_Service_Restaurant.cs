using System.Collections;
using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	public class Building_Normal_Service_Restaurant : Building_Normal_Service, IHasRange, IBusiness {
		
		bool IBusiness.TryLoseLevel() => false;
		internal override Goods Products => Goods.Food;
		internal override bool IsShop => true;
		ArcRange IHasRange.ReachedFrom(float arc) => GroundServedFrom(arc);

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
