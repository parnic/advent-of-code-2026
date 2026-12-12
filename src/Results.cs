using System.Text.RegularExpressions;

namespace aoc2026;

internal record DayResult(int Day, TimeSpan ParseTime, PartResult? Part1, PartResult? Part2)
{
    internal TimeSpan Total => ParseTime + (Part1?.Elapsed ?? default) + (Part2?.Elapsed ?? default);
}

internal record PartResult(string Answer, TimeSpan Elapsed)
{
    // the answer is whatever follows the last <+white>, up to the next color tag
    internal static string ExtractAnswer(string response)
    {
        const string marker = "<+white>";
        var start = response.LastIndexOf(marker, StringComparison.OrdinalIgnoreCase);
        return start < 0 ? string.Empty : Regex.Split(response[(start + marker.Length)..], @"<\+?[a-zA-Z]+>")[0].Trim();
    }
}
