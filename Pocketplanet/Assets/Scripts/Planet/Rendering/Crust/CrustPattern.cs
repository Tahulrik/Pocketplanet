using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>What an unhappy planet's face breaks into: scorched plates, streams between them and pools of lava.</summary>
    public sealed class CrustPattern
    {
        const float PlateSize = 1.5f;
        const float SlabSize = 0.42f;
        const float FloeSize = 0.7f;
        const float QuietSeams = 0.3f;
        const float EarliestStream = 0.74f;
        const float LatestStream = 0.22f;
        const float StreamFalloff = 3.4f;
        const float SlabSeam = 0.1f;
        const float Warp = 0.5f;

        readonly CrustTexel[] texels;
        readonly float planetRadius;
        readonly SeededNoise warpX;
        readonly SeededNoise warpY;
        readonly SeededNoise scorch;
        readonly CrustPlates plates;
        readonly CrustPlates slabs;
        readonly CrustPlates floes;

        CrustPattern(int size, float planetRadius, int seed)
        {
            Size = size;
            this.planetRadius = planetRadius;
            texels = new CrustTexel[size * size];
            warpX = new SeededNoise(seed);
            warpY = new SeededNoise(seed + 1);
            scorch = new SeededNoise(seed + 2);
            plates = new CrustPlates(seed + 3, PlateSize);
            slabs = new CrustPlates(seed + 4, SlabSize);
            floes = new CrustPlates(seed + 5, FloeSize);
        }

        public int Size { get; }
        public IReadOnlyList<LavaPool> Pools { get; private set; }

        public CrustTexel this[int x, int y] => texels[y * Size + x];

        public static CrustPattern Generate(int size, float planetRadius, Func<Vector2, CrustGround> groundAt, int seed)
        {
            var pattern = new CrustPattern(size, planetRadius, seed) { Pools = LavaPool.Scatter(planetRadius, groundAt, seed) };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    var position = pattern.PositionOf(x, y);
                    if (position.sqrMagnitude <= planetRadius * planetRadius)
                        pattern.texels[y * size + x] = pattern.TexelAt(position, groundAt(position));
                }
            return pattern;
        }

        public Color32[] Pack() => Array.ConvertAll(texels, texel => texel.Pack());

        Vector2 PositionOf(int x, int y) => (new Vector2(x + 0.5f, y + 0.5f) / Size * 2f - Vector2.one) * planetRadius;

        CrustTexel TexelAt(Vector2 position, CrustGround ground)
        {
            var bent = position + Warp * new Vector2(
                warpX.Fractal(position.x * 1.3f, position.y * 1.3f, 3) - 0.5f,
                warpY.Fractal(position.x * 1.3f, position.y * 1.3f, 3) - 0.5f);
            return ground == CrustGround.Land ? Land(position, bent) : ground == CrustGround.Sea ? Sea(bent) : default;
        }

        CrustTexel Land(Vector2 position, Vector2 bent)
        {
            float lava = Mathf.Max(StreamAt(bent), PoolAt(bent));
            var slab = slabs.At(bent);
            return new CrustTexel
            {
                Ground = CrustGround.Land,
                Lava = lava,
                Scorch = 0.25f + 0.5f * scorch.Fractal(position.x * 0.9f, position.y * 0.9f, 4) + 0.4f * lava,
                Tone = slab.Seam < SlabSeam ? 0f : 0.3f + 0.7f * slab.PlateShare
            };
        }

        float StreamAt(Vector2 position)
        {
            var spot = plates.At(position);
            if (spot.SeamShare < QuietSeams)
                return 0f;
            float earliness = Mathf.Lerp(LatestStream, EarliestStream, Mathf.InverseLerp(QuietSeams, 1f, spot.SeamShare));
            return Mathf.Max(0f, earliness - spot.Seam * StreamFalloff);
        }

        float PoolAt(Vector2 position)
        {
            float lava = 0f;
            foreach (var pool in Pools)
                lava = Mathf.Max(lava, pool.LavaAt(position));
            return lava;
        }

        // The whole sea turns to lava, so here the number says how far from the middle of a floating crust this is.
        CrustTexel Sea(Vector2 position)
        {
            var floe = floes.At(position);
            return new CrustTexel { Ground = CrustGround.Sea, Lava = 1f - Mathf.Clamp01(floe.Seam * 1.6f), Scorch = 1f, Tone = floe.PlateShare };
        }
    }
}
