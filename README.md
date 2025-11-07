# Clean-Full - dotnet Tool

Ein dotnet Tool, das `dotnet clean` ausführt und zusätzlich alle `bin/` und `obj/` Ordner rekursiv löscht.

## 🎯 Features

- ✅ Führt `dotnet clean` aus
- ✅ Löscht rekursiv alle `bin/` und `obj/` Ordner
- ✅ Unterstützt alle `dotnet clean` Parameter
- ✅ Dreistufige Bereinigung für vollständige Ordner-Entfernung
- ✅ Farbige Konsolen-Ausgaben für bessere Lesbarkeit
- ✅ Robuste Fehlerbehandlung

## 📦 Installation

### Global installieren
```bash
dotnet pack -c Release
dotnet tool install --global --add-source ./bin/Release CleanFull
```

### Aktualisieren
```bash
dotnet pack -c Release
dotnet tool update --global --add-source ./bin/Release CleanFull
```

### Deinstallieren
```bash
dotnet tool uninstall -g CleanFull
```

## 🚀 Verwendung

```bash
# Einfacher Clean
dotnet clean-full

# Mit Konfiguration
dotnet clean-full -c Release
dotnet clean-full --configuration Debug

# Für spezifische Solution/Projekt
dotnet clean-full MySolution.sln
dotnet clean-full MyProject.csproj

# Mit Verbosity
dotnet clean-full -v detailed

# Kombination mehrerer Parameter
dotnet clean-full -c Release --nologo -v minimal

# Hilfe anzeigen
dotnet clean-full --help
```

## 🏗️ Projekt-Struktur

```
Clean-Full/
├── Program.cs                    # Einstiegspunkt
├── CleanFullCommand.cs           # Hauptlogik und Orchestrierung
├── DirectoryCleanupService.cs    # Service zum Löschen von bin/obj Ordnern
├── DotnetCleanRunner.cs          # Ausführung von 'dotnet clean'
├── ConsoleHelper.cs              # Hilfsmethoden für Konsolen-Ausgaben
├── HelpDisplay.cs                # Anzeige der Hilfe-Informationen
└── Clean-Full.csproj             # Projekt-Konfiguration
```

### Clean Code Prinzipien

Das Projekt folgt Clean Code Prinzipien:

- **Single Responsibility Principle (SRP)**: Jede Klasse hat eine klare, einzelne Verantwortung
- **Separation of Concerns**: UI-Logik (Console), Business-Logik (Services) und Orchestrierung sind getrennt
- **Dependency Injection**: Services werden über Konstruktoren injiziert
- **Lesbarkeit**: Aussagekräftige Namen und gut strukturierter Code
- **Wartbarkeit**: Kleine, fokussierte Methoden
- **Erweiterbarkeit**: Neue Features können einfach hinzugefügt werden

### Klassenverantwortlichkeiten

| Klasse | Verantwortung |
|--------|--------------|
| `Program` | Einstiegspunkt der Anwendung |
| `CleanFullCommand` | Orchestrierung des gesamten Bereinigungsprozesses |
| `DirectoryCleanupService` | Suchen und Löschen von bin/obj Ordnern |
| `DotnetCleanRunner` | Ausführung des dotnet clean Befehls |
| `ConsoleHelper` | Formatierte Konsolen-Ausgaben |
| `HelpDisplay` | Anzeige der Hilfe-Informationen |

## 🔄 Bereinigungsprozess

Das Tool führt einen dreistufigen Bereinigungsprozess durch:

1. **Initiale Bereinigung**: Löscht alle bin/obj Ordner vor `dotnet clean`
2. **dotnet clean**: Führt den offiziellen dotnet clean Befehl aus
3. **Finale Bereinigung**: Löscht verbleibende bin/obj Ordner, die durch `dotnet clean` neu erstellt wurden

## ⚙️ Technische Details

- **Target Framework**: .NET 8.0
- **Tool Command Name**: `dotnet-clean-full`
- **Package ID**: CleanFull
- **Version**: 1.0.0

## 📝 Lizenz

Dieses Projekt ist für den persönlichen und kommerziellen Gebrauch frei verfügbar.

## 👤 Autor

Robin Smit
