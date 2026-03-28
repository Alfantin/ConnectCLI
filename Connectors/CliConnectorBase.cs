using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace ConnectCLI;

internal abstract class CliConnectorBase
{
    public async Task<string> AskAsync(string prompt)
    {
        var (fileName, arguments) = BuildCommand(prompt);
        var (exitCode, stdout, stderr) = await RunProcess(fileName, arguments);
        return ParseResponse(exitCode, stdout, stderr);
    }

    protected abstract (string fileName, IReadOnlyList<string> arguments) BuildCommand(string prompt);

    protected virtual string ParseResponse(int exitCode, string stdout, string stderr)
    {
        if (!string.IsNullOrWhiteSpace(stdout))
        {
            return stdout;
        }

        if (!string.IsNullOrWhiteSpace(stderr))
        {
            return stderr;
        }

        return exitCode == 0 ? string.Empty : "CLI failed without output.";
    }

    private static async Task<(int exitCode, string stdout, string stderr)> RunProcess(string fileName, IReadOnlyList<string> arguments)
    {
        if (OperatingSystem.IsWindows())
        {
            var psCommand = BuildPowerShellCommand(fileName, arguments);
            return await RunProcessCore("powershell", ["-NoLogo", "-Command", psCommand]);
        }

        try
        {
            return await RunProcessCore(fileName, arguments);
        }
        catch (Win32Exception) when (OperatingSystem.IsWindows())
        {
            var psCommand = BuildPowerShellCommand(fileName, arguments);
            return await RunProcessCore("powershell", ["-NoLogo", "-Command", psCommand]);
        }
    }

    private static async Task<(int exitCode, string stdout, string stderr)> RunProcessCore(string fileName, IReadOnlyList<string> arguments)
    {
        var psi = new ProcessStartInfo(fileName)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        foreach (var arg in arguments)
        {
            psi.ArgumentList.Add(arg);
        }

        using var process = new Process { StartInfo = psi };
        process.Start();

        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();
        var stdout = await stdoutTask;
        var stderr = await stderrTask;

        return (process.ExitCode, stdout, stderr);
    }

    private static string BuildPowerShellCommand(string fileName, IReadOnlyList<string> arguments)
    {
        static string Quote(string value) => "'" + value.Replace("'", "''") + "'";

        var parts = new List<string> { "&", Quote(fileName) };
        foreach (var arg in arguments)
        {
            parts.Add(Quote(arg));
        }

        return string.Join(" ", parts);
    }
}
