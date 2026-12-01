using aoc2026;

using var console = new Utf8Console();
using aoc2026.Timer t = new("Full program");

// IDEs and shells start us in different directories; inputs always belong in the gitignored folder at the repo root
for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
{
    if (File.Exists(Path.Combine(dir.FullName, "advent-of-code-2026.csproj")))
    {
        Directory.SetCurrentDirectory(dir.FullName);
        break;
    }
}

var types = System.Reflection.Assembly
             .GetExecutingAssembly()
             .GetTypes()
             .Where(ty => ty.IsSubclassOf(typeof(Day)) && !ty.IsAbstract && ty.Name != "DayTemplate")
             .OrderBy(ty => ty.Name, StringComparer.Ordinal).ToList();

bool runAll = false;
bool createDay = false;
bool openBrowser = true;
bool copyAnswer = true;
string? example = null;
bool? runPart1 = null;
bool? runPart2 = null;
List<string> desiredDays = [];
foreach (var arg in args)
{
    if (arg.Equals("-part1", StringComparison.CurrentCultureIgnoreCase))
    {
        runPart1 = true;
    }
    else if (arg.Equals("-part2", StringComparison.CurrentCultureIgnoreCase))
    {
        runPart2 = true;
    }
    else if (arg.Equals("new", StringComparison.OrdinalIgnoreCase))
    {
        createDay = true;
    }
    else if (arg.Equals("-noopen", StringComparison.OrdinalIgnoreCase))
    {
        openBrowser = false;
    }
    else if (arg.Equals("-nocopy", StringComparison.OrdinalIgnoreCase))
    {
        copyAnswer = false;
    }
    else if (arg.StartsWith("-example", StringComparison.OrdinalIgnoreCase) && arg["-example".Length..].All(char.IsAsciiDigit))
    {
        // -example, or -example2 and so on for puzzles with more than one
        example = $".{arg[1..].ToLowerInvariant()}";
    }
    else if (arg.Equals("all", StringComparison.CurrentCultureIgnoreCase))
    {
        runAll = true;
    }
    else
    {
        desiredDays.Add(arg);
    }
}

if (runPart1 != null || runPart2 != null)
{
    runPart1 ??= false;
    runPart2 ??= false;
}

if (!createDay && types.Count == 0 && (runAll || desiredDays.Count == 0))
{
    Logger.LogLine("<yellow>No days yet.<r> Run <cyan>dotnet run -- new 1<r> to get started.");
    t.Disabled = true;
    return;
}

if (runAll)
{
    desiredDays.Clear();
    foreach (var type in types)
    {
        desiredDays.Add(type.Name[^2..]);
    }
}

if (desiredDays.Count == 0)
{
    desiredDays.Add("");
}

aoc2026.Util.DotEnv.SetEnvironment();
var sessionVal = Environment.GetEnvironmentVariable("AOC_SESSION");
var year = Environment.GetEnvironmentVariable("AOC_YEAR");
if (string.IsNullOrEmpty(year))
{
    // was going to use the current year, but this solution is specifically designed for a certain year, so using that makes more sense.
    // don't forget your find/replace when copying this code for a new aoc year!
    //year = DateTime.Now.Year.ToString();
    year = "2026";
    System.Diagnostics.Debug.WriteLine($"No AOC_YEAR env var defined or set in .env file, so assuming year {year}");
}

if (createDay)
{
    t.Disabled = true;
    if (NewDay.GetDay(year, desiredDays.FirstOrDefault(x => x.Length > 0)) is not { } newDay)
    {
        return;
    }

    NewDay.CreateFile(newDay);
    NewDay.CreateExampleStubs(newDay);
    await DownloadInput(newDay);
    if (openBrowser && aoc2026.Util.SiteClient.IsUnlocked(year, newDay))
    {
        NewDay.OpenPuzzle(aoc2026.Util.SiteClient.PuzzleUrl(year, newDay));
    }

    return;
}

if (example != null)
{
    aoc2026.Util.Parsing.InputSuffix = example;
}
else
{
    foreach (var day in desiredDays)
    {
        var dayNum = GetDayNumFromArg(day);
        if (types.Any(x => x.Name == $"Day{dayNum:00}"))
        {
            await DownloadInput(dayNum);
        }
    }
}

List<DayResult> results = [];
foreach (var desiredDay in desiredDays)
{
    using Day? day = GetDayInstanceFromArg(desiredDay);
    if (day == null)
    {
        Logger.LogLine($"Unknown day <cyan>{desiredDay}<r>");
        continue;
    }

    string[] expected = [];
    if (example != null)
    {
        var exampleFile = Path.Combine("inputs", $"{day.GetDay()}{example}");
        if (!File.Exists($"{exampleFile}.txt") || string.IsNullOrWhiteSpace(File.ReadAllText($"{exampleFile}.txt")))
        {
            Logger.LogLine($"<yellow>No example for day {day.GetDayNum()}.<r> Save it as <cyan>{exampleFile}.txt<r>");
            continue;
        }

        // optional: part 1's answer on the first line, part 2's on the second
        if (File.Exists($"{exampleFile}.answers.txt"))
        {
            expected = File.ReadAllLines($"{exampleFile}.answers.txt");
        }
    }

    results.Add(day.Go(runPart1 ?? true, runPart2 ?? true, expected));
}

if (runAll && results.Count > 0)
{
    Summary.Print(results);
}
else if (copyAnswer && example == null && !aoc2026.Util.Parsing.ReadFromStdin && results.Count > 0)
{
    var last = results[^1];
    var (part, answer) = !string.IsNullOrEmpty(last.Part2?.Answer) ? (2, last.Part2.Answer) : (1, last.Part1?.Answer ?? "");

    // multi-line answers are drawings that have to be read by eye
    if (answer.Length > 0 && !answer.Contains('\n') && aoc2026.Util.Clipboard.TryCopy(answer))
    {
        Logger.LogLine($"<+black>Copied day {last.Day} part {part}'s answer to the clipboard.<r>");
    }
}

return;

async Task DownloadInput(int dayNum)
{
    if (File.Exists(Path.Combine("inputs", $"{dayNum:00}.txt")))
    {
        return;
    }

    if (string.IsNullOrEmpty(sessionVal))
    {
        System.Diagnostics.Debug.WriteLine("No AOC_SESSION env var defined or set in .env file, so automatic input downloading not available.");
        return;
    }

    if (!aoc2026.Util.SiteClient.IsUnlocked(year, dayNum))
    {
        Logger.LogLine($"<yellow>Day {dayNum} of {year} hasn't unlocked yet, so not downloading its input.<r>");
        return;
    }

    Logger.Log($"Downloading input for day {dayNum}...");
    try
    {
        await aoc2026.Util.RetrieveInput.Get(sessionVal, year, dayNum);
        Logger.LogLine("<green>done!<r>");
    }
    catch (Exception ex)
    {
        Logger.LogLine($"<red>failed!<r> {ex.Message}");
    }

    Logger.LogLine("");
}

Day? GetDayInstanceFromArg(string arg)
{
    var num = GetDayNumFromArg(arg);
    var typ = types.FirstOrDefault(x => x.Name == $"Day{num.ToString().PadLeft(2, '0')}");
    if (typ == null)
    {
        return null;
    }

    var day = (Day?)Activator.CreateInstance(typ);
    return day;
}

int GetDayNumFromArg(string arg)
{
    if (string.IsNullOrEmpty(arg))
    {
        arg = types.Last().ToString()[^2..];
    }

    return int.TryParse(arg, out var num) ? num : -1;
}
