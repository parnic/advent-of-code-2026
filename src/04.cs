using aoc2026.Util;

namespace aoc2026;

internal class Day04 : Day
{
    private List<string> barcodes = [];

    internal override void Parse()
    {
        barcodes = [.. Parsing.ReadAllLines(GetDay())];
    }

    private int GetNumInstructions(string code)
    {
        for (var chunkSize = 1; chunkSize <= code.Length; chunkSize++)
        {
            var valid = true;
            for (var j = 0; j < chunkSize && valid; j++)
            {
                var ch = '?';
                for (var i = j; i < code.Length && valid; i += chunkSize)
                {
                    if (ch == '?')
                    {
                        ch = code[i];
                    }

                    if (code[i] != ch && code[i] != '?')
                    {
                        valid = false;
                    }
                }
            }

            if (valid)
            {
                return chunkSize;
            }
        }

        throw new Exception($"Did not find a valid solution to code {code}");
    }

    internal override string Part1()
    {
        var instructions = barcodes.Sum(GetNumInstructions);
        return $"Total required instructions: <+white>{instructions}";
    }

    internal override string Part2()
    {
        var code = string.Concat(barcodes);
        var instructions = GetNumInstructions(code);
        return $"Fewest instructions for mega code: <+white>{instructions}";
    }
}