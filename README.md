# 🖼️ Bilderrahmen-WindowsAdmin

**Version:** 1.0.0  
**Erstellt:** 2025-12-09  
**Entwickler:** deStevie / sgiT Solution Engineering

---

## 📋 Übersicht

Windows Desktop-Anwendung mit zwei Hauptfunktionen:

### 🖼️ Bilderrahmen-Player
- Bilder und Videos im Loop anzeigen
- Sound an/aus umschaltbar  
- Konfigurierbarer Medienpfad
- Verschiedene Übergangseffekte
- Fullscreen-Modus

### ⚙️ Windows-Admin-Tool
- System-Informationen
- Dienste verwalten
- Prozess-Monitor
- Netzwerk-Tools
- PowerShell-Schnellzugriff

---

## 🛠️ Technologie

| Komponente | Technologie |
|------------|-------------|
| Sprache | C# 12 |
| Framework | .NET 8.0 (LTS) |
| UI | WPF (Windows Presentation Foundation) |
| Architektur | MVVM |
| Video/Audio | MediaElement |

---

## 📁 Projektstruktur

```
BilderrahmenAdmin/
├── src/
│   ├── Models/          # Datenmodelle
│   ├── ViewModels/      # MVVM ViewModels
│   ├── Views/           # XAML Views
│   ├── Services/        # Business Logic
│   └── Helpers/         # Utilities
├── Resources/
│   ├── Images/          # Icons, Logos
│   └── Themes/          # XAML Themes
├── Config/
│   └── appsettings.json # Konfiguration
├── docs/                # Dokumentation
└── logs/                # Log-Dateien
```

---

## 🚀 Quick Start

### Voraussetzungen
- Windows 10/11
- Visual Studio 2022
- .NET 8.0 SDK

### Build
```bash
# Solution öffnen
start BilderrahmenAdmin.sln

# Oder via CLI
dotnet build
dotnet run
```

---

## ⚙️ Konfiguration

Einstellungen in `Config/appsettings.json`:

```json
{
  "Player": {
    "MediaPath": "C:\\Users\\...\\Bilder",
    "IntervalSeconds": 10,
    "SoundEnabled": false
  }
}
```

---

## 📜 Lizenz

Proprietär - sgiT Solution Engineering

---

## 📞 Kontakt

**sgiT Solution Engineering**  
Website: [sgit.space](https://sgit.space)
