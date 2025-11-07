namespace Clean_Full;

/// <summary>
/// Zeigt die Hilfe-Informationen für das Tool an
/// </summary>
internal static class HelpDisplay
{
    public static void Show()
    {
        Console.WriteLine("Clean-Full Tool - Wrapper für 'dotnet clean' mit zusätzlicher bin/obj Ordner-Löschung");
        Console.WriteLine();
        Console.WriteLine("VERWENDUNG:");
        Console.WriteLine("  dotnet clean-full [Optionen]");
        Console.WriteLine();
        Console.WriteLine("BESCHREIBUNG:");
        Console.WriteLine("  Löscht bin/obj Ordner, führt 'dotnet clean' aus und stellt sicher,");
        Console.WriteLine("  dass alle bin/obj Ordner vollständig entfernt wurden.");
        Console.WriteLine("  Alle Parameter werden direkt an 'dotnet clean' weitergeleitet.");
        Console.WriteLine();
        Console.WriteLine("BEISPIELE:");
        Console.WriteLine("  dotnet clean-full");
        Console.WriteLine("  dotnet clean-full -c Release");
        Console.WriteLine("  dotnet clean-full --configuration Debug");
        Console.WriteLine("  dotnet clean-full MySolution.sln");
        Console.WriteLine("  dotnet clean-full MyProject.csproj -v detailed");
        Console.WriteLine("  dotnet clean-full --framework net8.0");
        Console.WriteLine();
        Console.WriteLine("DOTNET CLEAN OPTIONEN:");
        Console.WriteLine("  <PROJECT | SOLUTION>      Das zu bereinigende Projekt oder die Solution");
        Console.WriteLine("  -c|--configuration        Konfiguration (Debug, Release, etc.)");
        Console.WriteLine("  -f|--framework            Framework-Moniker");
        Console.WriteLine("  -o|--output               Output-Verzeichnis");
        Console.WriteLine("  -r|--runtime              Runtime-Identifier");
        Console.WriteLine("  -v|--verbosity            Verbosity-Level (q[uiet], m[inimal], n[ormal], d[etailed], diag[nostic])");
        Console.WriteLine("  --nologo                  Unterdrückt das Copyright-Banner");
        Console.WriteLine();
        Console.WriteLine("Für weitere Informationen zu 'dotnet clean': https://learn.microsoft.com/dotnet/core/tools/dotnet-clean");
    }
}
