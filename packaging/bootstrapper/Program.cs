using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace NotchX.Setup;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        string? tempDirectory = null;
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            using var resource = assembly.GetManifestResourceStream("NotchX.CoreSetup.exe");
            if (resource is null) return 2;

            tempDirectory = Path.Combine(Path.GetTempPath(), "NotchX-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDirectory);
            var coreInstaller = Path.Combine(tempDirectory, "NotchX-CoreSetup.exe");
            using (var output = File.Create(coreInstaller)) resource.CopyTo(output);

            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = coreInstaller,
                Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-",
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
            });
            if (process is null) return 3;
            process.WaitForExit();
            return process.ExitCode;
        }
        catch
        {
            return 1;
        }
        finally
        {
            if (tempDirectory is not null)
            {
                try { Directory.Delete(tempDirectory, recursive: true); }
                catch { }
            }
        }
    }
}
