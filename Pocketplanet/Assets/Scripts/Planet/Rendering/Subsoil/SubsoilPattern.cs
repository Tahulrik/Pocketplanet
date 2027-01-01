using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>The ground below the street as a disc of texels: layers of earth with cracks and crystals hidden in them.</summary>
    public sealed class SubsoilPattern
    {
        public const int PlanetSize = 768;
        const int PlanetSeed = 32;
        static readonly int[] BandDepths = { 5, 12, 29, 55, 89, 125, 170 };

        readonly SubsoilTexel[] texels;

        SubsoilPattern(int size)
        {
            Size = size;
            texels = new SubsoilTexel[size * size];
        }

        public static int BandCount => BandDepths.Length + 1;

        public int Size { get; }
        public float Radius => Size / 2f;

        /// <summary>The ground of the planet in the game, the same every time.</summary>
        public static SubsoilPattern OfPlanet() => Generate(PlanetSize, PlanetSeed);

        public static SubsoilPattern Generate(int size, int seed)
        {
            var pattern = new SubsoilPattern(size);
            var random = new System.Random(seed);
            pattern.LayEarth(random);
            new SubsoilCracks(pattern, random).Carve();
            new SubsoilCrystals(pattern, random).Plant();
            return pattern;
        }

        public SubsoilTexel this[int x, int y] => texels[y * Size + x];

        public float DepthAt(float x, float y) => Radius - new Vector2(x - Radius, y - Radius).magnitude;

        public Color32[] Pack()
        {
            var pixels = new Color32[texels.Length];
            for (int i = 0; i < texels.Length; i++)
                pixels[i] = texels[i].Pack();
            return pixels;
        }

        internal void Crack(int x, int y, float lava)
        {
            if (!IsGround(x, y))
                return;
            ref var texel = ref texels[y * Size + x];
            texel.Lava = Mathf.Max(texel.Lava, lava);
        }

        internal void Grow(int x, int y, float crystal, int kind)
        {
            if (!IsGround(x, y))
                return;
            ref var texel = ref texels[y * Size + x];
            if (crystal <= texel.Crystal)
                return;
            texel.Crystal = crystal;
            texel.Kind = kind;
        }

        bool IsGround(int x, int y) => x >= 0 && y >= 0 && x < Size && y < Size && texels[y * Size + x].IsGround;

        void LayEarth(System.Random random)
        {
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float depth = DepthAt(x, y);
                    if (depth >= 0f)
                        texels[y * Size + x] = new SubsoilTexel { IsGround = true, Band = BandAt(depth), Grain = NextGrain(random) };
                }
        }

        static int NextGrain(System.Random random)
        {
            int roll = random.Next(16);
            return roll == 0 ? 13 : roll == 1 ? -11 : 0;
        }

        static int BandAt(float depth)
        {
            int band = 0;
            while (band < BandDepths.Length && depth >= BandDepths[band])
                band++;
            return band;
        }
    }
}
