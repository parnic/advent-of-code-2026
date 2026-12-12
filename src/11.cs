using aoc2026.Util;

namespace aoc2026;

internal class Day11 : Day
{
    private enum accOp
    {
        add,
        subtract
    }

    private enum conditional
    {
        greater,
        less
    }

    private sealed record cond(conditional condition, long val);

    private sealed record accInst(cond? condition, accOp op, long val);

    private readonly List<accInst> instructions = [];

    internal override void Parse()
    {
        var lines = Parsing.ReadAllLines(GetDay());
        foreach (var line in lines)
        {
            var parts = line.Split(' ');
            var condition = parts.Length > 5
                ? new cond(parts[7] == ">" ? conditional.greater : conditional.less, long.Parse(parts[8]))
                : null;
            var inst = new accInst(condition, parts[3] == "+" ? accOp.add : accOp.subtract,
                parts[3] == "+" ? long.Parse(parts[4]) : long.Parse(parts[2]));
            instructions.Add(inst);
        }
    }

    internal override string Part1()
    {
        long acc = 2026;

        foreach (var inst in instructions)
        {
            if (inst.condition != null)
            {
                if (inst.condition.condition == conditional.greater && acc <= inst.condition.val)
                {
                    continue;
                }

                if (inst.condition.condition == conditional.less && acc >= inst.condition.val)
                {
                    continue;
                }
            }

            acc = inst.op switch
            {
                accOp.add => acc + inst.val,
                accOp.subtract => inst.val - acc,
                _ => throw new Exception("unhandled op")
            };
        }

        return $"Item 2026 location id: <+white>{acc}";
    }

    private readonly record struct Span(Int128 Min, Int128 Max, long Count);

    internal override string Part2()
    {
        List<Span> spans = [new(long.MinValue, long.MaxValue, 1)];

        foreach (var inst in instructions)
        {
            spans = Normalize(spans.SelectMany(s => Step(s, inst)));
        }

        var numLocations = spans.Where(s => s.Min <= 2026 && s.Max >= 2026).Sum(s => s.Count);

        return $"Location IDs that produce 2026: <+white>{numLocations}";
    }

    private static IEnumerable<Span> Step(Span s, accInst inst)
    {
        if (inst.condition == null)
        {
            yield return Apply(s, inst);
            yield break;
        }

        var runsAbove = inst.condition.condition == conditional.greater;
        var split = runsAbove ? inst.condition.val + 1 : inst.condition.val;
        var below = Clip(s, Int128.MinValue, split - 1);
        var above = Clip(s, split, Int128.MaxValue);
        var (running, skipped) = runsAbove ? (above, below) : (below, above);

        if (skipped is { } sk)
        {
            yield return sk;
        }

        if (running is { } r)
        {
            yield return Apply(r, inst);
        }
    }

    private static Span? Clip(Span s, Int128 min, Int128 max)
    {
        min = Int128.Max(min, s.Min);
        max = Int128.Min(max, s.Max);
        return min <= max ? s with { Min = min, Max = max } : null;
    }

    private static Span Apply(Span s, accInst inst)
    {
        return inst.op == accOp.add
            ? s with { Min = s.Min + inst.val, Max = s.Max + inst.val }
            : s with { Min = inst.val - s.Max, Max = inst.val - s.Min };
    }

    private static List<Span> Normalize(IEnumerable<Span> spans)
    {
        SortedDictionary<Int128, long> deltas = [];
        foreach (var s in spans)
        {
            deltas[s.Min] = deltas.GetValueOrDefault(s.Min) + s.Count;
            deltas[s.Max + 1] = deltas.GetValueOrDefault(s.Max + 1) - s.Count;
        }

        List<Span> result = [];
        long count = 0;
        Int128 start = 0;
        foreach (var (at, delta) in deltas)
        {
            if (delta == 0)
            {
                continue;
            }

            if (count != 0)
            {
                result.Add(new Span(start, at - 1, count));
            }

            count += delta;
            start = at;
        }

        return result;
    }
}