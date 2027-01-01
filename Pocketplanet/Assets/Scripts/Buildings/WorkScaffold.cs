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
        const float RoofWorksShare = .85f;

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
        ScaffoldPlan plan;
        CoverStages stages;
        int drawnStage = -1;
        Color drawnTint;

        public static WorkScaffold Raise(Building building, ScaffoldPurpose purpose) =>
            Raise(building, purpose, building.Facade.sprite);

        /// <summary>As big as the given picture, for a building that is about to get it.</summary>
        public static WorkScaffold Raise(Building building, ScaffoldPurpose purpose, Sprite picture) =>
            Raise(building.Facade, building.transform, purpose, picture);

        /// <summary>In front of any picture, also where the building itself is yet to come.</summary>
        public static WorkScaffold Raise(SpriteRenderer facade, Transform ground, ScaffoldPurpose purpose, Sprite picture)
        {
            var mesh = EffectMesh.Create(facade.transform, $"{purpose} scaffold", facade.sortingOrder + 3);
            mesh.gameObject.layer = facade.gameObject.layer;
            var bounds = picture.bounds;
            mesh.transform.localPosition = bounds.min;
            var scaffold = mesh.gameObject.AddComponent<WorkScaffold>();
            scaffold.mesh = mesh;
            scaffold.row = ground.GetComponent<RowDepthStyle>();
            scaffold.Fit(FacadeMap.For(picture.name), bounds.size);
            // The finished work may change the picture. The scaffold keeps its own size until it is down.
            mesh.transform.SetParent(ground, true);
            return scaffold;
        }

        public void CatchUp(float seconds) => stages.CatchUp(seconds);

        public void TakeDown(bool completed)
        {
            stages.ComeDown();
            if (!completed)
                Remove();
        }

        void Remove()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        void Fit(FacadeMap map, Vector2 size)
        {
            frame = CoverOf(map, size);
            var sills = map == null || map.HasRoofWorks
                ? Enumerable.Range(1, Mathf.Max(1, (int)(frame.height / DeckGap) - 1)).Select(i => i * DeckGap)
                : map.Windows.Select(window => window.yMin - Pixel);
            decks = new List<float>();
            foreach (float height in sills.OrderBy(height => height))
                if (height - decks.LastOrDefault() >= DeckGap && frame.yMax - height >= DeckGap / 2)
                    decks.Add(height);
            decks.Add(frame.yMax);
            plan = new ScaffoldPlan(Mathf.Max(1, Mathf.RoundToInt(frame.width / BayWidth)), decks.Count);
            stages = new CoverStages(plan.LastStage);
        }

        public static Rect CoverOf(FacadeMap map, Vector2 size)
        {
            var wall = map == null ? new Rect(0, 0, size.x, size.y * .9f) : CrackWall.BoundsOf(map, size);
            float top = map is { HasRoofWorks: true } ? size.y * RoofWorksShare : wall.yMax;
            return Rect.MinMaxRect(wall.xMin - Overhang, 0, wall.xMax + Overhang, top + Overhang);
        }

        void LateUpdate()
        {
            stages.Advance(Time.deltaTime);
            if (stages.IsGone)
            {
                Remove();
                return;
            }
            var tint = row == null ? Color.white : RowDepth.Tint(row.Row);
            if (tint == drawnTint && stages.Current == drawnStage)
                return;
            drawnTint = tint;
            drawnStage = stages.Current;
            Draw();
        }

        void Draw()
        {
            for (int storey = 0; storey < plan.Storeys; storey++)
                if (Hung(storey, out var sheet))
                    Block(sheet.center.x, sheet.center.y, sheet.width, sheet.height, Behind);
            for (int pole = 0; pole <= plan.Bays; pole++)
                Upright(PoleAt(pole), PoleHeight(pole));
            for (int storey = 0; storey < plan.Storeys; storey++)
                if (Hung(storey, out var sheet))
                    Hang(sheet, storey);
            for (int storey = 0; storey < plan.Storeys; storey++)
                if (Hung(storey, out var sheet))
                    Deck(sheet, decks[storey]);
            mesh.Present();
        }

        bool Hung(int storey, out Rect sheet)
        {
            var (from, to) = plan.Hung(storey, drawnStage);
            float floor = storey == 0 ? 0 : decks[storey - 1];
            sheet = Rect.MinMaxRect(PoleAt(from), floor, PoleAt(to), decks[storey]);
            return from < to;
        }

        float PoleAt(int pole) => frame.xMin + Pixel + pole * (frame.width - 2 * Pixel) / plan.Bays;

        float PoleHeight(int pole)
        {
            int storeys = plan.StoreysAt(pole, drawnStage);
            float full = frame.height + 4 * Pixel;
            float reached = storeys == 0 ? 0 : decks[storeys - 1];
            return storeys == plan.Storeys ? full : Mathf.Min(full, reached + ScaffoldPlan.StubOf(pole, drawnStage) * Pixel);
        }

        void Upright(float x, float height)
        {
            Block(x - Pixel / 2, height / 2, 2 * Pixel, height, Pole);
            Block(x - Pixel, height / 2, Pixel, height, PoleLight);
            Block(x + Pixel, height / 2, Pixel, height, Outline);
            for (float joint = 10 * Pixel; joint < height; joint += 13 * Pixel)
                Block(x - Pixel / 2, joint, 2 * Pixel, Pixel, PoleShade);
        }

        void Deck(Rect sheet, float y)
        {
            float width = sheet.width + 4 * Pixel;
            Block(sheet.center.x, y, width, 2 * Pixel, Plank);
            Block(sheet.center.x, y + Pixel / 2, width, Pixel, PlankLight);
            Block(sheet.center.x, y - 1.5f * Pixel, width, Pixel, Outline);
        }

        void Hang(Rect storey, int seed)
        {
            var sheet = Rect.MinMaxRect(storey.xMin + 2 * Pixel, storey.yMin + Pixel, storey.xMax - 2 * Pixel, storey.yMax - 2 * Pixel);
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
