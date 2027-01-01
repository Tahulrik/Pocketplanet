using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>
    /// Where lava shows on a mountain sprite, one cell for each drawn block. Row 0 is the top.
    /// Lava and Opening say how early they show: 0 never, 1 as soon as the eruption begins.
    /// </summary>
    public sealed class VolcanoLava
    {
        public const int Columns = 40;
        public const int Rows = 22;
        public const int CraterDepth = 2;
        const int CraterLeft = 16;
        const int CraterRight = 23;
        const float CraterEarliness = 0.98f;
        const float LastEarliness = 0.12f;
        const float SideStep = 0.55f;
        const int WideRows = 9;

        readonly float[,] lava = new float[Columns, Rows];
        readonly float[,] opening = new float[Columns, Rows];
        readonly System.Random random;

        VolcanoLava(int seed)
        {
            random = new System.Random(seed);
        }

        public static float CraterShare => (CraterRight - CraterLeft + 1f) / Columns;

        public static VolcanoLava Generate(int seed)
        {
            var volcano = new VolcanoLava(seed);
            volcano.DigCrater();
            volcano.Pour(CraterLeft + 1, -1);
            volcano.Pour((CraterLeft + CraterRight) / 2 + volcano.random.Next(-1, 2), 0);
            volcano.Pour(CraterRight - 2, 1);
            return volcano;
        }

        public float LavaAt(int column, int row) => lava[column, row];

        public float OpeningAt(int column, int row) => opening[column, row];

        public Texture2D BuildTexture()
        {
            var texture = new Texture2D(Columns, Rows, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "VolcanoLava"
            };
            for (int row = 0; row < Rows; row++)
                for (int column = 0; column < Columns; column++)
                    texture.SetPixel(column, Rows - 1 - row, new Color(lava[column, row], opening[column, row], 0f, 1f));
            texture.Apply(false, true);
            return texture;
        }

        void DigCrater()
        {
            for (int row = 0; row < CraterDepth; row++)
                for (int column = CraterLeft + row; column <= CraterRight - row; column++)
                    opening[column, row] = CraterEarliness;
            for (int column = CraterLeft + 1; column < CraterRight; column++)
                lava[column, CraterDepth] = CraterEarliness;
        }

        void Pour(int column, int side)
        {
            int end = random.Next(Rows - 5, Rows);
            for (int row = CraterDepth; row <= end; row++)
            {
                float earliness = Mathf.Lerp(CraterEarliness, LastEarliness, (row - CraterDepth) / (Rows - 1f - CraterDepth));
                Fill(column, row, earliness);
                if (row < WideRows)
                    Fill(column + 1, row, earliness);
                if (row > CraterDepth && random.NextDouble() < SideStep)
                {
                    column += side != 0 ? side : random.Next(-1, 2);
                    Fill(column, row, earliness);
                }
            }
        }

        void Fill(int column, int row, float earliness)
        {
            if (column >= 0 && column < Columns)
                lava[column, row] = Mathf.Max(lava[column, row], earliness);
        }
    }
}
