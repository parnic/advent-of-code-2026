using aoc2026.Util;

namespace aoc2026;

internal class Day03 : Day
{
    private readonly List<ivec2> trees = [];
    private bool[,] grid = new bool[1, 1];

    internal override void Parse()
    {
        var lines = Parsing.ReadAllLines(GetDay()).ToArray();
        grid = new bool[lines[0].Length, lines.Length];
        for (var y = 0; y < lines.Length; y++)
        {
            for (var x = 0; x < lines[y].Length; x++)
            {
                if (lines[y][x] == '#')
                {
                    trees.Add(new ivec2(x, y));
                    grid[x, y] = true;
                }
            }
        }
    }

    internal override string Part1()
    {
        var squares = 0;
        for (var i = 0; i < trees.Count - 1; i++)
        {
            for (var j = i + 1; j < trees.Count; j++)
            {
                if (trees[j].x != trees[i].x && trees[j].y != trees[i].y &&
                    trees[j].y - trees[i].y == trees[j].x - trees[i].x)
                {
                    if (grid[trees[i].x, trees[j].y] && grid[trees[j].x, trees[i].y])
                    {
                        squares++;
                    }
                }
            }
        }

        return $"Grid-aligned squares: <+white>{squares}";
    }

    private bool IsTree(ivec2 pt)
    {
        return pt.x >= 0 && pt.x <= grid.GetUpperBound(0) && pt.y >= 0 &&
               pt.y <= grid.GetUpperBound(1) && grid[pt.x, pt.y];
    }

    internal override string Part2()
    {
        var squares = 0;
        for (var i = 0; i < trees.Count - 1; i++)
        {
            for (var j = i + 1; j < trees.Count; j++)
            {
                var diff = trees[i].ManhattanVectorTo(trees[j]);
                var side = new ivec2(diff.y, -diff.x);

                if (IsTree(trees[i] + side) && IsTree(trees[j] + side))
                {
                    squares++;
                }

                if (IsTree(trees[i] - side) && IsTree(trees[j] - side))
                {
                    squares++;
                }
            }
        }

        // each square is found for all points on the square
        squares /= 4;
        return $"All squares: <+white>{squares}";
    }
}