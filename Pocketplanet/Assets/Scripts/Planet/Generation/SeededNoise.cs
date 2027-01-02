namespace PocketPlanet.Planet
{
    // Neighbouring samples mostly fall in the same lattice cell, so each octave remembers its last one.
    // Use one instance per pattern: samples that jump around lose that benefit.
    public class SeededNoise
    {
        struct Cell
        {
            public bool Filled;
            public int X, Y;
            public float A, B, C, D;
        }

        const int MaxOctaves = 8;
        readonly uint seed;
        readonly Cell[] cells = new Cell[MaxOctaves];

        public SeededNoise(int seed)
        {
            this.seed = unchecked((uint)seed * 0x9E3779B1u);
        }

        public float Value(float x, float y) => Value(x, y, ref cells[0]);

        float Value(float x, float y, ref Cell cell)
        {
            var x0 = (int)x;
            if (x0 > x) x0--;
            var y0 = (int)y;
            if (y0 > y) y0--;
            var sx = Smooth(x - x0);
            var sy = Smooth(y - y0);
            if (!cell.Filled || cell.X != x0 || cell.Y != y0)
                Fill(ref cell, x0, y0);
            var bottom = cell.A + (cell.B - cell.A) * sx;
            var top = cell.C + (cell.D - cell.C) * sx;
            return bottom + (top - bottom) * sy;
        }

        void Fill(ref Cell cell, int x, int y)
        {
            cell.Filled = true;
            cell.X = x;
            cell.Y = y;
            cell.A = Hash(x, y);
            cell.B = Hash(x + 1, y);
            cell.C = Hash(x, y + 1);
            cell.D = Hash(x + 1, y + 1);
        }

        public float Fractal(float x, float y, int octaves)
        {
            float sum = 0f, amplitude = 1f, frequency = 1f, total = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += Value(x * frequency + i * 31.7f, y * frequency + i * 17.3f, ref cells[i]) * amplitude;
                total += amplitude;
                amplitude *= 0.5f;
                frequency *= 2f;
            }
            return sum / total;
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);

        float Hash(int x, int y)
        {
            unchecked
            {
                var h = (seed ^ (uint)x) * 0x85EBCA6Bu;
                h = (h ^ (uint)y) * 0xC2B2AE35u;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }
    }
}
