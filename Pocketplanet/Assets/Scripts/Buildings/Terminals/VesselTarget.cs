using UnityEngine;

namespace Buildings
{
	// The dock and the moving model have separate renderers but share a camera target.
	internal sealed class VesselTarget : MonoBehaviour
	{
		internal RouteMiniature Journey { get; private set; }
		internal bool Available => Journey != null && Journey.HasVehicle;

		internal static void Attach(GameObject model, RouteMiniature journey) =>
			model.AddComponent<VesselTarget>().Journey = journey;
	}
}
