namespace aoc2026.Util;

internal static class RetrieveInput
{
    internal static async Task Get(string session, string year, int day)
    {
        var inputContents = await SiteClient.Get($"{SiteClient.PuzzleUrl(year, day)}/input", session, Path.Combine("inputs", $".{day:00}.attempt"));
        File.WriteAllText(Path.Combine("inputs", $"{day.ToString().PadLeft(2, '0')}.txt"), inputContents);
    }
}
