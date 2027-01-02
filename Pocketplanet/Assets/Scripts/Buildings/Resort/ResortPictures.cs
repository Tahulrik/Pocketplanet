using System;
using UnityEngine;

namespace Buildings
{
	[Serializable]
	internal sealed class ResortPictures
	{
		[SerializeField] Sprite lodge;
		[SerializeField] Sprite hotel;
		[SerializeField] Sprite grandHotel;

		public Sprite Of(ResortLevel level) =>
			level == ResortLevel.GrandHotel ? grandHotel : level == ResortLevel.Hotel ? hotel : lodge;
	}
}
