namespace aoc2026;

internal static class Summary
{
    private const int TreeWidth = 15;

    // ornaments per row: 24 in total, two for each of 12 days
    private static readonly int[] Branches = [1, 2, 3, 3, 4, 5, 6];

    internal static void Print(List<DayResult> results)
    {
        var tree = BuildTree(results);
        var table = BuildTable(results);
        for (var i = 0; i < Math.Max(tree.Count, table.Count); i++)
        {
            var left = i < tree.Count ? tree[i] : new string(' ', TreeWidth);
            var right = i < table.Count ? table[i] : "";
            Logger.LogLine($"{left}  {right}<r>");
        }

        Logger.LogLine("");
    }

    private static List<string> BuildTree(List<DayResult> results)
    {
        var slots = new PartResult?[Math.Max(Branches.Sum(), results.Max(x => x.Day) * 2)];
        foreach (var result in results)
        {
            slots[(result.Day - 1) * 2] = result.Part1;
            slots[((result.Day - 1) * 2) + 1] = result.Part2;
        }

        List<string> tree = [Center("<+yellow>★<r>", 1)];
        var used = 0;
        for (var row = 0; used < slots.Length; row++)
        {
            var size = row < Branches.Length ? Branches[row] : Branches[^1];
            var ornaments = Enumerable.Range(used, size).Select(i => Ornament(i < slots.Length ? slots[i] : null));
            tree.Add(Center($"<green>/{string.Join(' ', ornaments)}<green>\\<r>", (size * 2) + 1));
            used += size;
        }

        tree.Add(Center("<yellow>|_|<r>", 3));
        return tree;
    }

    private static List<string> BuildTable(List<DayResult> results)
    {
        List<string> table = [$"<bold>day{"parse",10}{"part 1",10}{"part 2",10}<r>"];
        foreach (var result in results)
        {
            table.Add($" <cyan>{result.Day:00}<r>{Cell(result.ParseTime)}{Cell(result.Part1)}{Cell(result.Part2)}");
        }

        var answered = results.SelectMany(x => new[] { x.Part1, x.Part2 }).Count(IsAnswered);
        var total = results.Aggregate(TimeSpan.Zero, (sum, x) => sum + x.ParseTime + (x.Part1?.Elapsed ?? default) + (x.Part2?.Elapsed ?? default));
        var (elapsed, unit) = total.ConvertToHumanReadable();
        table.Add($"<+white>{answered} {(answered == 1 ? "answer" : "answers")} in {elapsed:N1}{unit}<r>");
        return table;
    }

    // the visible width is passed in, since color tags take up no space
    private static string Center(string text, int width)
    {
        var left = (TreeWidth - width) / 2;
        return new string(' ', left) + text + new string(' ', TreeWidth - width - left);
    }

    private static bool IsAnswered(PartResult? part) => !string.IsNullOrEmpty(part?.Answer);

    private static string Ornament(PartResult? part) => IsAnswered(part) ? $"{Timer.GetColor(part!.Elapsed)}o<r>" : "<+black>.<r>";

    private static string Cell(PartResult? part) => IsAnswered(part) ? Cell(part!.Elapsed) : $"<+black>{"-",10}<r>";

    private static string Cell(TimeSpan time)
    {
        var (elapsed, unit) = time.ConvertToHumanReadable();
        return $"{Timer.GetColor(time)}{$"{elapsed:N1}{unit}",10}<r>";
    }
}
