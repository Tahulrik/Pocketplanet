using System;

namespace PocketPlanet.Planet
{
    /// <summary>The missiles a silo has left. They share the launchers evenly, and only the player fills them up again.</summary>
    public sealed class MissileStock
    {
        public const int PerLauncher = 4;
        const int MissilesPerPoint = 2;

        readonly SiloSlots slots;
        int extra;

        public MissileStock(SiloSlots slots) => this.slots = slots;

        public event Action Changed;

        public int Count { get; private set; }
        public int Capacity => Launchers == 0 ? 0 : Launchers * PerLauncher + extra;
        public int Missing => Capacity - Count;
        public int RefillPrice => (Missing + MissilesPerPoint - 1) / MissilesPerPoint;
        int Launchers => slots.Count(SiloPart.Missiles);

        /// <summary>A launcher comes with its missiles.</summary>
        public void AddLauncher() => Set(Count + PerLauncher + (Launchers == 1 ? extra : 0));

        /// <summary>A bigger magazine comes with its missiles.</summary>
        public void Enlarge(int places)
        {
            extra += places;
            Set(Count + places);
        }

        public bool TryTake()
        {
            if (Count == 0)
                return false;
            Set(Count - 1);
            return true;
        }

        public void Refill() => Set(Capacity);

        public void Restore(int count) => Set(count);

        /// <summary>How many of the places at this launcher exist, and how many of them hold a missile.</summary>
        public (int held, int places) At(int launcher) => (Share(Count, launcher), Share(Capacity, launcher));

        int Share(int total, int launcher) => total / Launchers + (launcher < total % Launchers ? 1 : 0);

        void Set(int count)
        {
            Count = Math.Clamp(count, 0, Capacity);
            Changed?.Invoke();
        }
    }
}
