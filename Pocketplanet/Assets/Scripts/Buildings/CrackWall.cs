using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Buildings
{
    internal sealed class CrackWall
    {
        const float Cell = .01f;
        const float Ground = .03f;
        const float SideMargin = .05f;
        const float TopMargin = .03f;

        readonly bool[,] solid;

        public float Area { get; }
        public int Height => solid.GetLength(1);

        public CrackWall(FacadeMap map, Vector2 size)
        {
            var openings = map.Windows.Append(map.Door).ToList();
            var bounds = BoundsOf(map, size);
            Area = bounds.width * bounds.height;
            solid = new bool[Mathf.FloorToInt(bounds.xMax / Cell), Mathf.FloorToInt(bounds.yMax / Cell)];
            foreach (var cell in Touching(bounds))
                solid[cell.x, cell.y] = bounds.Contains(AreaOf(cell).min);
            foreach (var opening in openings)
                foreach (var cell in Touching(opening))
                    if (AreaOf(cell).Overlaps(opening))
                        solid[cell.x, cell.y] = false;
        }

        // Signs and roofs start above the highest window.
        public static Rect BoundsOf(FacadeMap map, Vector2 size)
        {
            var openings = map.Windows.Append(map.Door).ToList();
            return Rect.MinMaxRect(
                Mathf.Max(Cell, openings.Min(o => o.xMin) - SideMargin),
                Ground,
                Mathf.Min(size.x - Cell, openings.Max(o => o.xMax) + SideMargin),
                Mathf.Min(size.y - Cell, openings.Max(o => o.yMax) + TopMargin));
        }

        public static Rect AreaOf(Vector2Int cell) => new(cell.x * Cell, cell.y * Cell, Cell, Cell);

        public bool Contains(Vector2Int cell) =>
            cell.x >= 0 && cell.y >= 0 && cell.x < solid.GetLength(0) && cell.y < Height && solid[cell.x, cell.y];

        public int SpaceAround(Vector2Int cell)
        {
            int space = 0;
            for (int y = -4; y <= 4; y++)
                for (int x = -4; x <= 4; x++)
                    if (Contains(cell + new Vector2Int(x, y)))
                        space++;
            return space;
        }

        public IEnumerable<Vector2Int> Edges(int fromRow, int toRow)
        {
            for (int y = fromRow; y < toRow; y++)
                for (int x = 0; x < solid.GetLength(0); x++)
                {
                    var cell = new Vector2Int(x, y);
                    if (Contains(cell) && Contains(cell + Vector2Int.left) != Contains(cell + Vector2Int.right))
                        yield return cell;
                }
        }

        IEnumerable<Vector2Int> Touching(Rect area)
        {
            int right = Mathf.Min(solid.GetLength(0), Mathf.CeilToInt(area.xMax / Cell) + 1);
            int top = Mathf.Min(Height, Mathf.CeilToInt(area.yMax / Cell) + 1);
            for (int y = Mathf.Max(0, Mathf.FloorToInt(area.yMin / Cell) - 1); y < top; y++)
                for (int x = Mathf.Max(0, Mathf.FloorToInt(area.xMin / Cell) - 1); x < right; x++)
                    yield return new Vector2Int(x, y);
        }
    }
}
