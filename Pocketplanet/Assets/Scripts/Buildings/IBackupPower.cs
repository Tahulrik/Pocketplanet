using UnityEngine;

namespace Buildings
{
    /// <summary>Power for some places while the city has none.</summary>
    public interface IBackupPower
    {
        bool Any { get; }
        bool Supplies(Vector2 place);
    }
}
