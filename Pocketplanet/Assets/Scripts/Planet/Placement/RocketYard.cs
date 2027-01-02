namespace PocketPlanet.Planet
{
    public sealed class RocketYard
    {
        public const float BuildSeconds = 20f;

        readonly SiloSlots slots;
        readonly float?[] progress = new float?[SiloSlots.Capacity];

        public RocketYard(SiloSlots slots) => this.slots = slots;

        public bool HasFreePad => FreePad >= 0;
        public bool HasFinished => Finished >= 0;

        public float? ProgressAt(int slot) => progress[slot];

        public float? FurthestUnfinished
        {
            get
            {
                float? furthest = null;
                foreach (var rocket in progress)
                    if (rocket < 1f && (furthest == null || rocket > furthest))
                        furthest = rocket;
                return furthest;
            }
        }

        // An empty rocket pad, or -1.
        public int FreePad
        {
            get
            {
                for (int slot = 0; slot < slots.Parts.Count; slot++)
                    if (slots.Parts[slot] == SiloPart.RocketPad && progress[slot] == null)
                        return slot;
                return -1;
            }
        }

        int Finished
        {
            get
            {
                for (int slot = 0; slot < progress.Length; slot++)
                    if (progress[slot] >= 1f)
                        return slot;
                return -1;
            }
        }

        public bool TryStart(out int slot)
        {
            slot = FreePad;
            if (slot < 0)
                return false;
            progress[slot] = 0f;
            return true;
        }

        public bool TryResume(int slot, float built)
        {
            if (slot < 0 || slot >= slots.Parts.Count || slots.Parts[slot] != SiloPart.RocketPad)
                return false;
            progress[slot] = System.Math.Clamp(built, 0f, 1f);
            return true;
        }

        // Returns true when at least one rocket was finished by this step.
        public bool Advance(float seconds)
        {
            bool finished = false;
            for (int slot = 0; slot < progress.Length; slot++)
            {
                if (!(progress[slot] < 1f))
                    continue;
                progress[slot] = System.Math.Min(1f, progress[slot].Value + seconds / BuildSeconds);
                finished |= progress[slot] >= 1f;
            }
            return finished;
        }

        public bool TryTake(out int slot)
        {
            slot = Finished;
            if (slot < 0)
                return false;
            progress[slot] = null;
            return true;
        }
    }
}
