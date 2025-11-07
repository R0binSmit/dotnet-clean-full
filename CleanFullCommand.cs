namespace Clean_Full;

/// <summary>
/// Hauptlogik für den Clean-Full Command
/// </summary>
internal class CleanFullCommand
{
    private readonly DirectoryCleanupService _cleanupService;
    private readonly DotnetCleanRunner _cleanRunner;

    public CleanFullCommand()
    {
        _cleanupService = new DirectoryCleanupService();
        _cleanRunner = new DotnetCleanRunner();
    }

    public async Task<int> ExecuteAsync(string[] args)
    {
        ConsoleHelper.WriteHeader();

        // Prüfe auf Hilfe-Parameter
        if (ShouldShowHelp(args))
        {
            HelpDisplay.Show();
            return 0;
        }

        var workingDirectory = Directory.GetCurrentDirectory();
        var cleanArgs = string.Join(" ", args);

        DisplayExecutionInfo(workingDirectory, cleanArgs);

        // 1. Erste Bereinigung: Lösche bin/obj Ordner
        await PerformInitialCleanup();

        // 2. Führe dotnet clean aus
        var cleanResult = await RunDotnetClean(workingDirectory, cleanArgs);

        // 3. Abschließende Bereinigung
        await PerformFinalCleanup();

        ConsoleHelper.WriteSection("Clean-Full abgeschlossen!");
        Console.WriteLine();

        return cleanResult;
    }

    private bool ShouldShowHelp(string[] args)
    {
        return args.Contains("--help") || args.Contains("-h");
    }

    private void DisplayExecutionInfo(string workingDirectory, string cleanArgs)
    {
        ConsoleHelper.WriteInfo($"Arbeitsverzeichnis: {workingDirectory}");
        
        if (!string.IsNullOrEmpty(cleanArgs))
        {
            ConsoleHelper.WriteInfo($"Parameter: {cleanArgs}");
        }
        
        Console.WriteLine();
    }

    private async Task PerformInitialCleanup()
    {
        ConsoleHelper.WriteInfo("Loesche bin/obj Ordner...");
        
        var deletedFolders = await Task.Run(() => 
            _cleanupService.DeleteBinObjFolders(Directory.GetCurrentDirectory()));

        if (deletedFolders > 0)
        {
            ConsoleHelper.WriteSuccess($"[OK] {deletedFolders} Ordner erfolgreich geloescht");
        }
        else
        {
            ConsoleHelper.WriteInfo("[INFO] Keine bin/obj Ordner gefunden");
        }
    }

    private async Task<int> RunDotnetClean(string workingDirectory, string arguments)
    {
        ConsoleHelper.WriteSection("Fuehre 'dotnet clean' aus...");
        
        var cleanResult = await _cleanRunner.RunAsync(workingDirectory, arguments);

        if (cleanResult != 0)
        {
            ConsoleHelper.WriteWarning("[WARNUNG] 'dotnet clean' wurde mit Fehlern beendet oder keine Projektdatei gefunden.");
        }
        else
        {
            ConsoleHelper.WriteSuccess("[OK] 'dotnet clean' erfolgreich ausgefuehrt");
        }

        return cleanResult;
    }

    private async Task PerformFinalCleanup()
    {
        ConsoleHelper.WriteSection("Abschliessende Bereinigung...");
        
        var finalCleanup = await Task.Run(() => 
            _cleanupService.DeleteBinObjFolders(Directory.GetCurrentDirectory()));

        if (finalCleanup > 0)
        {
            ConsoleHelper.WriteSuccess($"[OK] {finalCleanup} verbleibende Ordner geloescht");
        }
    }
}
