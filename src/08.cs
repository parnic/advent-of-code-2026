using System.Text;
using aoc2026.Util;
using Math = System.Math;

namespace aoc2026;

internal class Day08 : Day
{
    private string seed = "";
    private int start;
    private int length;

    internal override void Parse()
    {
        var lines = Parsing.ReadAllLines(GetDay()).ToList();
        seed = lines[0].Split(": ")[1];
        start = int.Parse(lines[1].Split(": ")[1]);
        length = int.Parse(lines[2].Split(": ")[1]);
    }

    internal override string Part1()
    {
        var ext = seed;
        for (var step = 0; ext.Length < start + length; step++)
        {
            ext += new string(ext[step..(step + step + 1)].Reverse().ToArray());
        }

        var startIdx = start - 1;
        var password = ext[startIdx..(startIdx + length)];
        return $"Password: <+white>{password}";
    }

    internal override string Part2()
    {
        var startIdx = start + 100000000000000 - 1;
        var sb = new StringBuilder(length);
        for (var idx = startIdx; idx < startIdx + length; idx++)
        {
            sb.Append(CharAt(idx));
        }

        return $"Long password: <+white>{sb}";
    }

    private char CharAt(long idx)
    {
        while (idx >= seed.Length)
        {
            idx = SourceOf(idx);
        }

        return seed[(int)idx];
    }

    // Step k writes positions k-1 through 2k-2 in reverse, so a chunk's first letter came from the window's last.
    private long SourceOf(long idx)
    {
        var step = StepThatWrote(idx);
        var offset = idx - LengthAfter(step - 1);
        return 2 * step - 2 - offset;
    }

    private long StepThatWrote(long idx)
    {
        var step = (long)Math.Sqrt(2.0 * (idx - seed.Length));
        while (LengthAfter(step) <= idx)
        {
            step++;
        }

        while (LengthAfter(step - 1) > idx)
        {
            step--;
        }

        return step;
    }

    private long LengthAfter(long step)
    {
        return seed.Length + step * (step + 1) / 2;
    }
}