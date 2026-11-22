#!/usr/bin/env dotnet
#:property PublishAot=false
#:include ../src/Logger.cs
#:include ../src/Util/DotEnv.cs
#:include ../src/Util/SiteClient.cs

// Fetches a puzzle's description into the gitignored puzzles/ folder.
//
//     dotnet run --file tools/puzzle.cs -- <day> [--refresh] [--year <year>]
//
// This is deliberately separate from the main project so that it works while a day doesn't compile.
// Only the <article> blocks are saved, so solved answers shown on the page are never written out.

using System.Net;
using System.Text.RegularExpressions;
using aoc2026.Util;

const int DefaultYear = 2026;
const string Usage = "usage: dotnet run --file tools/puzzle.cs -- <day> [--refresh] [--year <year>]";

int day = 0;
int year = DefaultYear;
bool refresh = false;
for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--refresh")
    {
        refresh = true;
    }
    else if (args[i] == "--year" && i + 1 < args.Length && int.TryParse(args[i + 1], out year))
    {
        i++;
    }
    else if (day != 0 || !int.TryParse(args[i], out day))
    {
        return Fail(Usage);
    }
}

if (day is < 1 or > 25 || year is < 2015 or > 9998)
{
    return Fail(Usage);
}

var toolDir = AppContext.GetData("EntryPointFileDirectoryPath") as string;
if (toolDir is null)
{
    return Fail(Usage);
}

var root = Path.GetDirectoryName(toolDir)!;
var cacheDir = Path.Combine(root, "puzzles");
var cacheFile = Path.Combine(cacheDir, $"{year}-{day:00}.md");
if (!refresh && File.Exists(cacheFile))
{
    Console.WriteLine($"cached: {cacheFile} (use --refresh after solving part 1 to get part 2)");
    return 0;
}

DotEnv.SetEnvironment(root);

// only whether they're set, never the values
Console.WriteLine($"cookie: {Describe("AOC_SESSION")}, contact: {Describe("AOC_CONTACT")}");

var yearText = year.ToString();
if (!SiteClient.IsUnlocked(yearText, day))
{
    return Fail($"{year} day {day} is locked until {SiteClient.UnlocksAt(yearText, day):yyyy-MM-dd HH:mm zzz}; no request was made.");
}

string html;
try
{
    html = await SiteClient.Get(
        SiteClient.PuzzleUrl(yearText, day),
        Environment.GetEnvironmentVariable("AOC_SESSION"),
        Path.Combine(cacheDir, $".{year}-{day:00}.attempt"));
}
catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
{
    return Fail($"download failed: {ex.Message}");
}

var articles = Regex.Matches(html, @"<article class=""day-desc"">(.*?)</article>", RegexOptions.Singleline);
if (articles.Count == 0)
{
    return Fail("No puzzle found on the page; the site's markup may have changed.");
}

// a logged-out response only has part 1, so don't let an expired cookie clobber a copy that has part 2
var loggedIn = !html.Contains("/auth/login", StringComparison.Ordinal);
if (!loggedIn && File.Exists(cacheFile))
{
    return Fail("Not logged in (AOC_SESSION is missing or invalid), so the cached copy was left alone.");
}

var parts = articles.Select(article => ToMarkdown(article.Groups[1].Value));
File.WriteAllText(cacheFile, string.Join("\n\n", parts) + "\n");
Console.WriteLine($"saved: {cacheFile} (parts: {articles.Count}, logged in: {(loggedIn ? "yes" : "no, so part 1 only")})");
return 0;

string Describe(string key) => string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)) ? "not set" : "set";

int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}

static string ToMarkdown(string html)
{
    // set code blocks aside so that the inline rules below don't alter examples, where whitespace matters
    List<string> blocks = [];
    var text = Regex.Replace(html, "<pre><code>(.*?)</code></pre>", match =>
    {
        var code = Regex.Replace(match.Groups[1].Value, "<[^>]+>", "").TrimEnd('\n');
        blocks.Add($"\n```\n{code}\n```\n");
        return $"\u0001{blocks.Count - 1}\u0001";
    }, RegexOptions.Singleline);

    text = Regex.Replace(text, "<h2[^>]*>(.*?)</h2>", "## $1\n\n", RegexOptions.Singleline);
    text = Regex.Replace(text, @"<a [^>]*href=""([^""]*)""[^>]*>(.*?)</a>", "[$2]($1)", RegexOptions.Singleline);
    text = Regex.Replace(text, "</?code>", "`");
    text = Regex.Replace(text, "</?em[^>]*>", "**");
    text = text.Replace("<li>", "- ", StringComparison.Ordinal).Replace("</p>", "\n", StringComparison.Ordinal);
    text = Regex.Replace(text, "<[^>]+>", "").Trim();
    text = Regex.Replace(text, "\u0001([0-9]+)\u0001", match => blocks[int.Parse(match.Groups[1].Value)]);

    return WebUtility.HtmlDecode(text);
}
