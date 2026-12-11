using aoc2026.Util;
using aoc2026.Util.Pathfinding;
using Math = System.Math;

namespace aoc2026;

internal class Day10 : Day
{
    private readonly List<char[,]> grid = [];
    private readonly List<long[,]> gridCosts = [];
    private readonly List<List<ivec2>> robotStarts = [];
    private readonly List<List<ivec2>> shelters = [];

    internal override void Parse()
    {
        var lines = Parsing.ReadAllLines(GetDay()).ToList();
        List<int> gridHeights = [];
        var height = 0;
        for (var lineIdx = 0; lineIdx < lines.Count; lineIdx++)
        {
            if (lines[lineIdx].Length == 0)
            {
                gridHeights.Add(height);
                height = 0;
                continue;
            }

            height++;
        }

        gridHeights.Add(height);

        for (var n = 0; n < gridHeights.Count; n++)
        {
            var startY = n == 0 ? 0 : gridHeights.Take(n).Sum() + n;
            grid.Add(new char[lines[startY].Length, gridHeights[n]]);
            gridCosts.Add(new long[lines[startY].Length, gridHeights[n]]);
            robotStarts.Add([]);
            shelters.Add([]);
            for (var y = startY; y < startY + gridHeights[n]; y++)
            {
                for (var x = 0; x < lines[startY].Length; x++)
                {
                    grid[n][x, y - startY] = lines[y][x];
                    gridCosts[n][x, y - startY] = 1;
                    switch (lines[y][x])
                    {
                        case '@':
                            robotStarts[n].Add(new ivec2(x, y - startY));
                            break;

                        case 'S':
                            shelters[n].Add(new ivec2(x, y - startY));
                            break;

                        case '#':
                            gridCosts[n][x, y - startY] = grid[n].Length;
                            break;
                    }
                }
            }
        }
    }

    internal override string Part1()
    {
        long total = 1;
        for (var i = 0; i < grid.Count; i++)
        {
            List<(long[,], Dictionary<ivec2, ivec2>)> paths = [];
            foreach (var robot in robotStarts[i])
            {
                paths.Add(Dijkstra.Solve(gridCosts[i], robot));
            }

            long distances = 0;
            for (var j = 0; j < robotStarts[i].Count; j++)
            {
                var shortestDist = long.MaxValue;
                foreach (var shelter in shelters[i])
                {
                    var dist = paths[j].Item1[shelter.x, shelter.y];
                    if (dist < shortestDist)
                    {
                        shortestDist = dist;
                    }
                }

                distances += shortestDist;
            }

            if (distances is long.MaxValue or 0)
            {
                throw new Exception($"failed to calculate distance for grid {i + 1}");
            }

            total *= distances;
        }

        return $"Minimum instruction total: <+white>{total}";
    }

    private sealed class SeqComparer<T> : IEqualityComparer<T[]>
    {
        public bool Equals(T[]? a, T[]? b)
        {
            return a is not null && b is not null && a.AsSpan().SequenceEqual(b);
        }

        public int GetHashCode(T[] arr)
        {
            var h = new HashCode();
            foreach (var item in arr)
            {
                h.Add(item);
            }

            return h.ToHashCode();
        }
    }

    private sealed record Robot(int[][] Next, bool[] IsShelter);

    private static Robot BuildRobot(char[,] grid, ivec2 start, HashSet<ivec2> claimed)
    {
        Dictionary<ivec2, int> index = new() { [start] = 0 };
        List<ivec2> tiles = [start];
        for (var t = 0; t < tiles.Count; t++)
        {
            foreach (var dir in ivec2.FOURWAY)
            {
                var n = tiles[t] + dir;
                if (grid[n.x, n.y] != '#' && index.TryAdd(n, tiles.Count))
                {
                    tiles.Add(n);
                }
            }
        }

        if (tiles.Any(t => !claimed.Add(t)))
        {
            throw new Exception("two robots share a maze; robot collisions aren't handled");
        }

        var next = tiles
            .Select(t => ivec2.FOURWAY.Select(d => index.TryGetValue(t + d, out var j) ? j : index[t]).ToArray())
            .ToArray();
        var isShelter = tiles.Select(t => grid[t.x, t.y] == 'S').ToArray();
        return new Robot(next, isShelter);
    }

    private static int[] PairDistances(Robot a, Robot b)
    {
        int na = a.IsShelter.Length, nb = b.IsShelter.Length, n = na * nb;
        var dirs = ivec2.FOURWAY.Length;

        var offset = new int[n + 1];
        for (var ia = 0; ia < na; ia++)
        {
            for (var ib = 0; ib < nb; ib++)
            {
                for (var d = 0; d < dirs; d++)
                {
                    offset[a.Next[ia][d] * nb + b.Next[ib][d] + 1]++;
                }
            }
        }

        for (var v = 0; v < n; v++)
        {
            offset[v + 1] += offset[v];
        }

        var pred = new int[n * dirs];
        var fill = offset[..n];
        for (var ia = 0; ia < na; ia++)
        {
            for (var ib = 0; ib < nb; ib++)
            {
                for (var d = 0; d < dirs; d++)
                {
                    pred[fill[a.Next[ia][d] * nb + b.Next[ib][d]]++] = ia * nb + ib;
                }
            }
        }

        var dist = new int[n];
        Array.Fill(dist, -1);
        Queue<int> q = new();
        for (var ia = 0; ia < na; ia++)
        {
            for (var ib = 0; ib < nb; ib++)
            {
                if (a.IsShelter[ia] && b.IsShelter[ib])
                {
                    dist[ia * nb + ib] = 0;
                    q.Enqueue(ia * nb + ib);
                }
            }
        }

        while (q.TryDequeue(out var v))
        {
            for (var k = offset[v]; k < offset[v + 1]; k++)
            {
                if (dist[pred[k]] < 0)
                {
                    dist[pred[k]] = dist[v] + 1;
                    q.Enqueue(pred[k]);
                }
            }
        }

        return dist;
    }

    internal override string Part2()
    {
        long total = 1;
        for (var i = 0; i < robotStarts.Count; i++)
        {
            HashSet<ivec2> claimed = [];
            var robots = robotStarts[i].Select(r => BuildRobot(grid[i], r, claimed)).ToArray();
            var count = robots.Length;

            List<(int a, int b, int nb, int[] dist)> pairs = [];
            for (var a = 0; a < count; a++)
            {
                for (var b = a + 1; b < count; b++)
                {
                    pairs.Add((a, b, robots[b].IsShelter.Length, PairDistances(robots[a], robots[b])));
                }
            }

            int Estimate(int[] state)
            {
                var best = 0;
                foreach (var (a, b, nb, dist) in pairs)
                {
                    var d = dist[state[a] * nb + state[b]];
                    if (d < 0)
                    {
                        return -1;
                    }

                    best = Math.Max(best, d);
                }

                return best;
            }

            var start = new int[count];
            Dictionary<int[], int> steps = new(new SeqComparer<int>()) { [start] = 0 };
            PriorityQueue<(int[] state, int steps), int> pq = new();
            pq.Enqueue((start, 0), Estimate(start));
            var answer = -1;
            while (pq.TryDequeue(out var cur, out _))
            {
                if (steps[cur.state] < cur.steps)
                {
                    continue;
                }

                if (Enumerable.Range(0, count).All(r => robots[r].IsShelter[cur.state[r]]))
                {
                    answer = cur.steps;
                    break;
                }

                for (var d = 0; d < ivec2.FOURWAY.Length; d++)
                {
                    var next = new int[count];
                    for (var r = 0; r < count; r++)
                    {
                        next[r] = robots[r].Next[cur.state[r]][d];
                    }

                    var estimate = Estimate(next);
                    if (estimate < 0)
                    {
                        continue;
                    }

                    if (!steps.TryGetValue(next, out var known) || known > cur.steps + 1)
                    {
                        steps[next] = cur.steps + 1;
                        pq.Enqueue((next, cur.steps + 1), cur.steps + 1 + estimate);
                    }
                }
            }

            if (answer < 0)
            {
                throw new Exception($"no broadcast sequence shelters every robot in grid {i + 1}");
            }

            total *= answer;
        }

        return $"Minimum instruction total for simultaneous movements: <+white>{total}";
    }
}