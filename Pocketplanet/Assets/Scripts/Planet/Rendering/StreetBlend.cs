using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>How one thing, from 0 to 1, shows at every sample of the rim: like the buildings that stand near it.</summary>
    public static class StreetBlend
    {
        const float Reach = 2.5f;
        const float EmptyStreet = .15f;
        public const byte Ordinary = 128;

        public static byte[] Spread(IEnumerable<(float Arc, float Value, float Weight)> places, int samples, float circumference)
        {
            var total = new float[samples];
            var weights = new float[samples];
            float spacing = circumference / samples;
            int reach = Mathf.Min(Mathf.CeilToInt(Reach / spacing), samples / 2 - 1);
            foreach (var (arc, value, importance) in places)
            {
                int center = Mathf.FloorToInt(arc / spacing);
                for (int step = -reach; step <= reach; step++)
                {
                    int index = Turn(center + step, samples);
                    float weight = importance * (1 - Mathf.Abs(step) / (reach + 1f));
                    total[index] += weight * value;
                    weights[index] += weight;
                }
            }
            return Array.ConvertAll(Blend(total, weights), share => (byte)Mathf.RoundToInt(share * 255));
        }

        /// <summary>A bridge has no neighbours of its own, so it goes from the look of one shore to that of the other.</summary>
        public static void Bridge(byte[] street, ArcRange sea)
        {
            float spacing = sea.Circumference / street.Length;
            int first = Mathf.FloorToInt(sea.Start / spacing);
            int count = Mathf.FloorToInt((sea.Start + sea.Length) / spacing) - first + 1;
            float from = street[Turn(first - 1, street.Length)];
            float to = street[Turn(first + count, street.Length)];
            for (int step = 0; step < count; step++)
                street[Turn(first + step, street.Length)] = (byte)Mathf.RoundToInt(Mathf.Lerp(from, to, (step + 1f) / (count + 1)));
        }

        /// <summary>Whether any place looks clearly different from before.</summary>
        public static bool Differs(byte[] street, byte[] before, int tolerance)
        {
            for (int i = 0; i < street.Length; i++)
                if (Mathf.Abs(street[i] - before[i]) > tolerance)
                    return true;
            return false;
        }

        static float[] Blend(float[] total, float[] weights)
        {
            var blended = new float[total.Length];
            for (int i = 0; i < blended.Length; i++)
                blended[i] = (total[i] + EmptyStreet * Ordinary / 255f) / (weights[i] + EmptyStreet);
            return blended;
        }

        static int Turn(int index, int samples) => (index % samples + samples) % samples;
    }
}
