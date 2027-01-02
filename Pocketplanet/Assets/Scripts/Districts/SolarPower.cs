using Buildings;
using UnityEngine;

/// <summary>The solar panels in orbit, which give the whole city power while no plant does.</summary>
internal sealed class SolarPower : IBackupPower
{
    readonly SpaceStations stations;

    internal SolarPower(SpaceStations stations) => this.stations = stations;

    public bool Any
    {
        get
        {
            foreach (var station in stations.All)
                if (station.GivesPower)
                    return true;
            return false;
        }
    }

    public bool Supplies(Vector2 place) => Any;
}
