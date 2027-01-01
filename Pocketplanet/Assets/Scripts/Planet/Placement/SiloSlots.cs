using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    public enum SiloPart
    {
        Missiles,
        RocketPad,
        SpaceplanePad
    }

    public sealed class SiloSlots
    {
        public const int Capacity = 3;
        const int OpenAtStart = 1;
        readonly List<SiloPart> parts = new List<SiloPart>(Capacity);

        public IReadOnlyList<SiloPart> Parts => parts;
        public int Bays { get; private set; } = OpenAtStart;
        public bool IsExpanded => Bays > OpenAtStart;
        public bool CanExpand => Bays < Capacity;
        public bool HasRoom => parts.Count < Bays;
        public bool CanStillGrow => parts.Count < Capacity;

        public bool TryExpand()
        {
            if (!CanExpand)
                return false;
            Bays++;
            return true;
        }

        public bool TryAdd(SiloPart part)
        {
            if (!HasRoom)
                return false;
            parts.Add(part);
            return true;
        }

        // Only a rocket pad can become something else.
        public bool TryReplace(int slot, SiloPart part)
        {
            if (slot < 0 || slot >= parts.Count || parts[slot] != SiloPart.RocketPad)
                return false;
            parts[slot] = part;
            return true;
        }

        public bool Has(SiloPart part) => parts.Contains(part);

        public int Count(SiloPart part)
        {
            int count = 0;
            foreach (var installed in parts)
                if (installed == part)
                    count++;
            return count;
        }

        // Cycles through the slots holding this part, starting after the given slot. Returns -1 when there are none.
        public int Next(SiloPart part, int after = -1)
        {
            for (int step = 1; step <= parts.Count; step++)
            {
                int slot = (after + step) % parts.Count;
                if (parts[slot] == part)
                    return slot;
            }
            return -1;
        }
    }
}
