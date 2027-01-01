using UnityEngine;

namespace Citizens
{
	/// <summary>Something a station owns and lends to one of its crew.</summary>
	internal abstract class StationVehicle : MonoBehaviour
	{
		internal CitizenBehaviour Driver { get; private protected set; }
		internal abstract bool IsFree { get; }

		/// <summary>Its crew is home, or gone.</summary>
		internal abstract void TakeBack();

		/// <summary>Its station is gone.</summary>
		internal abstract void Retire();
	}
}
