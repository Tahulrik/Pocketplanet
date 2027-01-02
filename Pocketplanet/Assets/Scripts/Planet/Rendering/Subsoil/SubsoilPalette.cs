using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>The earth's colors from the street down, for a bad, a middling and a good mood, and those of what grows in it.</summary>
    public static class SubsoilPalette
    {
        public const int RootKind = 0;

        static readonly Color32[] Doom =
        {
            new Color32(84, 66, 62, 255), new Color32(70, 54, 54, 255), new Color32(57, 43, 46, 255), new Color32(50, 32, 36, 255),
            new Color32(54, 27, 30, 255), new Color32(68, 26, 26, 255), new Color32(92, 28, 20, 255), new Color32(122, 34, 16, 255)
        };

        static readonly Color32[] Normal =
        {
            new Color32(117, 79, 59, 255), new Color32(95, 63, 53, 255), new Color32(75, 49, 47, 255), new Color32(61, 42, 45, 255),
            new Color32(48, 35, 43, 255), new Color32(37, 31, 43, 255), new Color32(37, 31, 43, 255), new Color32(37, 31, 43, 255)
        };

        static readonly Color32[] Hallowed =
        {
            new Color32(134, 90, 60, 255), new Color32(111, 73, 54, 255), new Color32(90, 58, 48, 255), new Color32(73, 49, 46, 255),
            new Color32(58, 41, 43, 255), new Color32(46, 35, 42, 255), new Color32(44, 34, 42, 255), new Color32(44, 34, 42, 255)
        };

        static readonly Color32[] Growth =
        {
            new Color32(112, 186, 84, 255), new Color32(255, 120, 178, 255), new Color32(98, 226, 240, 255),
            new Color32(255, 208, 92, 255), new Color32(184, 134, 255, 255), new Color32(104, 236, 164, 255)
        };

        public static int GemCount => Growth.Length - 1;

        /// <summary>One column for each layer of earth; the rows are doom, normal, hallowed and growth, as the shader reads them.</summary>
        public static Texture2D BuildTexture()
        {
            var rows = new[] { Doom, Normal, Hallowed, Growth };
            var texture = new Texture2D(SubsoilPattern.BandCount, rows.Length, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "SubsoilPalette"
            };
            for (int row = 0; row < rows.Length; row++)
                for (int column = 0; column < rows[row].Length; column++)
                    texture.SetPixel(column, row, rows[row][column]);
            texture.Apply(false, true);
            return texture;
        }
    }
}
