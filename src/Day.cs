namespace aoc2026;

internal abstract class Day : IDisposable
{
    public void Dispose()
    {
        Logger.LogLine("");
    }

    internal DayResult Go(bool runPart1, bool runPart2, string[] expected)
    {
        Logger.LogLine($"<reverse>{GetType().Name}<r>");

        TimeSpan parseTime;
        using (var stopwatch = new Timer("Parsing"))
        {
            Parse();
            stopwatch.Stop();
            parseTime = stopwatch.Elapsed;
        }

        var part1 = runPart1 ? RunPart(1, Part1, expected.ElementAtOrDefault(0)) : null;
        var part2 = runPart2 ? RunPart(2, Part2, expected.ElementAtOrDefault(1)) : null;
        return new DayResult(GetDayNum(), parseTime, part1, part2);
    }

    private static PartResult? RunPart(int num, Func<string> part, string? expected)
    {
        using var stopwatch = new Timer();
        var response = part();
        stopwatch.Stop();
        if (string.IsNullOrEmpty(response))
        {
            stopwatch.Disabled = true;
            return null;
        }

        var answer = PartResult.ExtractAnswer(response);
        var verdict = "";
        if (!string.IsNullOrWhiteSpace(expected))
        {
            verdict = answer == expected.Trim() ? " <green>✓<r>" : $" <red>✗ expected {expected.Trim()}<r>";
        }

        Logger.LogLine($"<+black>> part{num}: {response}<r>{verdict}");
        return new PartResult(answer, stopwatch.Elapsed);
    }

    internal int GetDayNum()
    {
        if (int.TryParse(GetType().Name["Day".Length..], out int dayNum))
        {
            return dayNum;
        }

        return -1;
    }

    internal string GetDay() => $"{GetDayNum():00}";

    internal virtual void Parse() { }
    internal virtual string Part1() { return string.Empty; }
    internal virtual string Part2() { return string.Empty; }
}
