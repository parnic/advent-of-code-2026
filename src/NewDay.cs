using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace aoc2026;

internal static class NewDay
{
    // past this, "today" probably isn't a puzzle day, so make the user say which day they mean
    private const int LastAutomaticDay = 12;

    internal static int? GetDay(string year, string? arg)
    {
        if (arg != null)
        {
            if (int.TryParse(arg, out var day) && day is >= 1 and <= 25)
            {
                return day;
            }

            Logger.LogLine($"<red>{arg} isn't a valid day.<r>");
            return null;
        }

        var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(-5));
        if (now.Year.ToString() == year && now.Month == 12 && now.Day <= LastAutomaticDay)
        {
            return now.Day;
        }

        Logger.LogLine("<yellow>Can't tell which day you want.<r> Say which one, for example: dotnet run -- new 1");
        return null;
    }

    internal static void CreateFile(int day)
    {
        var path = Path.Combine("src", $"{day:00}.cs");
        if (File.Exists(path))
        {
            Logger.LogLine($"<cyan>{path}<r> already exists, leaving it alone.");
            return;
        }

        var source = File.ReadAllText(Path.Combine("src", "Template.cs")).Replace("DayTemplate", $"Day{day:00}", StringComparison.Ordinal);
        File.WriteAllText(path, source, new UTF8Encoding(true));
        Logger.LogLine($"<green>Created {path}<r>");
    }

    // empty files to paste the puzzle's example into: input in NN.example.txt, part 1's answer on the first line of
    // NN.example.answers.txt and part 2's on the second
    internal static void CreateExampleStubs(int day)
    {
        Directory.CreateDirectory("inputs");
        foreach (var (name, contents) in new[] { ($"{day:00}.example.txt", ""), ($"{day:00}.example.answers.txt", Environment.NewLine) })
        {
            var path = Path.Combine("inputs", name);
            if (File.Exists(path))
            {
                continue;
            }

            File.WriteAllText(path, contents);
            Logger.LogLine($"<green>Created {path}<r>");
        }
    }

    internal static void OpenPuzzle(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })?.Dispose();
        }
        catch (Win32Exception)
        {
            Logger.LogLine($"Couldn't open a browser. The puzzle is at {url}");
        }
    }
}