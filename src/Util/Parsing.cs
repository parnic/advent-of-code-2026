using System.Reflection;
using System.Text;

namespace aoc2026.Util;

public static class Parsing
{
    private static readonly char[] StripPreamble = { (char)8745, (char)9559, (char)9488, };
    private static readonly Encoding[] StripBOMsFromEncodings = { Encoding.UTF8, Encoding.Unicode, Encoding.BigEndianUnicode, };
    // set by -example, e.g. ".example" to read 03.example.txt in place of 03.txt
    internal static string InputSuffix { get; set; } = string.Empty;
    internal static bool ReadFromStdin { get; private set; }

    private static void ReadData(string inputName, Action<string> processor)
    {
        inputName += InputSuffix;
        if (InputSuffix.Length == 0 && Console.IsInputRedirected)
        {
            bool processedSomething = false;
            for (int i = 0; Console.In.ReadLine() is { } line; i++)
            {
                if (i == 0)
                {
                    if (line.AsSpan().StartsWith(StripPreamble))
                    {
                        line = line[StripPreamble.Length..];
                    }
                    else
                    {
                        foreach (var encoding in StripBOMsFromEncodings)
                        {
                            if (line.StartsWith(encoding.GetString(encoding.GetPreamble()), StringComparison.Ordinal))
                            {
                                line = line.Replace(encoding.GetString(encoding.GetPreamble()), "", StringComparison.Ordinal);
                            }
                        }
                    }
                }
                processor(line);
                if (!string.IsNullOrEmpty(line))
                {
                    processedSomething = true;
                }
            }

            if (processedSomething)
            {
                ReadFromStdin = true;
                return;
            }
        }

        var filename = Path.Combine("inputs", $"{inputName}.txt");
        if (File.Exists(filename))
        {
            if (Directory.Exists(Path.GetDirectoryName(filename)!) && File.Exists(filename))
            {
                foreach (var line in File.ReadLines(filename))
                {
                    processor(line);
                }

                return;
            }
        }

        // typeof(Logger) is not technically correct since what we need is the "default namespace,"
        // but "default namespace" is a Project File concept, not a C#/.NET concept, so it's not
        // accessible at runtime. instead, we assume Logger is also part of the "default namespace"
        var resourceName = $"{typeof(Logger).Namespace}.inputs.{inputName}.txt";
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            Logger.LogErrorLine($"Unable to find file or resource matching requested input {inputName}.");
            Logger.LogErrorLine("Do you have a .env file with an AOC_SESSION=... line containing your session cookie?");
            return;
        }

        using StreamReader reader = new(stream);
        while (reader.ReadLine() is { } readLine)
        {
            processor(readLine);
        }
    }

    internal static string ReadAllText(string filename)
    {
        StringBuilder sb = new();
        ReadData(filename, (line) => sb.AppendLine(line));
        return sb.ToString().TrimEnd('\r', '\n');
    }

    internal static IEnumerable<string> ReadAllLines(string filename)
    {
        List<string> lines = new();
        ReadData(filename, (line) => lines.Add(line));
        return lines;
    }

    internal static IEnumerable<long> ReadAllLinesAsInts(string filename)
    {
        return ReadAllLines(filename).Select(long.Parse);
    }
}