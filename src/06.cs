using aoc2026.Util;
using Math = System.Math;

namespace aoc2026;

internal class Day06 : Day
{
    private readonly Dictionary<int, List<int>> lights = [];

    internal override void Parse()
    {
        var lines = Parsing.ReadAllLines(GetDay());
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            var l = int.Parse(parts[0]);
            List<int> connected = [.. parts[1].Split(',').Select(int.Parse)];
            lights.TryAdd(l, []);
            lights[l].AddRange(connected);
            foreach (var l2 in connected)
            {
                lights.TryAdd(l2, []);
                lights[l2].Add(l);
            }
        }
    }

    private void MapDistances(int start, Dictionary<int, Dictionary<int, int>> distances, Queue<int> nextLights)
    {
        while (nextLights.TryDequeue(out var next))
        {
            foreach (var connected in lights[next])
            {
                if (distances[start][connected] == -1)
                {
                    distances[start][connected] = distances[start][next] + 1;
                    nextLights.Enqueue(connected);
                }
            }
        }
    }

    private Dictionary<int, Dictionary<int, int>> GetDistances(IEnumerable<int> sources)
    {
        Dictionary<int, Dictionary<int, int>> distances = [];
        foreach (var source in sources)
        {
            distances.Add(source, lights.Keys.Select(x => new KeyValuePair<int, int>(x, -1)).ToDictionary());
            distances[source][source] = 0;
            MapDistances(source, distances, new Queue<int>([source]));
        }

        return distances;
    }

    internal override string Part1()
    {
        List<int> corners = [.. lights.Where(x => x.Value.Count == 2).Select(x => x.Key)];
        var distances = GetDistances(corners);

        var center = -1;
        foreach (var dist in distances[corners[0]])
        {
            if (distances[corners[1]].Contains(dist) && distances[corners[2]].Contains(dist) &&
                distances[corners[3]].Contains(dist))
            {
                center = dist.Key;
                break;
            }
        }

        return $"Center light ID: <+white>{center}";
    }

    internal override string Part2()
    {
        Dictionary<int, ivec2> lightCoords = [];
        lightCoords[1] = new ivec2(47, 30);
        lightCoords[2] = new ivec2(29, 59);
        lightCoords[3] = new ivec2(56, 35);

        List<int> corners = [.. lights.Where(x => x.Value.Count == 2).Select(x => x.Key)];
        var distances = GetDistances([1, 2, 3, corners[0], corners[1], corners[2], corners[3]]);
        var findPossibleCoordsBetween = (int sourceLightID, int targetLightID) =>
        {
            var pts = new HashSet<ivec2>();
            for (var xOff = -distances[sourceLightID][targetLightID];
                 xOff <= distances[sourceLightID][targetLightID];
                 xOff++)
            {
                var x = lightCoords[sourceLightID].x - xOff;
                var yOff = Math.Abs(Math.Abs(xOff) - distances[sourceLightID][targetLightID]);
                pts.Add(new ivec2(x, lightCoords[sourceLightID].y + yOff));
                pts.Add(new ivec2(x, lightCoords[sourceLightID].y - yOff));
            }

            return pts;
        };
        var intersections = (int targetLightID, params int[] sourceLightIDs) =>
        {
            List<HashSet<ivec2>> list = [.. sourceLightIDs.Select(x => findPossibleCoordsBetween(x, targetLightID))];
            if (list.Count < 2)
            {
                return list[0];
            }

            var intersection = list[0].Intersect(list[1]);
            for (var i = 2; i < list.Count; i++)
            {
                intersection = intersection.Intersect(list[i]);
            }

            return intersection;
        };

        // find the orientation of each corner by measuring side length, finding which corners are opposites, then matching up the sides
        List<int> sideLengths =
            [distances[corners[0]][corners[1]], distances[corners[0]][corners[2]], distances[corners[0]][corners[3]]];
        var sideLength = sideLengths.Count(x => x == sideLengths[0]) == 2 ? sideLengths[0] : sideLengths[1];

        Dictionary<int, HashSet<ivec2>> cornerCandidates = new()
        {
            [corners[0]] = [.. intersections(corners[0], 1, 2, 3)],
            [corners[1]] = [.. intersections(corners[1], 1, 2, 3)],
            [corners[2]] = [.. intersections(corners[2], 1, 2, 3)],
            [corners[3]] = [.. intersections(corners[3], 1, 2, 3)]
        };
        var c0 = corners[0];
        var opposite = corners.Skip(1).First(c => distances[c0][c] == 2 * sideLength);
        var neighbors = corners.Skip(1).Where(c => c != opposite).ToArray();

        var isEdge = (ivec2 a, ivec2 b) =>
            (a.x == b.x && Math.Abs(a.y - b.y) == sideLength) ||
            (a.y == b.y && Math.Abs(a.x - b.x) == sideLength);

        List<(ivec2 p0, ivec2 pA, ivec2 pB, ivec2 pOpp)> squares = [];
        foreach (var p0 in cornerCandidates[c0])
        {
            foreach (var pA in cornerCandidates[neighbors[0]].Where(p => isEdge(p0, p)))
            {
                foreach (var pB in cornerCandidates[neighbors[1]]
                             .Where(p => isEdge(p0, p) && p.x != pA.x && p.y != pA.y))
                {
                    var pOpp = pA + pB - p0;
                    if (cornerCandidates[opposite].Contains(pOpp))
                    {
                        squares.Add((p0, pA, pB, pOpp));
                    }
                }
            }
        }

        if (squares.Count != 1)
        {
            throw new Exception($"expected exactly one corner arrangement, found {squares.Count}");
        }

        // use the corner coordinates as a bounding box for identifying which point intersects with all other known points
        lightCoords[c0] = squares[0].p0;
        lightCoords[neighbors[0]] = squares[0].pA;
        lightCoords[neighbors[1]] = squares[0].pB;
        lightCoords[opposite] = squares[0].pOpp;
        var intersection = intersections(2026, c0, neighbors[0], neighbors[1], opposite);

        return $"Coords for light 2026: <+white>{intersection.FirstOrDefault(ivec2.ZERO)}";
    }
}