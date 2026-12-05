using System.Diagnostics;

namespace aoc2026;

internal class Day05 : Day
{
    private Dictionary<string, Func<int, int>> buttons = [];

    internal override void Parse()
    {
        var input = Util.Parsing.ReadAllText(GetDay());
        foreach (var btn in input.Split(' '))
        {
            var inner = btn.Trim('[', ']');
            if (inner.StartsWith('*'))
            {
                var mult = int.Parse(inner[1..]);
                buttons.Add(inner, i => i * mult);
            }
            else if (inner.StartsWith('/'))
            {
                var div = int.Parse(inner[1..]);
                buttons.Add(inner, i => i / div);
            }
            else if (inner.Contains("->"))
            {
                var sides = inner.Split("->");
                Debug.Assert(sides.Length == 2);
                buttons.Add(inner, i => int.Parse(i.ToString().Replace(sides[0], sides[1])));
            }
            else switch (inner)
            {
                case "oct":
                    buttons.Add(inner, i => int.Parse(Convert.ToString(i, 8)));
                    break;
                case "bksp":
                    buttons.Add(inner, i => i / 10);
                    break;
                default:
                    buttons.Add(inner, i => i * 10 + int.Parse(inner));
                    break;
            }
        }
    }

    private void Populate(Queue<(Func<int, int>, int, int)> presses, int currVal, int numPresses = 0)
    {
        foreach (var btn in buttons)
        {
            presses.Enqueue((btn.Value, currVal, numPresses + 1));
        }
    }

    internal override string Part1()
    {
        HashSet<int> reachableNums = [0];
        Queue<(Func<int, int>, int, int)> presses = [];
        Populate(presses, 0);
        while (presses.TryDequeue(out (Func<int, int> value, int currVal, int numPresses) press))
        {
            var val = press.value(press.currVal);
            reachableNums.Add(val);
            if (press.numPresses < 3)
            {
                Populate(presses, val, press.numPresses);
            }
        }

        return $"Sum of numbers reachable with <= 3 presses: <+white>{reachableNums.Sum()}";
    }

    internal override string Part2()
    {
        var seen = new bool[10000];
        seen[0] = true;
        int total = 0;
        var q = new Queue<int>();
        q.Enqueue(0);
        while (q.TryDequeue(out int cur))
        {
            foreach (var f in buttons.Values)
            {
                var val = f(cur);
                if (val >= 10000 || seen[val])
                {
                    continue;
                }

                seen[val] = true;
                total += val;
                q.Enqueue(val);
            }
        }

        return $"Sum of every reachable number: <+white>{total}";
    }
}
