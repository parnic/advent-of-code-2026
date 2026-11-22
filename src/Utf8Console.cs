using System.Text;

namespace aoc2026;

// the default Windows code page can't draw the check, cross and star characters
internal sealed class Utf8Console : IDisposable
{
    private readonly Encoding original = Console.OutputEncoding;

    public Utf8Console()
    {
        Console.OutputEncoding = new UTF8Encoding(false);
    }

    public void Dispose()
    {
        Console.OutputEncoding = original;
    }
}
