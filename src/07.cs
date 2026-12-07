using System.Numerics;
using aoc2026.Util;

namespace aoc2026;

internal class Day07 : Day
{
    private class pointData
    {
        public ivec2? loc;
        public List<(string, ivec2)> offset = [];
        public List<(string, string, Func<string, string, bool>)> between = [];
    }

    private readonly Dictionary<string, pointData> points = [];

    // every instruction as a linear equation: sum(coeff * location) = rhs
    private readonly List<(Dictionary<string, long> terms, ivec2 rhs)> equations = [];

    private void AddEquation(ivec2 rhs, params (string name, long coeff)[] terms)
    {
        var merged = new Dictionary<string, long>();
        foreach (var (name, coeff) in terms)
        {
            merged[name] = merged.GetValueOrDefault(name) + coeff;
        }

        equations.Add((merged, rhs));
    }

    internal override void Parse()
    {
        var lines = Parsing.ReadAllLines(GetDay());
        foreach (var line in lines)
        {
            var parts = line.Split(" is ");
            if (parts[1].StartsWith("at "))
            {
                var loc = ivec2.Parse(parts[1]["at ".Length..]);
                AddEquation(loc, (parts[0], 1));
                if (!points.TryAdd(parts[0], new pointData
                    {
                        loc = loc
                    }))
                {
                    points[parts[0]].loc = loc;
                }
            }
            else if (parts[1].Contains(" from "))
            {
                var fromParts = parts[1].Split(" from ");
                var vec = ivec2.Parse(fromParts[0]);
                AddEquation(vec, (parts[0], 1), (fromParts[1], -1));
                var addFrom = (string src, string target, ivec2 pos) =>
                {
                    var off = (target, pos);
                    if (!points.TryAdd(src, new pointData
                        {
                            offset = [off]
                        }))
                    {
                        points[src].offset.Add(off);
                    }
                };
                addFrom(parts[0], fromParts[1], vec);
                addFrom(fromParts[1], parts[0], -vec);
            }
            else if (parts[1].StartsWith("between "))
            {
                var between = parts[1]["between ".Length..].Split(" and ");
                AddEquation(ivec2.ZERO, (parts[0], 2), (between[0], -1), (between[1], -1));
                var addBetween = (string pt1, string pt2, string pt3, Func<ivec2> f) =>
                {
                    (string, string, Func<string, string, bool>) bt = (pt2, pt3, (a, b) =>
                    {
                        if (!points[a].loc.HasValue || !points[b].loc.HasValue)
                        {
                            return false;
                        }

                        points[pt1].loc = f();
                        return true;
                    });
                    if (!points.TryAdd(pt1, new pointData
                        {
                            between = [bt]
                        }))
                    {
                        points[pt1].between.Add(bt);
                    }
                };
                addBetween(parts[0], between[0], between[1],
                    () => points[between[0]].loc!.Value +
                          (points[between[1]].loc!.Value - points[between[0]].loc!.Value) / 2);
                addBetween(between[0], parts[0], between[1],
                    () => 2 * points[parts[0]].loc!.Value - points[between[1]].loc!.Value);
                addBetween(between[1], parts[0], between[0],
                    () => 2 * points[parts[0]].loc!.Value - points[between[0]].loc!.Value);
            }
        }
    }

    private void ResolvePoints()
    {
        bool progress;
        do
        {
            progress = false;
            foreach (var pt in points.Values)
            {
                if (pt.loc.HasValue)
                {
                    continue;
                }

                // each 'between' entry checks its own two inputs and assigns loc if it can
                if (pt.between.Any(bt => bt.Item3(bt.Item1, bt.Item2)))
                {
                    progress = true;
                    continue;
                }

                // any single offset from a known point is enough
                foreach (var (src, off) in pt.offset)
                {
                    if (points.TryGetValue(src, out var srcPt) && srcPt.loc.HasValue)
                    {
                        pt.loc = srcPt.loc.Value + off;
                        progress = true;
                        break;
                    }
                }
            }
        } while (progress);
    }

    internal override string Part1()
    {
        ResolvePoints();
        return $"Coordinates of SHOVEL: <+white>{points["SHOVEL"].loc}";
    }

    private sealed class Row(Dictionary<int, BigInteger> coeffs, BigInteger x, BigInteger y)
    {
        public Dictionary<int, BigInteger> coeffs = coeffs;
        public BigInteger x = x;
        public BigInteger y = y;

        // this = this * a - other * b, then reduce by the gcd so numbers stay small
        public void Combine(BigInteger a, Row other, BigInteger b)
        {
            var result = new Dictionary<int, BigInteger>();
            foreach (var col in coeffs.Keys.Union(other.coeffs.Keys))
            {
                var v = coeffs.GetValueOrDefault(col) * a - other.coeffs.GetValueOrDefault(col) * b;
                if (!v.IsZero)
                {
                    result[col] = v;
                }
            }

            coeffs = result;
            x = x * a - other.x * b;
            y = y * a - other.y * b;

            var g = coeffs.Values.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor);
            g = BigInteger.GreatestCommonDivisor(g, BigInteger.GreatestCommonDivisor(x, y));
            if (g > 1)
            {
                coeffs = coeffs.ToDictionary(kv => kv.Key, kv => kv.Value / g);
                x /= g;
                y /= g;
            }
        }
    }

    internal override string Part2()
    {
        const string target = "X";
        ResolvePoints();
        if (points[target].loc is { } known)
        {
            return $"Coordinates of X: <+white>{known}";
        }

        // build a linear system over the points propagation couldn't place, with known locations moved to the
        // right-hand side. x and y share the same coefficients, so each row carries both right-hand sides.
        var unknownIdx = new Dictionary<string, int>();
        var rows = new List<Row>();
        foreach (var (terms, rhs) in equations)
        {
            var coeffs = new Dictionary<int, BigInteger>();
            BigInteger x = rhs.x;
            BigInteger y = rhs.y;
            foreach (var (name, coeff) in terms)
            {
                if (coeff == 0)
                {
                    continue;
                }

                if (points[name].loc is { } loc)
                {
                    x -= coeff * loc.x;
                    y -= coeff * loc.y;
                }
                else
                {
                    if (!unknownIdx.TryGetValue(name, out var idx))
                    {
                        idx = unknownIdx.Count;
                        unknownIdx[name] = idx;
                    }

                    coeffs[idx] = coeff;
                }
            }

            if (coeffs.Count > 0)
            {
                rows.Add(new Row(coeffs, x, y));
            }
        }

        // Gauss-Jordan elimination with exact integer arithmetic: each pivot column appears only in its own pivot row
        var pivots = new Dictionary<int, Row>();
        foreach (var row in rows)
        {
            foreach (var col in row.coeffs.Keys.Where(pivots.ContainsKey).ToList())
            {
                var pivot = pivots[col];
                row.Combine(pivot.coeffs[col], pivot, row.coeffs[col]);
            }

            if (row.coeffs.Count == 0)
            {
                continue;
            }

            var newCol = row.coeffs.MinBy(kv => BigInteger.Abs(kv.Value)).Key;
            foreach (var other in pivots.Values.Where(r => r.coeffs.ContainsKey(newCol)))
            {
                other.Combine(row.coeffs[newCol], row, other.coeffs[newCol]);
            }

            pivots[newCol] = row;
        }

        if (!pivots.TryGetValue(unknownIdx[target], out var solved) || solved.coeffs.Count != 1)
        {
            throw new Exception($"{target} is not uniquely determined by the instructions");
        }

        var c = solved.coeffs[unknownIdx[target]];
        if (!(solved.x % c).IsZero || !(solved.y % c).IsZero)
        {
            throw new Exception($"{target} doesn't land on integer coordinates");
        }

        return $"Coordinates of X: <+white>{new ivec2((long)(solved.x / c), (long)(solved.y / c))}";
    }
}