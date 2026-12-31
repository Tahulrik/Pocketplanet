using System;
using UnityEngine;

namespace Buildings
{
    internal enum TarpTone { Gap, Deep, Dark, Base, Light, Eyelet }

    // Hanging tarp in whole pixels: tied up at eyelets, sagging between them, with creases running down from each one.
    // The construction site sheets are drawn with the same rules.
    internal static class TarpPattern
    {
        const float EyeletSpacing = 18f;

        // Reports every column as vertical runs of one tone: column, lowest row, rows, tone.
        public static void Paint(int width, int height, int seed, Action<int, int, int, TarpTone> run)
        {
            for (int x = 0; x < width; x++)
            {
                int start = 0;
                for (int depth = 1; depth <= height; depth++)
                {
                    var tone = ToneAt(x, start, width, height, seed);
                    if (depth < height && ToneAt(x, depth, width, height, seed) == tone)
                        continue;
                    if (tone != TarpTone.Gap)
                        run(x, height - depth, depth - start, tone);
                    start = depth;
                }
            }
        }

        static TarpTone ToneAt(int x, int depth, int width, int height, int seed)
        {
            float span = width / (float)Mathf.Max(1, Mathf.RoundToInt(width / EyeletSpacing));
            float at = (x + .5f) / span;
            int bay = (int)at;
            float along = at - bay;
            float sag = 4 * along * (1 - along);
            int top = (int)(3.6f * sag + .2f);
            int hem = height - 1 - (int)(1.5f + 1.5f * Mathf.Sin(x * .3f + seed * 2.1f));
            if (depth < top || depth > hem)
                return TarpTone.Gap;
            int eyelet = (int)(at + .5f);
            float aside = x + .5f - eyelet * span;
            if ((depth == 1 || depth == 2) && Mathf.Abs(aside) <= 1)
                return TarpTone.Eyelet;
            if (depth == top)
                return TarpTone.Light;
            if (depth == hem)
                return TarpTone.Deep;
            if (depth == hem - 1)
                return TarpTone.Dark;
            return Hanging(aside, depth, height, eyelet, seed)
                ?? Rising(x, hem - depth, height, bay, span, seed)
                ?? Slung(along, sag, depth, bay, seed)
                ?? TarpTone.Base;
        }

        static TarpTone? Hanging(float aside, int depth, int height, int eyelet, int seed)
        {
            float sway = 1.6f * Mathf.Sin(depth * .13f + eyelet * 2 + seed);
            return Crease(aside - sway, depth - 3, height * ((eyelet + seed) % 2 == 1 ? .85f : .55f));
        }

        static TarpTone? Rising(int x, int rise, int height, int bay, float span, int seed)
        {
            float middle = (bay + .5f + .16f * Mathf.Sin(bay * 3 + seed * 2)) * span;
            float sway = 1.2f * Mathf.Sin((height - rise) * .15f + bay);
            return Crease(x + .5f - middle + sway, rise, height * ((bay + seed) % 2 == 1 ? .5f : .3f));
        }

        static TarpTone? Slung(float along, float sag, int depth, int bay, int seed)
        {
            if (along <= .16f || along >= .84f)
                return null;
            int line = (int)(3 + 6 * sag + (bay + seed) % 2);
            return depth == line ? TarpTone.Dark : depth == line + 1 ? TarpTone.Light : null;
        }

        // Narrows as it runs out, with its shadow on the left and light on the right.
        static TarpTone? Crease(float aside, float distance, float length)
        {
            if (distance < 0 || distance >= length)
                return null;
            float half = .7f + 2.2f * (1 - distance / length);
            if (aside < -half || aside >= half)
                return null;
            if (aside >= 0)
                return TarpTone.Light;
            return aside >= -1 && distance < length * .45f ? TarpTone.Deep : TarpTone.Dark;
        }
    }
}
