using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace aoc2026.Util;

internal static class Clipboard
{
    internal static bool TryCopy(string text)
    {
        var tool = OperatingSystem.IsWindows() ? "clip.exe" : OperatingSystem.IsMacOS() ? "pbcopy" : "wl-copy";
        try
        {
            ProcessStartInfo info = new(tool)
            {
                RedirectStandardInput = true,
                StandardInputEncoding = new UTF8Encoding(false),
                UseShellExecute = false,
            };
            using var process = Process.Start(info);
            if (process == null)
            {
                return false;
            }

            process.StandardInput.Write(text);
            process.StandardInput.Close();
            return process.WaitForExit(2000) && process.ExitCode == 0;
        }
        catch (Exception ex) when (ex is Win32Exception or IOException)
        {
            return false;
        }
    }
}
