using System;
using UnityEngine;

namespace Buildings
{
	/// <summary>The pictures of one model of ship or plane. Whoever sits in it shows between the cabin and the hull.</summary>
	[Serializable]
	internal sealed class VesselParts
	{
		[Tooltip("The same hull in every paint it comes in.")] public Sprite[] hulls = new Sprite[0];
		public Sprite cabin;
		[Tooltip("The wheels, for planes.")] public Sprite gear;
		public Vector2[] seats = new Vector2[0];
	}
}
