using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    // Hands out sun chairs, one per guest. Adding chairs never moves the ones already there.
    public sealed class SunChairs
    {
        static readonly float[] Places = { 0.685f, 0.87f, -0.685f, -0.87f, 0.5f, -0.5f, 1.055f, -1.055f };
        readonly HashSet<int> taken = new HashSet<int>();
        readonly int seaSide;

        public SunChairs(int seaSide, int count)
        {
            this.seaSide = seaSide;
            Count = count;
        }

        public static int Most => Places.Length;
        public int Count { get; set; }

        public float Place(int chair) => Places[chair] * seaSide;

        public bool TryTake(out int chair)
        {
            for (chair = 0; chair < Count; chair++)
                if (taken.Add(chair))
                    return true;
            return false;
        }

        public void Release(int chair) => taken.Remove(chair);
    }
}
