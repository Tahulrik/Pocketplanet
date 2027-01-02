using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // A cable loop with fixed places for chairs, half of it going up and half coming down.
    // Adding chairs fills empty places, so people already riding keep theirs.
    // One place passes the bottom per interval, and each chair that passes takes one rider.
    public sealed class ChairLift
    {
        public const int Places = 8;
        const float PassTolerance = 0.001f;
        static readonly int[] FillOrder = { 0, 4, 2, 6, 1, 5, 3, 7 };

        readonly float length;
        readonly float speed;
        readonly HashSet<int> booked = new HashSet<int>();
        float clock;

        public ChairLift(float length, float speed, int chairs)
        {
            this.length = length;
            this.speed = speed;
            Chairs = chairs;
        }

        public int Chairs { get; set; }
        public float Rotation => 2f * length / speed;
        public float Interval => Rotation / Places;

        public void Advance(float seconds) => clock += seconds;

        public (float Share, bool Up) Chair(int index)
        {
            var travelled = Mathf.Repeat(clock * speed + FillOrder[index] * 2f * length / Places, 2f * length);
            return travelled <= length ? (travelled / length, true) : (2f - travelled / length, false);
        }

        // The wait is how long to stay put before walking to the lift, so that a free chair arrives at the same moment.
        public bool TryBook(float walkSeconds, float patience, out float wait, out int pass)
        {
            var earliest = clock + walkSeconds;
            pass = Mathf.CeilToInt(earliest / Interval - PassTolerance);
            while (booked.Contains(pass) || !HasChair(pass))
                pass++;
            wait = Mathf.Max(0f, pass * Interval - earliest);
            if (wait > patience)
                return false;
            return booked.Add(pass);
        }

        public void Release(int pass) => booked.Remove(pass);

        bool HasChair(int pass)
        {
            var place = (Places - pass % Places) % Places;
            for (int i = 0; i < Chairs; i++)
                if (FillOrder[i] == place)
                    return true;
            return false;
        }
    }
}
