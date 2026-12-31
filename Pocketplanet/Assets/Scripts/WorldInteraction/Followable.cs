using Buildings;
using Citizens;
using UnityEngine;

/// <summary>Whether something moves around by itself, so the camera can follow it.</summary>
internal static class Followable
{
	internal static bool Is(GameObject target)
	{
		if (target == null || target.TryGetComponent<Building_ConstructionSite>(out _))
			return false;
		if (target.TryGetComponent<CitizenBehaviour>(out _))
			return !Buried.TryFind(target, out _);
		return target.TryGetComponent<Train>(out _) || ActorActionProvider.IsActor(target) || ActorActionProvider.IsVehicle(target);
	}
}
