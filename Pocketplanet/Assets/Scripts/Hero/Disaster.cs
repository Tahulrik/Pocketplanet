using Citizens;
using Buildings;
using Military;
using UnityEngine;

internal static class Disaster
{
    internal static bool Active
    {
        get
        {
            foreach (var monster in Threats.Loose)
                if (Threats.IsLoose(monster))
                    return true;
            return AlienShip.NearestThreat(Vector3.zero) != null
                || ZombieSickness.Nearest(Vector3.zero, float.PositiveInfinity) != null
                || Fire != null || MeteorImpact.Incoming != null;
        }
    }

    internal static Building Fire
    {
        get
        {
            foreach (var target in WorldObjects.BuildingsOnFire)
                if (target != null && target.TryGetComponent<Building>(out var building) && building.IsOnFire && building.Ready)
                    return building;
            return null;
        }
    }
}
