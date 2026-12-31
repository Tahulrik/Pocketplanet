using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Buildings
{
    internal sealed class CrackPattern
    {
        readonly Dictionary<Vector2Int, DamageStage> cells = new();
        readonly CrackWall wall;
        readonly System.Random random;

        CrackPattern(CrackWall wall, int seed)
        {
            this.wall = wall;
            random = new System.Random(seed);
        }

        public static CrackPattern Create(FacadeMap map, Vector2 size, int seed)
        {
            var wall = new CrackWall(map, size);
            var pattern = new CrackPattern(wall, seed);
            pattern.Fill();
            return pattern;
        }

        public IEnumerable<Rect> Cells(DamageStage stage) =>
            cells.Where(cell => cell.Value <= stage).Select(cell => CrackWall.AreaOf(cell.Key));

        void Fill()
        {
            int cracks = Mathf.Clamp(Mathf.RoundToInt(3 + wall.Area * 5), 4, 12);
            for (int i = 0; i < cracks; i++)
            {
                var starts = wall.Edges(wall.Height * i / cracks, wall.Height * (i + 1) / cracks)
                    .Where(cell => !cells.ContainsKey(cell)).ToList();
                if (starts.Count == 0)
                    continue;
                var start = Roomiest(starts);
                var heading = new Vector2Int(wall.Contains(start + Vector2Int.right) ? 1 : -1, random.Next(2) * 2 - 1);
                Grow(start, heading, random.Next(9, 14), random.Next(24, 36));
                if (i % 2 == 0)
                    Chip(start);
            }
            Widen();
        }

        Vector2Int Roomiest(List<Vector2Int> starts) =>
            Enumerable.Range(0, 6).Select(_ => starts[random.Next(starts.Count)]).OrderByDescending(wall.SpaceAround).First();

        void Widen()
        {
            foreach (var cell in cells.Where(cell => cell.Value == DamageStage.Light).Select(cell => cell.Key).ToList())
                if (wall.Contains(cell + Vector2Int.right))
                    cells.TryAdd(cell + Vector2Int.right, DamageStage.Heavy);
        }

        void Grow(Vector2Int cell, Vector2Int heading, int light, int length)
        {
            for (int i = 0; i < length; i++)
            {
                cells.TryAdd(cell, i < light ? DamageStage.Light : DamageStage.Heavy);
                if (light > 0 && i > light && i % 6 == 0)
                    Grow(cell, new Vector2Int(-heading.x, heading.y), 0, random.Next(5, 10));
                if (!TryStep(ref cell, heading))
                    return;
            }
        }

        bool TryStep(ref Vector2Int cell, Vector2Int heading)
        {
            var across = new Vector2Int(heading.x, 0);
            var along = new Vector2Int(0, heading.y);
            bool turn = random.Next(2) == 0;
            foreach (var step in new[] { turn ? across : along, turn ? along : across, -across })
            {
                var next = cell + step;
                if (cells.ContainsKey(next) || !wall.Contains(next))
                    continue;
                cell = next;
                return true;
            }
            return false;
        }

        void Chip(Vector2Int center)
        {
            int halfWidth = random.Next(3, 5);
            for (int y = -2; y <= 3; y++)
            {
                int reach = halfWidth - random.Next(2);
                for (int x = -reach; x <= reach; x++)
                {
                    var cell = center + new Vector2Int(x, y);
                    if (wall.Contains(cell))
                        cells.TryAdd(cell, DamageStage.Heavy);
                }
            }
        }
    }
}
