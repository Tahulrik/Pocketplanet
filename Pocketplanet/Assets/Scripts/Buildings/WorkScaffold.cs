using System.Collections.Generic;
using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal enum ScaffoldPurpose { Repair, Upgrade }

    internal sealed class WorkScaffold : MonoBehaviour, IWorkCover
    {
        const float Pixel = .01f;
        const float Overhang = .03f;
        const float BayWidth = .30f;
        const float DeckGap = .28f;

        static readonly Color Pole = new Color32(255, 214, 51, 255);
        static readonly Color PoleLight = new Color32(255, 240, 160, 255);
        static readonly Color PoleShade = new Color32(214, 142, 48, 255);
        static readonly Color Outline = new Color32(74, 48, 38, 255);
        static readonly Color Plank = new Color32(246, 214, 150, 255);
        static readonly Color PlankLight = new Color32(255, 240, 200, 255);
        static readonly Color Behind = new Color32(24, 50, 52, 255);
        static readonly Color[] Tarp =
        {
            Color.clear,
            new Color32(27, 82, 66, 255),
            new Color32(45, 122, 84, 255),
            new Color32(67, 160, 104, 255),
            new Color32(112, 198, 134, 255),
            new Color32(255, 245, 219, 255)
        };

        EffectMesh mesh;
        RowDepthStyle row;
        Rect frame;
        List<float> decks;
        ScaffoldPurpose purpose;
        Color drawnTint;

        public static WorkScaffold Raise(Building building, ScaffoldPurpose purpose)
        {
            var facade = building.Facade;
            var mesh = EffectMesh.Create(facade.transform, $"{purpose} scaffold", facade.sortingOrder + 2);
            mesh.gameObject.layer = facade.gameObject.layer;
            var bounds = facade.localBounds;
            mesh.transform.localPosition = bounds.min;
            var scaffold = mesh.gameObject.AddComponent<WorkScaffold>();
            scaffold.mesh = mesh;
            scaffold.purpose = purpose;
            scaffold.row = building.GetComponent<RowDepthStyle>();
            scaffold.Fit(FacadeMap.For(facade.sprite.name), bounds.size);
            return scaffold;
        }

        public void TakeDown()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        void Fit(FacadeMap map, Vector2 size)
        {
            frame = CoverOf(map, size);
            var sills = map == null
                ? Enumerable.Range(1, Mathf.Max(1, (int)(frame.height / DeckGap) - 1)).Select(i => i * DeckGap)
                : map.Windows.Select(window => window.yMin - Pixel);
            decks = new List<float>();
            foreach (float height in sills.OrderBy(height => height))
                if (height - decks.LastOrDefault() >= DeckGap && frame.yMax - height >= DeckGap / 2)
                    decks.Add(height);
            decks.Add(frame.yMax);
        }

        public static Rect CoverOf(FacadeMap map, Vector2 size)
        {
            var wall = map == null ? new Rect(0, 0, size.x, size.y * .9f) : CrackWall.BoundsOf(map, size);
            return Rect.MinMaxRect(wall.xMin - Overhang, 0, wall.xMax + Overhang, wall.yMax + Overhang);
        }

        void LateUpdate()
        {
            var tint = row == null ? Color.white : RowDepth.Tint(row.Row);
            if (tint == drawnTint)
                return;
            drawnTint = tint;
            Draw();
        }

        void Draw()
        {
            int bays = Mathf.Max(1, Mathf.RoundToInt(frame.width / BayWidth));
            float bay = (frame.width - 2 * Pixel) / bays;
            float left = frame.xMin + Pixel;
            Block(frame.center.x, frame.center.y, frame.width, frame.height, Behind);
            for (int i = 0; i <= bays; i++)
                Upright(left + i * bay);
            float floor = 0;
            for (int i = 0; i < decks.Count; i++)
            {
                Hang(Rect.MinMaxRect(frame.xMin + 3 * Pixel, floor, frame.xMax - 3 * Pixel, decks[i] - 2 * Pixel), i);
                floor = decks[i] + Pixel;
            }
            foreach (float deck in decks)
                Deck(deck);
            if (purpose == ScaffoldPurpose.Upgrade)
                Arrow(new Vector2(frame.center.x, frame.height * .55f));
            mesh.Present();
        }

        void Arrow(Vector2 middle)
        {
            ArrowShape(middle, Outline, 2);
            ArrowShape(middle, Pole, 0);
        }

        void ArrowShape(Vector2 middle, Color color, int border)
        {
            for (int row = 0; row < 7; row++)
                Block(middle.x, middle.y + (6 - row) * Pixel, (2 + 2 * row + border) * Pixel, (1 + border) * Pixel, color);
            Block(middle.x, middle.y - 4 * Pixel, (6 + border) * Pixel, (7 + border) * Pixel, color);
        }

        void Upright(float x)
        {
            float height = frame.height + 4 * Pixel;
            Block(x - Pixel / 2, height / 2, 2 * Pixel, height, Pole);
            Block(x - Pixel, height / 2, Pixel, height, PoleLight);
            Block(x + Pixel, height / 2, Pixel, height, Outline);
            for (float joint = 10 * Pixel; joint < height; joint += 13 * Pixel)
                Block(x - Pixel / 2, joint, 2 * Pixel, Pixel, PoleShade);
        }

        void Deck(float y)
        {
            Block(frame.center.x, y, frame.width + 2 * Pixel, 2 * Pixel, Plank);
            Block(frame.center.x, y + Pixel / 2, frame.width + 2 * Pixel, Pixel, PlankLight);
            Block(frame.center.x, y - 1.5f * Pixel, frame.width + 2 * Pixel, Pixel, Outline);
        }

        void Hang(Rect sheet, int seed)
        {
            int columns = Mathf.Max(1, Mathf.RoundToInt(sheet.width / Pixel));
            int rows = Mathf.Max(1, Mathf.RoundToInt(sheet.height / Pixel));
            float wide = sheet.width / columns;
            float high = sheet.height / rows;
            TarpPattern.Paint(columns, rows, seed, (x, y, height, tone) =>
                Block(sheet.xMin + (x + .5f) * wide, sheet.yMin + (y + height / 2f) * high, wide, height * high, Tarp[(int)tone]));
        }

        void Block(float x, float y, float width, float height, Color color) =>
            mesh.Block(new Vector2(x, y), width, height, color * drawnTint);
    }
}
