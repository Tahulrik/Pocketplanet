using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Knows where ships can sail on the planet's map. Positions are relative to the planet's middle.</summary>
    public sealed class SeaChart
    {
        const int DeepCost = 1;
        const int ShallowCost = 2;
        const int SmoothingRounds = 2;
        static readonly Vector2Int[] Neighbours = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

        readonly BlockMap map;
        readonly BiomeTable biomes;

        public SeaChart(BlockMap map, BiomeTable biomes)
        {
            this.map = map;
            this.biomes = biomes;
        }

        /// <summary>Null when land blocks the way.</summary>
        public Course Find(Vector2 from, Vector2 to)
        {
            if (!TryGetWater(from, out var start) || !TryGetWater(to, out var end))
                return null;
            var cameFrom = Explore(start);
            if (start != end && !cameFrom.ContainsKey(end))
                return null;
            var course = new List<Vector2> { to };
            for (var block = end; block != start; block = cameFrom[block])
                course.Add(map.BlockCenter(block.x, block.y));
            course.Add(map.BlockCenter(start.x, start.y));
            course.Add(from);
            course.Reverse();
            return new Course(Smooth(course));
        }

        Dictionary<Vector2Int, Vector2Int> Explore(Vector2Int start)
        {
            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            var costs = new Dictionary<Vector2Int, int> { [start] = 0 };
            var open = new Queue<Vector2Int>();
            open.Enqueue(start);
            while (open.Count > 0)
            {
                var block = open.Dequeue();
                foreach (var step in Neighbours)
                {
                    var next = block + step;
                    if (!IsWater(next))
                        continue;
                    var cost = costs[block] + (map[next.x, next.y] == biomes.DeepWater ? DeepCost : ShallowCost);
                    if (costs.TryGetValue(next, out var known) && known <= cost)
                        continue;
                    costs[next] = cost;
                    cameFrom[next] = block;
                    open.Enqueue(next);
                }
            }
            return cameFrom;
        }

        // A place on the rim can lie in a corner that the map leaves empty, right beside the water it belongs to.
        bool TryGetWater(Vector2 place, out Vector2Int block)
        {
            map.TryGetBlock(place, out var x, out var y);
            block = new Vector2Int(x, y);
            if (IsWater(block))
                return true;
            var nearest = float.PositiveInfinity;
            var middle = block;
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    var candidate = middle + new Vector2Int(i, j);
                    if (!IsWater(candidate))
                        continue;
                    var distance = (map.BlockCenter(candidate.x, candidate.y) - place).sqrMagnitude;
                    if (distance >= nearest)
                        continue;
                    nearest = distance;
                    block = candidate;
                }
            return !float.IsPositiveInfinity(nearest);
        }

        bool IsWater(Vector2Int block) =>
            block.x >= 0 && block.y >= 0 && block.x < map.Size && block.y < map.Size
            && map[block.x, block.y] != BlockMap.Empty && !biomes.IsLand(map[block.x, block.y]);

        // Cuts the corners. Every cut stays inside the block the corner is in, so it never touches land.
        static List<Vector2> Smooth(List<Vector2> course)
        {
            for (int round = 0; round < SmoothingRounds; round++)
            {
                var smoother = new List<Vector2> { course[0] };
                for (int i = 1; i < course.Count - 1; i++)
                {
                    smoother.Add(Vector2.Lerp(course[i], course[i - 1], 0.25f));
                    smoother.Add(Vector2.Lerp(course[i], course[i + 1], 0.25f));
                }
                smoother.Add(course[course.Count - 1]);
                course = smoother;
            }
            return course;
        }
    }
}
