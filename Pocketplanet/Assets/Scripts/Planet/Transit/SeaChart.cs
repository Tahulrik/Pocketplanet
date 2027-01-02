using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>
    /// Knows where ships can sail. They follow the rim beside their harbors and take the shortest way over the
    /// planet's map in between. Positions are relative to the planet's middle.
    /// </summary>
    public sealed class SeaChart
    {
        // Sailing along the rim counts for less, so ships get there as soon as they can.
        const float RimCost = 0.3f;
        const float ShortestApproach = 1f;
        const float RimSpacing = 0.1f;
        const float Tolerance = 1e-3f;

        readonly BlockMap map;
        readonly BiomeTable biomes;
        readonly PlanetFrame frame;
        readonly float waterRadius;
        readonly SeaLine line;

        public SeaChart(BlockMap map, BiomeTable biomes, PlanetFrame frame)
        {
            this.map = map;
            this.biomes = biomes;
            this.frame = frame;
            waterRadius = frame.Radius - map.BlockSize / 2f;
            line = new SeaLine(IsWaterAt, map.BlockSize);
        }

        /// <summary>Null when land blocks the way.</summary>
        public Course Find(Mooring from, Mooring to)
        {
            var across = ArcRange.Wrap((to.Arc - from.Arc) * from.Seaward, frame.Circumference);
            if (to.Seaward == -from.Seaward && across <= from.Room)
                return AlongTheRim(from, across);
            var exits = RimBlocks(from);
            var entries = RimBlocks(to);
            var (costs, cameFrom) = Explore(exits);
            Vector2Int? best = null;
            var lowest = float.PositiveInfinity;
            foreach (var entry in entries)
            {
                if (!costs.TryGetValue(entry.Key, out var cost) || cost + entry.Value * RimCost >= lowest)
                    continue;
                lowest = cost + entry.Value * RimCost;
                best = entry.Key;
            }
            return best is { } end ? Join(from, to, exits, entries[end], BlocksTo(end, cameFrom)) : null;
        }

        Course AlongTheRim(Mooring from, float distance)
        {
            var points = Rim(from, distance);
            return new Course(points, points.Count / 2, points.Count / 2);
        }

        Course Join(Mooring from, Mooring to, Dictionary<Vector2Int, float> exits, float entry, List<Vector2Int> blocks)
        {
            var course = Rim(from, exits[blocks[0]]);
            var arrival = Rim(to, entry);
            arrival.Reverse();
            var crossing = new List<Vector2> { course[course.Count - 1] };
            foreach (var block in blocks)
                crossing.Add(map.BlockCenter(block.x, block.y));
            crossing.Add(arrival[0]);
            crossing = line.Shorten(crossing);
            var leavesRimAt = course.Count - 1;
            course.AddRange(crossing.GetRange(1, crossing.Count - 2));
            var reachesRimAt = course.Count;
            course.AddRange(arrival);
            return new Course(course, leavesRimAt, reachesRimAt);
        }

        List<Vector2> Rim(Mooring mooring, float distance)
        {
            var steps = Mathf.CeilToInt(distance / RimSpacing);
            var points = new List<Vector2>(steps + 1) { frame.Outward(mooring.Arc) * frame.Radius };
            for (int step = 1; step <= steps; step++)
                points.Add(frame.Outward(mooring.Arc + mooring.Seaward * distance * step / steps) * frame.Radius);
            return points;
        }

        // The water a ship can turn into from the rim, with how far it has sailed along the rim by then.
        Dictionary<Vector2Int, float> RimBlocks(Mooring mooring)
        {
            var blocks = new Dictionary<Vector2Int, float>();
            for (var sailed = Mathf.Min(ShortestApproach, mooring.Room); sailed <= mooring.Room; sailed += RimSpacing)
                if (TryGetWater(frame.Outward(mooring.Arc + mooring.Seaward * sailed) * waterRadius, out var block))
                    blocks.TryAdd(block, sailed);
            return blocks;
        }

        (Dictionary<Vector2Int, float> Costs, Dictionary<Vector2Int, Vector2Int> CameFrom) Explore(Dictionary<Vector2Int, float> exits)
        {
            var costs = new Dictionary<Vector2Int, float>();
            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            var open = new Queue<Vector2Int>();
            foreach (var exit in exits)
            {
                costs[exit.Key] = exit.Value * RimCost;
                open.Enqueue(exit.Key);
            }
            while (open.Count > 0)
            {
                var block = open.Dequeue();
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                    {
                        var step = new Vector2Int(x, y);
                        var next = block + step;
                        if (step == Vector2Int.zero || !CanSail(block, step))
                            continue;
                        var cost = costs[block] + step.magnitude * map.BlockSize;
                        if (costs.TryGetValue(next, out var known) && known <= cost + Tolerance)
                            continue;
                        costs[next] = cost;
                        cameFrom[next] = block;
                        open.Enqueue(next);
                    }
            }
            return (costs, cameFrom);
        }

        // Diagonally only when both blocks beside the corner are water too.
        bool CanSail(Vector2Int block, Vector2Int step) =>
            IsWater(block + step) && IsWater(block + new Vector2Int(step.x, 0)) && IsWater(block + new Vector2Int(0, step.y));

        static List<Vector2Int> BlocksTo(Vector2Int end, Dictionary<Vector2Int, Vector2Int> cameFrom)
        {
            var blocks = new List<Vector2Int> { end };
            while (cameFrom.TryGetValue(blocks[blocks.Count - 1], out var earlier))
                blocks.Add(earlier);
            blocks.Reverse();
            return blocks;
        }

        // The map leaves some corners at the rim empty, so what lies further out counts as the water just inside.
        bool IsWaterAt(Vector2 place)
        {
            if (place.magnitude > waterRadius)
                place = place.normalized * waterRadius;
            return map.TryGetBlock(place, out var x, out var y) && IsWater(new Vector2Int(x, y));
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
    }
}
