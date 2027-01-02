using UnityEngine;

namespace Buildings
{
    // Which bays of a scaffold hang at each stage. Storeys fill from the ground up, in turn from the left and the right.
    internal readonly struct ScaffoldPlan
    {
        const int FewestSteps = 3;

        public readonly int Bays;
        public readonly int Storeys;

        public ScaffoldPlan(int bays, int storeys)
        {
            Bays = bays;
            Storeys = storeys;
        }

        public int LastStage => Mathf.Min(Bays * Storeys, Mathf.Max(FewestSteps, Storeys));

        /// <summary>The first hung bay of a storey and the bay after the last one. Equal when nothing hangs there.</summary>
        public (int From, int To) Hung(int storey, int stage)
        {
            int all = Mathf.CeilToInt(Bays * Storeys * stage / (float)LastStage);
            int here = Mathf.Clamp(all - storey * Bays, 0, Bays);
            return storey % 2 == 0 ? (0, here) : (Bays - here, Bays);
        }

        /// <summary>How many storeys the tarps next to a pole reach.</summary>
        public int StoreysAt(int pole, int stage)
        {
            int reached = 0;
            for (int storey = 0; storey < Storeys; storey++)
            {
                var (from, to) = Hung(storey, stage);
                if (from < to && pole >= from && pole <= to)
                    reached = storey + 1;
            }
            return reached;
        }

        /// <summary>How far a pole sticks out above the tarps next to it, in pixels.</summary>
        public static int StubOf(int pole, int stage) => 10 + (pole * 7 + stage * 5) % 12;
    }
}
