namespace aoc2026;

internal class Day02 : Day
{
    private const string pattern = "roygbv";
    private string program = string.Empty;

    internal override void Parse()
    {
        program = Util.Parsing.ReadAllText(GetDay());
    }

    internal override string Part1()
    {
        int pos = 0;
        int traveled = 0;

        foreach (var inst in program)
        {
            var instPos = pattern.IndexOf(inst);
            var mod = Util.Math.Modulo(instPos - pos, pattern.Length);
            traveled += mod == 0 ? pattern.Length : mod;
            pos = instPos;
        }

        return $"Distance traveled: <+white>{traveled}";
    }

    internal override string Part2()
    {
        int pos = 0;
        int traveled = 0;
        int nextDist = pattern.Length;
        for (int i = 0; i < pattern.Length; i++)
        {
            var count = program.Count(pattern[pos]);
            pos = Util.Math.Modulo(pos - 1, pattern.Length);
            if (count == 0)
            {
                nextDist--;
                continue;
            }
            traveled += nextDist + ((count - 1) * pattern.Length);
            nextDist = pattern.Length - 1;
        }

        return $"Maximum distance traveled: <+white>{traveled}";
    }
}
