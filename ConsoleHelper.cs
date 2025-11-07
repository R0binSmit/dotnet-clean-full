namespace Clean_Full;

/// <summary>
/// Hilfsmethoden für formatierte Konsolen-Ausgaben
/// </summary>
internal static class ConsoleHelper
{
    static ConsoleHelper()
    {
        try
        {
            // Setze Console-Encoding auf UTF-8 für Emoji-Unterstützung
            Console.OutputEncoding = System.Text.Encoding.UTF8;
        }
        catch
        {
            // Fallback: Wenn UTF-8 nicht gesetzt werden kann, ignoriere den Fehler
            // und verwende die Standard-Codepage
        }
    }

    public static void WriteHeader()
    {
        Console.WriteLine("Clean-Full Tool");
        Console.WriteLine("================");
        Console.WriteLine();
    }

    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteInfo(string message)
    {
        Console.WriteLine(message);
    }

    public static void WriteSection(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
    }
}
