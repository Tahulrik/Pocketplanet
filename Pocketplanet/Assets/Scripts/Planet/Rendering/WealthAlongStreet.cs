using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>How wealthy the street looks at every sample of the rim: like the buildings that stand near it.</summary>
    public static class WealthAlongStreet
    {
        const float Reach = 2.5f;
        const float EmptyStreet = .15f;
        public const byte Ordinary = 128;

        /// <summary>The wealth of a place is given from 0 to 1.</summary>
        public static byte[] Spread(IEnumerable<(float Arc, float Wealth)> places, int samples, float circumference)
        {
            var total = new float[samples];
            var weights = new float[samples];
            float spacing = circumference / samples;
            int reach = Mathf.Min(Mathf.CeilToInt(Reach / spacing), samples / 2 - 1);
            foreach (var (arc, wealth) in places)
            {
                int center = Mathf.FloorToInt(arc / spacing);
                for (int step = -reach; step <= reach; step++)
                {
                    int index = ((center + step) % samples + samples) % samples;
                    float weight = 1 - Mathf.Abs(step) / (reach + 1f);
                    total[index] += weight * wealth;
                    weights[index] += weight;
                }
            }
            return Array.ConvertAll(Blend(total, weights), share => (byte)Mathf.RoundToInt(share * 255));
        }

        static float[] Blend(float[] total, float[] weights)
        {
            var blended = new float[total.Length];
            for (int i = 0; i < blended.Length; i++)
                blended[i] = (total[i] + EmptyStreet * Ordinary / 255f) / (weights[i] + EmptyStreet);
            return blended;
        }
    }
}
