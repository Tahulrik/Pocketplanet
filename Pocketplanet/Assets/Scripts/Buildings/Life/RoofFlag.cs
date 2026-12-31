using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // A pole with a flag cut into columns that ripple in whole pixels, matching the blocky artwork.
    internal sealed class RoofFlag : RooftopPiece
    {
        const float Pixel = 0.01f;
        const float PoleHeight = 0.34f;
        const float Sunk = 0.1f;
        const float FlagHeight = 0.12f;
        const float ColumnWidth = 3 * Pixel;
        const int Columns = 7;
        const float RippleSpeed = 6f;
        const float RippleStep = 0.9f;

        static readonly Color Pole = new Color32(42, 50, 78, 255);
        static readonly Color Knob = new Color32(255, 214, 110, 255);

        readonly Transform[] columns = new Transform[Columns];
        float arc;

        protected override void Assemble(SpriteRenderer facade)
        {
            Block("Pole", new Vector2(0f, (PoleHeight - Sunk) / 2f), new Vector2(2 * Pixel, PoleHeight + Sunk), Pole);
            Block("Knob", new Vector2(0f, PoleHeight), new Vector2(4 * Pixel, 2 * Pixel), Knob);
            var host = PlanetHost.Active;
            if (host != null)
                arc = host.Planet.Frame.ToCoord(Owner.transform.position).Arc;
        }

        public void Paint(Color color)
        {
            for (int i = 0; i < Columns; i++)
            {
                var shade = i % 4 < 2 ? color : Color.Lerp(color, Color.black, 0.14f);
                shade.a = 1f;
                columns[i] = Block("Flag", new Vector2(ColumnX(i), 0f), new Vector2(ColumnWidth, FlagHeight), shade).transform;
            }
            Animate();
        }

        protected override void Animate()
        {
            var gust = Wind.Gust(arc, Time.time);
            var slack = (1f - gust) * 1.2f * Pixel;
            var top = PoleHeight - 3 * Pixel - FlagHeight / 2f;
            for (int i = 0; i < Columns; i++)
            {
                var reach = (i + 1f) / Columns;
                var ripple = Mathf.Sin(Time.time * RippleSpeed - i * RippleStep) * 2.4f * Pixel * reach;
                var drop = Mathf.Round((ripple - slack * i) / Pixel) * Pixel;
                columns[i].localPosition = new Vector3(ColumnX(i), top + drop, 0f);
            }
        }

        static float ColumnX(int index) => Pixel + (index + 0.5f) * ColumnWidth;
    }
}
