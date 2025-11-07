using System.Diagnostics;

namespace Clean_Full;

/// <summary>
/// Führt den 'dotnet clean' Befehl aus
/// </summary>
internal class DotnetCleanRunner
{
    public async Task<int> RunAsync(string workingDirectory, string arguments)
    {
        try
        {
            var processStartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = string.IsNullOrEmpty(arguments) ? "clean" : $"clean {arguments}",
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(processStartInfo);
            
            if (process == null)
            {
                return 1;
            }

            // Zeige die Ausgabe in Echtzeit
            var outputTask = Task.Run(async () =>
            {
                while (!process.StandardOutput.EndOfStream)
                {
                    var line = await process.StandardOutput.ReadLineAsync();
                    if (!string.IsNullOrEmpty(line))
                    {
                        Console.WriteLine($"  {line}");
                    }
                }
            });

            var errorTask = Task.Run(async () =>
            {
                while (!process.StandardError.EndOfStream)
                {
                    var line = await process.StandardError.ReadLineAsync();
                    if (!string.IsNullOrEmpty(line))
                    {
                        ConsoleHelper.WriteWarning($"  {line}");
                    }
                }
            });

            await Task.WhenAll(outputTask, errorTask);
            await process.WaitForExitAsync();

            return process.ExitCode;
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteError($"[FEHLER] Fehler beim Ausfuehren von 'dotnet clean': {ex.Message}");
            return 1;
        }
    }
}
