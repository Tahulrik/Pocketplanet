using UnityEngine;

namespace Buildings
{
	public sealed class Zoo : ParkBuilding
	{
		private protected override string WhatComesNext => Growth.Level == 1 ? "Four habitats" : "Six habitats";
		internal override Sprite FrontAt(int level) => Facade.sprite;
	}
}
