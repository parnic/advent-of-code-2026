using System.Diagnostics;

namespace aoc2026;

internal class Timer : IDisposable
{
    private readonly Stopwatch stopwatch = Stopwatch.StartNew();
    private readonly string? name;
    private bool stopped;
    public bool Disabled { get; set; }
    public TimeSpan Elapsed => stopwatch.Elapsed;

    public Timer(string? inName = null)
    {
        name = inName;
    }

    public void Stop()
    {
        if (stopped)
        {
            return;
        }

        stopwatch.Stop();
        stopped = true;
    }

    public void Dispose()
    {
        Stop();
        if (Disabled)
        {
            return;
        }

        var (elapsed, unit) = stopwatch.ConvertToHumanReadable();
        var color = GetColor(stopwatch.Elapsed);
        Logger.LogLine($"<cyan>{name}{(!string.IsNullOrEmpty(name) ? " t" : "T")}ook {color}{elapsed:N1}{unit}<r>");
    }

    internal static string GetColor(TimeSpan time) => time.TotalMilliseconds switch
    {
        < 10 => "<green>",
        < 250 => "<yellow>",
        _ => "<red>",
    };
}
