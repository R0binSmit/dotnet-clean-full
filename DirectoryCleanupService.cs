namespace Clean_Full;

/// <summary>
/// Service zum Löschen von bin/obj Ordnern
/// </summary>
internal class DirectoryCleanupService
{
    private readonly string[] _targetDirectories = { "bin", "obj" };

    public int DeleteBinObjFolders(string rootDirectory)
    {
        int deletedCount = 0;

        try
        {
            var foldersToDelete = FindTargetDirectories(rootDirectory);

            if (foldersToDelete.Count == 0)
            {
                return 0;
            }

            foreach (var folder in foldersToDelete)
            {
                if (TryDeleteDirectory(folder))
                {
                    deletedCount++;
                }
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteError($"[FEHLER] Fehler beim Suchen der Ordner: {ex.Message}");
        }

        return deletedCount;
    }

    private List<string> FindTargetDirectories(string rootDirectory)
    {
        var allFolders = new List<string>();

        foreach (var targetDir in _targetDirectories)
        {
            try
            {
                var foundDirs = Directory.GetDirectories(rootDirectory, targetDir, SearchOption.AllDirectories);
                allFolders.AddRange(foundDirs);
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteWarning($"[!] Fehler beim Suchen von '{targetDir}' Ordnern: {ex.Message}");
            }
        }

        return allFolders;
    }

    private bool TryDeleteDirectory(string folder)
    {
        try
        {
            if (!Directory.Exists(folder))
            {
                return false;
            }

            Console.WriteLine($"  -> Loesche: {folder}");
            
            // Entferne ReadOnly-Attribute rekursiv von allen Dateien
            RemoveReadOnlyAttributes(folder);
            
            // Lösche den Ordner
            Directory.Delete(folder, recursive: true);
            
            // Verifiziere, dass der Ordner gelöscht wurde
            return !Directory.Exists(folder);
        }
        catch (UnauthorizedAccessException ex)
        {
            ConsoleHelper.WriteWarning($"  [!] Zugriff verweigert: {folder}");
            ConsoleHelper.WriteWarning($"      Grund: {ex.Message}");
            return false;
        }
        catch (IOException ex)
        {
            ConsoleHelper.WriteWarning($"  [!] IO-Fehler: {folder}");
            ConsoleHelper.WriteWarning($"      Grund: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteWarning($"  [!] Konnte nicht geloescht werden: {folder}");
            ConsoleHelper.WriteWarning($"      Grund: {ex.Message}");
            return false;
        }
    }

    private void RemoveReadOnlyAttributes(string directory)
    {
        try
        {
            var dirInfo = new DirectoryInfo(directory);
            
            // Entferne ReadOnly vom Ordner selbst
            if ((dirInfo.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            {
                dirInfo.Attributes &= ~FileAttributes.ReadOnly;
            }

            // Entferne ReadOnly von allen Dateien
            foreach (var file in dirInfo.GetFiles("*", SearchOption.AllDirectories))
            {
                if ((file.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    file.Attributes &= ~FileAttributes.ReadOnly;
                }
            }

            // Entferne ReadOnly von allen Unterordnern
            foreach (var subDir in dirInfo.GetDirectories("*", SearchOption.AllDirectories))
            {
                if ((subDir.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    subDir.Attributes &= ~FileAttributes.ReadOnly;
                }
            }
        }
        catch
        {
            // Ignoriere Fehler beim Entfernen von ReadOnly-Attributen
            // Directory.Delete wird dann den ursprünglichen Fehler werfen
        }
    }
}
