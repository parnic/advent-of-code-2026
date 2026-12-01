namespace aoc2026;

internal class Day01 : Day
{
    private (long id, int count)[] counts = [];

    internal override void Parse()
    {
        var ids = Util.Parsing.ReadAllLinesAsInts(GetDay());
        counts = [.. ids.CountBy(x => x).Select(x => (id: x.Key, count: x.Value)).OrderByDescending(x => x.count)];
    }

    internal override string Part1()
    {
        var mult = counts.Take(3).Aggregate(1L, (s, p) => s * p.id);
        return $"3 most common IDs product: <+white>{mult}";
    }

    internal override string Part2()
    {
        var mult = counts.TakeLast(3).Aggregate(1L, (s, p) => s * p.id);
        return $"3 least common IDs product: <+white>{mult}";
    }
}
