using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    // Hands out seats outdoors, one per guest. Adding seats never moves the ones already there.
    public sealed class OutdoorSeats
    {
        public static readonly IReadOnlyList<float> SunChairs = new[] { 0.685f, 0.87f, -0.685f, -0.87f, 0.5f, -0.5f, 1.055f, -1.055f };
        // In pairs around the two campfires, the closest first.
        public static readonly IReadOnlyList<float> CampLogs = new[] { 0.68f, 0.88f, -0.68f, -0.88f, 0.57f, -0.57f, 0.99f, -0.99f };
        public const float Campfire = 0.78f;

        readonly HashSet<int> taken = new HashSet<int>();
        readonly IReadOnlyList<float> places;
        readonly int side;

        public OutdoorSeats(IReadOnlyList<float> places, int side, int count)
        {
            this.places = places;
            this.side = side;
            Count = count;
        }

        public int Most => places.Count;
        public int Count { get; set; }

        public float Place(int seat) => places[seat] * side;

        public bool TryTake(out int seat)
        {
            for (seat = 0; seat < Count; seat++)
                if (taken.Add(seat))
                    return true;
            return false;
        }

        public void Release(int seat) => taken.Remove(seat);
    }
}
