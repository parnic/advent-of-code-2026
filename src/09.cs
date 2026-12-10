using aoc2026.Util;

namespace aoc2026;

internal class Day09 : Day
{
    private enum cellType
    {
        ulCorner,
        urCorner,
        llCorner,
        lrCorner,
        obstruction,
        damaged,
        vert,
        horz
    }

    [Flags]
    private enum direction
    {
        none = 0,
        left = 1 << 0,
        right = 1 << 1,
        down = 1 << 2,
        up = 1 << 3,
        unknown = 1 << 4
    }

    private direction getFacing(cellType[,] grid, ivec2 point)
    {
        if (!point.IsWithinRange(0, 0, grid.GetLength(0) - 1, grid.GetLength(1) - 1))
        {
            return direction.none;
        }

        var type = grid[point.x, point.y];
        return type switch
        {
            cellType.ulCorner => direction.down | direction.right,
            cellType.urCorner => direction.down | direction.left,
            cellType.llCorner => direction.up | direction.right,
            cellType.lrCorner => direction.up | direction.left,
            cellType.vert => direction.down | direction.up,
            cellType.horz => direction.left | direction.right,
            cellType.damaged => direction.unknown,
            cellType.obstruction => direction.none,
            _ => throw new Exception("unhandled cell type")
        };
    }

    // returns the direction this cell is pointing toward us as well as a unit-length constant (left/right/up/down) for
    // the test point's relative position to us
    private (direction, ivec2) pointsToMe(cellType[,] grid, ivec2 me, ivec2 test)
    {
        var dir = getFacing(grid, test);
        if (dir is direction.none or direction.unknown)
        {
            return (dir, test - me);
        }

        if (test + ivec2.RIGHT == me)
        {
            return ((dir & direction.right) == direction.right ? direction.left : direction.none, test - me);
        }

        if (test + ivec2.UP == me)
        {
            return ((dir & direction.up) == direction.up ? direction.down : direction.none, test - me);
        }

        if (test + ivec2.DOWN == me)
        {
            return ((dir & direction.down) == direction.down ? direction.up : direction.none, test - me);
        }

        if (test + ivec2.LEFT == me)
        {
            return ((dir & direction.left) == direction.left ? direction.right : direction.none, test - me);
        }

        throw new Exception("how did i get here?");
    }

    private cellType getCellTypeFor(cellType[,] grid, ivec2 point)
    {
        var neighbors = point.GetOrthogonalNeighbors();
        var candidates = new List<(direction, ivec2)>();
        foreach (var neighbor in neighbors)
        {
            candidates.Add(pointsToMe(grid, point, neighbor));
        }

        var pointingTo =
            candidates.Where(x => x.Item1 is direction.left or direction.right or direction.up or direction.down)
                .ToList();
        var pointingAway = candidates.Where(x => x.Item1 is direction.none).ToList();
        if (pointingTo.Count == 2)
        {
            return getConnectsToNeighbors(pointingTo);
        }

        if (pointingAway.Count == 2)
        {
            return getBlockedByNeighbors(pointingAway);
        }

        // no change
        return grid[point.x, point.y];
    }

    private cellType getConnectsToNeighbors(List<(direction, ivec2)> nodes)
    {
        if (nodes.Count != 2)
        {
            throw new Exception("expected to be handed valid data");
        }

        var oneIs = (direction test) => nodes[0].Item1 == test || nodes[1].Item1 == test;

        if (oneIs(direction.right) && oneIs(direction.left))
        {
            return cellType.horz;
        }

        if (oneIs(direction.up) && oneIs(direction.down))
        {
            return cellType.vert;
        }

        if (oneIs(direction.right) && oneIs(direction.down))
        {
            return cellType.ulCorner;
        }

        if (oneIs(direction.left) && oneIs(direction.down))
        {
            return cellType.urCorner;
        }

        if (oneIs(direction.right) && oneIs(direction.up))
        {
            return cellType.llCorner;
        }

        if (oneIs(direction.left) && oneIs(direction.up))
        {
            return cellType.lrCorner;
        }

        throw new Exception("what did you do");
    }

    private cellType getBlockedByNeighbors(List<(direction, ivec2)> nodes)
    {
        var oneIs = (ivec2 relative) => nodes[0].Item2 == relative || nodes[1].Item2 == relative;

        if (oneIs(ivec2.LEFT) && oneIs(ivec2.UP))
        {
            return cellType.ulCorner;
        }

        if (oneIs(ivec2.LEFT) && oneIs(ivec2.DOWN))
        {
            return cellType.llCorner;
        }

        if (oneIs(ivec2.RIGHT) && oneIs(ivec2.UP))
        {
            return cellType.urCorner;
        }

        if (oneIs(ivec2.RIGHT) && oneIs(ivec2.DOWN))
        {
            return cellType.lrCorner;
        }

        if (oneIs(ivec2.LEFT) && oneIs(ivec2.RIGHT))
        {
            return cellType.vert;
        }

        if (oneIs(ivec2.UP) && oneIs(ivec2.DOWN))
        {
            return cellType.horz;
        }

        throw new Exception("d'oh");
    }

    private static readonly Dictionary<char, cellType> inMap = new()
    {
        ['F'] = cellType.ulCorner,
        ['7'] = cellType.urCorner,
        ['L'] = cellType.llCorner,
        ['J'] = cellType.lrCorner,
        ['#'] = cellType.obstruction,
        ['.'] = cellType.damaged,
        ['|'] = cellType.vert,
        ['-'] = cellType.horz
    };

    private static readonly Dictionary<cellType, char> outMap = new()
    {
        [cellType.ulCorner] = Constants.BoxCurveSE,
        [cellType.urCorner] = Constants.BoxCurveSW,
        [cellType.llCorner] = Constants.BoxCurveNE,
        [cellType.lrCorner] = Constants.BoxCurveNW,
        [cellType.obstruction] = Constants.SolidBlock,
        [cellType.damaged] = '.',
        [cellType.vert] = Constants.BoxVert,
        [cellType.horz] = Constants.BoxHorz
    };

    private static readonly Dictionary<cellType, int> costs = new()
    {
        [cellType.vert] = 2,
        [cellType.horz] = 3,
        [cellType.ulCorner] = 5,
        [cellType.urCorner] = 7,
        [cellType.llCorner] = 11,
        [cellType.lrCorner] = 13
    };

    // private Dictionary<ivec2, cellType> cells = [];
    private cellType[,] cells = new cellType[1, 1];

    internal override void Parse()
    {
        var lines = Parsing.ReadAllLines(GetDay()).ToList();
        cells = new cellType[lines[0].Length, lines.Count];
        for (var y = 0; y < lines.Count; y++)
        {
            for (var x = 0; x < lines[0].Length; x++)
            {
                cells[x, y] = inMap[lines[y][x]];
            }
        }

        // renderGrid(cells);
    }

    private static void renderGrid(cellType[,] grid)
    {
        for (var y = 0; y < grid.GetLength(1); y++)
        {
            var row = Enumerable.Range(0, grid.GetLength(0)).Select(x => outMap[grid[x, y]]);
            Logger.LogLine(string.Concat(row));
        }
    }

    private static long calcCost(cellType[,] grid)
    {
        long total = 0;

        for (var y = 0; y < grid.GetLength(1); y++)
        {
            for (var x = 0; x < grid.GetLength(0); x++)
            {
                if (!costs.ContainsKey(grid[x, y]))
                {
                    continue;
                }

                total += costs[grid[x, y]] * (1 + y + x * 1000);
            }
        }

        return total;
    }

    internal override string Part1()
    {
        var grid = new cellType[cells.GetLength(0), cells.GetLength(1)];
        Array.Copy(cells, grid, cells.Length);
        for (var madeChange = false;; madeChange = false)
        {
            for (var y = 0; y < grid.GetLength(1); y++)
            {
                for (var x = 0; x < grid.GetLength(0); x++)
                {
                    if (grid[x, y] != cellType.damaged)
                    {
                        continue;
                    }

                    var next = getCellTypeFor(grid, new ivec2(x, y));
                    if (next != grid[x, y])
                    {
                        madeChange = true;
                        grid[x, y] = next;
                    }
                }
            }

            if (!madeChange)
            {
                break;
            }
        }

        // renderGrid(grid);
        return $"Partially-repaired PCB prints in <+white>{calcCost(grid)}<r> microseconds";
    }

    private const sbyte edgeOn = 1;
    private const sbyte edgeOff = -1;

    private static readonly ivec2[] sides = [ivec2.UP, ivec2.RIGHT, ivec2.DOWN, ivec2.LEFT];
    private static readonly direction[] sideFlags = [direction.up, direction.right, direction.down, direction.left];

    private static int opposite(int side)
    {
        return (side + 2) % 4;
    }

    private sealed class loopState
    {
        public required sbyte[,,] edges;
        public required int[,] degree;
        public required ivec2[,] partner;
        public int onCount;

        public loopState Clone()
        {
            return new loopState
            {
                edges = (sbyte[,,])edges.Clone(),
                degree = (int[,])degree.Clone(),
                partner = (ivec2[,])partner.Clone(),
                onCount = onCount
            };
        }
    }

    private int traceCount;

    private bool isTrace(ivec2 p)
    {
        return p.IsWithinRange(0, 0, cells.GetLength(0) - 1, cells.GetLength(1) - 1) &&
               cells[p.x, p.y] != cellType.obstruction;
    }

    private IEnumerable<ivec2> tracePoints()
    {
        for (var y = 0; y < cells.GetLength(1); y++)
        {
            for (var x = 0; x < cells.GetLength(0); x++)
            {
                var p = new ivec2(x, y);
                if (isTrace(p))
                {
                    yield return p;
                }
            }
        }
    }

    private loopState? buildInitialState()
    {
        var w = cells.GetLength(0);
        var h = cells.GetLength(1);
        var state = new loopState
        {
            edges = new sbyte[w, h, 4],
            degree = new int[w, h],
            partner = new ivec2[w, h]
        };

        var traces = tracePoints().ToList();
        traceCount = traces.Count;
        foreach (var p in traces)
        {
            state.partner[p.x, p.y] = p;
            for (var side = 0; side < 4; side++)
            {
                if (!isTrace(p + sides[side]))
                {
                    state.edges[p.x, p.y, side] = edgeOff;
                }
            }
        }

        var queue = new Queue<ivec2>(traces);
        foreach (var p in traces.Where(p => cells[p.x, p.y] != cellType.damaged))
        {
            var facing = getFacing(cells, p);
            for (var side = 0; side < 4; side++)
            {
                var value = facing.HasFlag(sideFlags[side]) ? edgeOn : edgeOff;
                if (!setEdge(state, p, side, value, queue))
                {
                    return null;
                }
            }
        }

        return propagate(state, queue) ? state : null;
    }

    private bool setEdge(loopState state, ivec2 p, int side, sbyte value, Queue<ivec2> queue)
    {
        var current = state.edges[p.x, p.y, side];
        if (current != 0)
        {
            return current == value;
        }

        var q = p + sides[side];
        if (value == edgeOn && !join(state, p, q, queue))
        {
            return false;
        }

        state.edges[p.x, p.y, side] = value;
        state.edges[q.x, q.y, opposite(side)] = value;
        queue.Enqueue(p);
        queue.Enqueue(q);
        return true;
    }

    // Closing a loop is only allowed when it's the last edge needed to cover every trace.
    private bool join(loopState state, ivec2 a, ivec2 b, Queue<ivec2> queue)
    {
        if (state.degree[a.x, a.y] >= 2 || state.degree[b.x, b.y] >= 2)
        {
            return false;
        }

        var endA = state.partner[a.x, a.y];
        var endB = state.partner[b.x, b.y];
        state.degree[a.x, a.y]++;
        state.degree[b.x, b.y]++;
        state.onCount++;
        if (endA == b)
        {
            return state.onCount == traceCount;
        }

        state.partner[endA.x, endA.y] = endB;
        state.partner[endB.x, endB.y] = endA;
        queue.Enqueue(endA);
        queue.Enqueue(endB);
        return true;
    }

    private bool propagate(loopState state, Queue<ivec2> queue)
    {
        while (queue.TryDequeue(out var p))
        {
            if (!applyRules(state, p, queue))
            {
                return false;
            }
        }

        return true;
    }

    private bool applyRules(loopState state, ivec2 p, Queue<ivec2> queue)
    {
        var on = state.degree[p.x, p.y];
        var unknown = Enumerable.Range(0, 4).Where(side => state.edges[p.x, p.y, side] == 0).ToList();
        if (on + unknown.Count < 2)
        {
            return false;
        }

        if (on == 2)
        {
            return unknown.All(side => setEdge(state, p, side, edgeOff, queue));
        }

        if (on + unknown.Count == 2)
        {
            return unknown.All(side => setEdge(state, p, side, edgeOn, queue));
        }

        if (on == 0 || state.onCount + 1 == traceCount)
        {
            return true;
        }

        var partner = state.partner[p.x, p.y];
        return unknown.Where(side => p + sides[side] == partner)
            .All(side => setEdge(state, p, side, edgeOff, queue));
    }

    private (ivec2 point, int side) pickBranch(loopState state)
    {
        var best = tracePoints()
            .Where(p => state.degree[p.x, p.y] < 2)
            .MinBy(p => Enumerable.Range(0, 4).Count(side => state.edges[p.x, p.y, side] == 0) * 2 -
                        state.degree[p.x, p.y]);
        var side = Enumerable.Range(0, 4).First(side => state.edges[best.x, best.y, side] == 0);
        return (best, side);
    }

    private bool TryFillNext(loopState state, out loopState solved)
    {
        solved = state;
        if (state.onCount == traceCount)
        {
            return true;
        }

        var (point, side) = pickBranch(state);
        foreach (var value in new[] { edgeOn, edgeOff })
        {
            var attempt = state.Clone();
            var queue = new Queue<ivec2>();
            if (!setEdge(attempt, point, side, value, queue) || !propagate(attempt, queue))
            {
                continue;
            }

            if (TryFillNext(attempt, out solved))
            {
                return true;
            }
        }

        return false;
    }

    private cellType[,] toGrid(loopState state)
    {
        var grid = (cellType[,])cells.Clone();
        foreach (var p in tracePoints())
        {
            var facing = Enumerable.Range(0, 4)
                .Where(side => state.edges[p.x, p.y, side] == edgeOn)
                .Aggregate(direction.none, (acc, side) => acc | sideFlags[side]);
            grid[p.x, p.y] = facing switch
            {
                direction.down | direction.right => cellType.ulCorner,
                direction.down | direction.left => cellType.urCorner,
                direction.up | direction.right => cellType.llCorner,
                direction.up | direction.left => cellType.lrCorner,
                direction.down | direction.up => cellType.vert,
                direction.left | direction.right => cellType.horz,
                _ => throw new Exception($"trace at {p} doesn't have exactly two connections")
            };
        }

        return grid;
    }

    internal override string Part2()
    {
        var initial = buildInitialState() ?? throw new Exception("board contradicts itself before any guesses");
        if (!TryFillNext(initial, out var solved))
        {
            throw new Exception("no single loop covers the board");
        }

        var grid = toGrid(solved);
        // renderGrid(grid);
        return $"Full PCB prints in <+white>{calcCost(grid)}<r> microseconds";
    }
}