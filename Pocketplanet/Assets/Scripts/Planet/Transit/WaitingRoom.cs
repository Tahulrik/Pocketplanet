using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    /// <summary>
    /// The places inside for people waiting to leave, and the line outside when it is full. Whoever came first goes in
    /// first, so a party of two isn't overtaken for good by people on their own.
    /// </summary>
    public class WaitingRoom
    {
        const float Patience = 1f;

        sealed class Entry
        {
            public object Party;
            public float LastSeen;
        }

        readonly List<Entry> outside = new List<Entry>();

        public WaitingRoom(int places) => Places = places;

        public int Places { get; set; }
        public int Taken { get; private set; }
        public bool IsFull => Taken >= Places;

        public bool HasRoom(int size) => Taken + size <= Places;

        /// <summary>Whether this party may go in now, which it may not while others were in line before it.</summary>
        public bool Admits(object party, int size, float now)
        {
            outside.RemoveAll(entry => now - entry.LastSeen > Patience);
            return HasRoom(size) && (outside.Count == 0 || outside[0].Party == party);
        }

        /// <summary>Keeps a place in the line outside for as long as the party keeps asking.</summary>
        public void LineUp(object party, float now)
        {
            foreach (var entry in outside)
                if (entry.Party == party)
                {
                    entry.LastSeen = now;
                    return;
                }
            outside.Add(new Entry { Party = party, LastSeen = now });
        }

        public void StepOut(object party) => outside.RemoveAll(entry => entry.Party == party);

        public void Enter(int size) => Taken += size;

        public void Leave(int size) => Taken = System.Math.Max(0, Taken - size);
    }
}
