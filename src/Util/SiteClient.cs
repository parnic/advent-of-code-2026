using System.Net;

namespace aoc2026.Util;

// Everything that requests pages from adventofcode.com goes through here. tools/puzzle.cs includes this file too.
internal static class SiteClient
{
    private const string BaseUrl = "https://adventofcode.com";
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMinutes(1);

    internal static string PuzzleUrl(string year, int day) => $"{BaseUrl}/{year}/day/{day}";

    // puzzles unlock at midnight UTC-5
    internal static DateTimeOffset UnlocksAt(string year, int day) => new(int.Parse(year), 12, day, 0, 0, 0, TimeSpan.FromHours(-5));

    internal static bool IsUnlocked(string year, int day) => day is >= 1 and <= 25 && DateTimeOffset.UtcNow >= UnlocksAt(year, day);

    // the site asks automated tools to be gentle and to say who is running them
    internal static async Task<string> Get(string url, string? session, string attemptFile)
    {
        var contact = Environment.GetEnvironmentVariable("AOC_CONTACT");
        if (string.IsNullOrWhiteSpace(contact))
        {
            throw new InvalidOperationException("AOC_CONTACT isn't set in .env. The site's automation guidelines require contact info, so no request was made.");
        }

        // checked here because CookieException includes the cookie's value in its message
        if (!string.IsNullOrEmpty(session) && !session.All(char.IsAsciiHexDigit))
        {
            throw new InvalidOperationException("AOC_SESSION should be only the hex cookie value, without quotes or a session= prefix.");
        }

        if (File.Exists(attemptFile) && DateTime.UtcNow - File.GetLastWriteTimeUtc(attemptFile) < RetryDelay)
        {
            throw new InvalidOperationException("Already tried within the last minute, so not asking the site again yet.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(attemptFile)!);
        File.WriteAllText(attemptFile, "");

        var cookies = new CookieContainer();
        if (!string.IsNullOrEmpty(session))
        {
            cookies.Add(new Uri(BaseUrl), new Cookie("session", session));
        }

        using var handler = new HttpClientHandler();
        handler.CookieContainer = cookies;
        using var client = new HttpClient(handler);
        client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", $"personal-aoc-client/1.0 ({contact})");

        return await client.GetStringAsync(url);
    }
}
