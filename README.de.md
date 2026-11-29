<div align="center">

<a href="https://owonexowo.github.io/NEX-Dashboard/?lang=de"><img src="docs/assets/nex-readme-header.svg" alt="NEX Dashboard" width="100%"></a>

# NEX Dashboard

**Dein Terminal. Dein Stil. Deine Kontrolle.**

Ein anpassbares Dashboard für Windows PowerShell: PC-Monitoring, Terminal-Personalisierung und Windows-Verwaltung an einem Ort.

[![Version](https://img.shields.io/github/v/release/owoNEXowo/NEX-Dashboard?sort=semver&label=Version&color=F5BDE6&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest)
![Windows](https://img.shields.io/badge/Windows-11-89B4FA?style=for-the-badge)
![PowerShell](https://img.shields.io/badge/PowerShell-5.1-CBA6F7?style=for-the-badge)
[![License](https://img.shields.io/badge/License-MIT-A6E3A1?style=for-the-badge)](LICENSE)

[![Downloads](https://img.shields.io/github/downloads/owoNEXowo/NEX-Dashboard/total?label=Downloads&color=94E2D5&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases)
[![Stars](https://img.shields.io/github/stars/owoNEXowo/NEX-Dashboard?label=Stars&color=F9E2AF&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/stargazers)
[![PowerShell checks](https://img.shields.io/github/actions/workflow/status/owoNEXowo/NEX-Dashboard/powershell-syntax.yml?branch=main&label=PowerShell%20checks&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/actions/workflows/powershell-syntax.yml)
[![Website checks](https://img.shields.io/github/actions/workflow/status/owoNEXowo/NEX-Dashboard/website-checks.yml?branch=main&label=Website%20checks&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/actions/workflows/website-checks.yml)
![Languages](https://img.shields.io/badge/Languages-EN%20%7C%20RU%20%7C%20DE-F5BDE6?style=for-the-badge)

[![Website](https://img.shields.io/badge/NEX_Dashboard-Website-F5C2E7?style=for-the-badge)](https://owonexowo.github.io/NEX-Dashboard/?lang=de)
[![Download](https://img.shields.io/badge/Download-Latest_Release-A6E3A1?style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest)

[English](README.md) · [Русский](README.ru.md) · **Deutsch**

</div>

**[Website](https://owonexowo.github.io/NEX-Dashboard/?lang=de) · [Download](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest) · [Installation](#installation) · [Funktionen](#funktionen) · [Screenshots](#screenshots-und-funktionen) · [Sicherheit](#sicherheit) · [Hilfe](#hilfe-und-feedback)**

![NEX Dashboard overview](overview.png)

*Screenshot einer älteren Version; die aktuelle Oberfläche kann abweichen.* · [Screenshot-Galerie](https://owonexowo.github.io/NEX-Dashboard/?lang=de#gallery)

## Installation

### Voraussetzungen

Windows 11 und Windows PowerShell 5.1. Für die vollständige Darstellung und unterstützte Terminalfunktionen wird Windows Terminal empfohlen. Für Symbole ist eine kompatible Nerd Font erforderlich.

### Option 1 — Herunterladen und installieren (empfohlen)

1. Das [neueste Release](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest) öffnen und den Bereich **Assets** suchen.
2. Die Datei `NexDashboard-<Version>-EasyInstall.zip` herunterladen (nicht das Quellcode-ZIP).
3. Mit der rechten Maustaste auf das Archiv klicken, **Alle extrahieren** wählen und den entpackten Ordner öffnen.
4. `Install.cmd` doppelt anklicken. Hinweise lesen, die Installation bestätigen und Sprache, Design sowie Einstellungen wählen.

<details>
<summary><strong>Option 2 — Installation mit einem PowerShell-Befehl</strong></summary>

Zuerst den Installer-Quellcode prüfen. Im Startmenü **Windows PowerShell** suchen und öffnen. Den vollständigen Befehl unten mit der GitHub-Kopierschaltfläche kopieren, in PowerShell einfügen und Enter drücken. Der Befehl vergleicht den SHA-256-Hash des Installers mit dem veröffentlichten Hash; die Ausführung nur bei Vertrauen in die Quelle bestätigen. Anschließend ermittelt der Installer die neueste stabile Version und prüft ihre Dateien.

[install.ps1 — source](https://github.com/owoNEXowo/NEX-Dashboard/blob/211f61111d0ebd71c014f89d5752fe4bb875613e/install.ps1)

```powershell
& { $ErrorActionPreference='Stop'; $d=Join-Path ([IO.Path]::GetTempPath()) ('NexInstall-'+[guid]::NewGuid().ToString('N')); New-Item -ItemType Directory -Path $d | Out-Null; try { $p=Join-Path $d 'install.ps1'; Invoke-WebRequest -UseBasicParsing -Uri 'https://owonexowo.github.io/NEX-Dashboard/install.ps1' -OutFile $p -TimeoutSec 30; $h=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash; if ($h -ne '92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a') { throw 'Installer SHA-256 mismatch. Installation stopped.' }; Write-Host "SHA-256 verified: $h"; Write-Host "Installer: $p"; if ((Read-Host 'Run verified NEX installer? [y/N]') -match '^(y|yes|j|ja)$') { & $p } else { Write-Host 'Installation cancelled.' } } finally { Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue } }
```

WinGet und Scoop sind nicht erforderlich. Wenn Browser oder PowerShell den Befehl blockieren, die ZIP-Installation verwenden und den Schutz nicht deaktivieren.

</details>

### Nach der Installation

Das **Startmenü** öffnen, nach **NEX Dashboard** suchen und es starten oder PowerShell erneut öffnen. Wenn der Assistent die gemeinsame Darstellung für alle Windows-Terminal-Profile anbietet, entscheiden, ob diese Änderung gewünscht ist. Das Design kann später in der Personalisierung von NEX geändert werden.

**Bereits installiert?** Im NEX Update-Center nach kompatiblen veröffentlichten Releases suchen.

## Funktionen

- **Monitoring** — CPU, GPU, RAM, Laufwerke und Netzwerkaktivität.
- **Personalisierung** — 32 Farboptionen, Hellmodus, Fastfetch-Layouts, verschiebbare Karten und Animationen.
- **Windows-Werkzeuge** — Dateimanager, Anwendungsstarter, Autostart, Energieverwaltung und Systemdiagnose.
- **Terminal-Editor** — Tabs, Syntaxfarben, Suche und lokale Codevervollständigung.
- **Benchmarks und Laufwerke** — zeitbegrenzte CPU-, RAM- und GPU-Tests sowie schreibgeschützte Suche nach großen Dateien und Ordnern.
- **Navigation und Updates** — Ctrl+K-Suche, F1-Hilfe, integrierte Widgets, Konfigurationssicherung und Update-Center.

Die Sensorverfügbarkeit hängt von Hardware und Treibern ab. Benchmarks ersetzen keinen vollständigen Stabilitätstest; die Vervollständigung basiert auf Wörterbüchern, nicht auf einem vollständigen Sprachserver.

[Detaillierte Funktionen und Versionshistorie](docs/overview-history.de.md)

### Nützliche Tastenkürzel

| Tastenkürzel | Aktion |
| :--- | :--- |
| `Ctrl+K` | Funktion oder Aktion suchen |
| `F1` | Kontexthilfe öffnen |
| `F6` | Favoriten öffnen |

## Screenshots und Funktionen

<table>
<tr>
<td width="50%" valign="top"><a href="system-monitor.png"><img src="system-monitor.png" alt="Live-Monitoring" width="100%"></a><br><strong>Live-Monitoring</strong><br>CPU, GPU, RAM, Netzwerk und Laufwerke.</td>
<td width="50%" valign="top"><a href="theme-selector.png"><img src="theme-selector.png" alt="Personalisierung" width="100%"></a><br><strong>Personalisierung</strong><br>32 Farboptionen, Hellmodus und Fastfetch.</td>
</tr>
<tr>
<td width="50%" valign="top"><a href="editor-completion.png"><img src="editor-completion.png" alt="Terminal-Editor" width="100%"></a><br><strong>Terminal-Editor</strong><br>Tabs, Syntaxfarben und lokale Vervollständigung.</td>
<td width="50%" valign="top"><a href="benchmark-center.png"><img src="benchmark-center.png" alt="Benchmark-Center" width="100%"></a><br><strong>Benchmark-Center</strong><br>Zeitbegrenzte CPU-, RAM- und GPU-Tests.</td>
</tr>
<tr>
<td width="50%" valign="top"><a href="large-files.png"><img src="large-files.png" alt="Dateiwerkzeuge" width="100%"></a><br><strong>Dateiwerkzeuge</strong><br>Dateimanager und Suche nach großen Dateien.</td>
<td width="50%" valign="top"><a href="update-center.png"><img src="update-center.png" alt="Update-Center" width="100%"></a><br><strong>Update-Center</strong><br>Kompatible Releases und SHA-256-Prüfung.</td>
</tr>
</table>

*Screenshots älterer Versionen; die aktuelle Oberfläche kann abweichen.*

### Vorschau auf 2.7.0

Screenshots des finalen FIX14-Testbuilds; die öffentliche Version hat dieselbe Oberfläche ohne TEST-Kennzeichnung.

| Benchmark-Center | Pink im Hellmodus |
| :---: | :---: |
| ![Benchmark-Center](benchmark-center.png) | ![Pink im Hellmodus](theme-light-pink.png) |

<details>
<summary>Vorschau auf 2.7.0 — Datei in Editor-Tab öffnen</summary>

### Große Dateien und Ordner

![Große Dateien und Ordner](large-files.png)

### Umbenennungsvorschau

![Umbenennungsvorschau](rename-preview.png)

### Inline-Codevervollständigung

![Inline-Codevervollständigung](editor-completion.png)

### Datei in Editor-Tab öffnen

![Datei in Editor-Tab öffnen](editor-open-tab.png)

### Midnight Aurora im Hellmodus

![Midnight Aurora im Hellmodus](theme-light-aurora.png)

</details>


### Weitere Screenshots

*Screenshots älterer Versionen; die aktuelle Oberfläche kann abweichen.*

<details>
<summary>Dashboard 2.6.0</summary>

### Systemmonitor
![Systemmonitor](system-monitor.png)

### Personalisierung
![Personalisierung](personalization.png)

### Update-Center
![Update-Center](update-center.png)

</details>

<details>
<summary>Weitere Funktionen — Screenshots aus Version 2.4.9</summary>

### Systeminformationen
![System Info](system-info.png)

### Netzwerk
![Network](network.png)

### Dateimanager
![File Explorer](file-explorer.png)

### Systemzustand
![System Health](system-health.png)

</details>


<details>
<summary>Fastfetch-Designs</summary>

### Karten

![Fastfetch Cards](fastfetch-cards.png)

### Systemübersicht

![Fastfetch System Overview](fastfetch-classic.png)

### Layout-Auswahl

![Fetch preset selector](fetch-presets.png)

</details>

<details>
<summary>Farbdesigns</summary>

### Mint & Glacier (2.4.9)

| Mint | Glacier |
| :---: | :---: |
| ![Mint theme](theme-mint.png) | ![Glacier theme](theme-glacier.png) |

### Design-Auswahl

![Built-in color themes](theme-selector.png)

</details>

## Sicherheit

VirusTotal-Ergebnisse für v2.7.2 und den Online-Installer, geprüft am 29. November 2026:

| Datei | Erkennungen |
| --- | ---: |
| EasyInstall-ZIP | [0/63](https://www.virustotal.com/gui/file/1efcf4fb79738fb5d65af35816bec1efefa8875de750238f2824a3fbe4b17e3f) |
| PowerShell-Hauptskript | [0/61](https://www.virustotal.com/gui/file/4f99ff473c986875ced40f58f1bf9aba74d7e83c1d28adc67d187deab9e5d047) |
| Online-Installer | [0/62](https://www.virustotal.com/gui/file/92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a) |

Die Berichte gelten nur für die konkret geprüften Dateien. Keine Erkennungen sind keine Sicherheitsgarantie. SHA-256 mit den Berichten oder [Release-Prüfsummen](https://github.com/owoNEXowo/NEX-Dashboard/releases/tag/v2.7.2) vergleichen. Der Befehl prüft die Integrität, nicht eine unabhängige digitale Signatur. Bei Änderungen des Installers müssen Hash und Bericht aktualisiert werden; sonst stoppt die Installation.

SHA-256 ist ein digitaler Fingerabdruck einer Datei. Ein passender Hash bestätigt ihre Integrität, aber nicht die Sicherheit des Codes oder die Vertrauenswürdigkeit des Anbieters.

## Hilfe und Feedback

`F1` → Hilfe und Feedback öffnen oder mit `Ctrl+K` suchen. GitHub öffnet sich im Browser; Berichte werden nicht automatisch gesendet.

[Fehler melden](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Funktion vorschlagen](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Feedback geben](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

## Quellcode und Lizenz

[PowerShell-Quellcode](src/NexDashboard.ps1) · [Repository-Installer](installer/Install.cmd) · [Changelog](CHANGELOG.md) · [MIT-Lizenz](LICENSE)

Für Drittsoftware, Schriftarten und Logos gelten weiterhin ihre jeweiligen Lizenzen.

Erstellt von **NEX**.

## Versionshistorie

Detaillierte Änderungen stehen unten und in den verlinkten Release-Hinweisen.

[2.7.2](docs/release-notes/2.7.2.md) · [2.7.1](docs/release-notes/2.7.1.md) · [2.7.0](docs/release-notes/2.7.0.md) · [Changelog](CHANGELOG.md)

<details>
<summary><strong>Detaillierte Versionshistorie anzeigen</strong></summary>

### Neuerungen in 2.7.2

Öffnen Sie **F1 → Hilfe und Feedback** oder suchen Sie mit Ctrl+K. Die Funktion ist auch im NEX Update-Center verfügbar. GitHub öffnet sich im Browser; Daten werden nicht automatisch gesendet.

[Fehler melden](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Funktion vorschlagen](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Feedback geben](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

[2.7.2](docs/release-notes/2.7.2.md)

### Neuerungen in 2.7.1

- Das Update-Center zeigt Downloadgröße, Live-Fortschritt und den SHA-256-Prüfstatus.

[2.7.1](docs/release-notes/2.7.1.md)

### Neuerungen in 2.7.0

- **Integrierter Terminal-Editor:** Tabs, Syntaxfarben, Suche mit Treffernavigation, Mausauswahl, Zwischenablage, Rückgängig/Wiederholen, automatische Klammerpaare und Einrückung, lokale Inline-Vervollständigung, Klammerhervorhebung und Zoom/Reset.
- **Dateimanager:** Anklickbare Pfadsegmente, Umbenennung mit Dateiendung und Live-Vorschau sowie optionale Registrierung unter „Öffnen mit“ mit NEX-Symbol.
- **Benchmarks und Laufwerke:** Zeitbegrenzte CPU-, RAM- und GPU-Tests mit wählbarem Speicherbudget und Berichten; schreibgeschützte Suche nach großen Dateien und Ordnern.
- **Personalisierung und Monitoring:** Designbasierter Hellmodus, Favoriten (F6), adaptive Seitenleiste, Kompaktlayout, Startblöcke, verschiebbare Monitorkarten, sanftere Anzeigen und neue Status-Widgets.
- **Diagnose und Updates:** Schreibgeschützte PC-Diagnose, Einstellungsreset mit Sicherung, F8-Berechtigungswechsel über ein Ersatz-Terminalfenster, Hintergrundprüfung und animierte Update-Anzeigen.

Benchmarks ersetzen keinen vollständigen Stabilitätstest. Sensoren und sichere Speicherbudgets hängen von Hardware und Treibern ab. Die Vervollständigung basiert auf Wörterbüchern, nicht auf einem vollständigen Sprachserver. Zoom und Berechtigungswechsel hängen von Windows Terminal ab; F8 nutzt UAC und ersetzt die Sitzung, daher vorher speichern.

[2.7.0 release notes](docs/release-notes/2.7.0.md) · [Website](https://owonexowo.github.io/NEX-Dashboard/)

### Vorherige Version: Neuerungen in 2.6.2

- Neu geordnetes Seitenmenü mit optionalen Trennlinien und gruppierten Personalisierungseinstellungen.
- Adaptive Beschriftungen und verbesserte Größenanpassung der Startkarten in unterstützten Konsolen.
- CPU-, RAM- und GPU-Metriken pro Prozess sowie eine Verknüpfung zum Windows-Ressourcenmonitor.
- Automatische Erkennung des lokalen Netzwerkadapters; Ookla-Zustimmung bleibt bei Dashboard-Updates erhalten.
- Getrennte Neustartanzeigen für Windows Update und Wartung.
- Automatische Syntax-, Layout- und Zustimmungstests für PowerShell 5.1 und 7.

Die Größenanpassung hängt von der Konsole und der PSReadLine-Version ab; lange oder mehrzeilige Eingaben werden nicht neu gezeichnet. Datenträger- und Netzwerkraten pro Prozess sind nicht enthalten.

### Neue Funktionen in 2.6.0

- **Dashboard-Designer:** Monitorkarten neu anordnen oder ausblenden, zwischen einer und zwei Spalten wählen und das Layout in der Vorschau ansehen.
- **Autostart-Manager:** Autostart-Programme und ihre Befehle anzeigen sowie die Windows-Autostart-Einstellungen öffnen.
- **Globale Suche:** mit `Ctrl+K` Dashboard-Bereiche und wichtige Aktionen finden.
- **Plugin-Manager:** integrierte Widgets für Akkustand, Sitzungsdauer und Schnellzugriffe aktivieren. Externe Skripte werden nicht ausgeführt.
- **Animationsstudio:** fünf Ladeanimationen, einstellbare Geschwindigkeit und Vorschau.
- **Kontexthilfe:** Erläuterungen in Einstellungsdialogen, Hilfe über `F1` und gepunktete Trennlinien in den Einstellungen.

**Updates:** ab Version 2.5.0 können kompatible veröffentlichte Releases über das Update-Center gesucht und installiert werden. Lokale `.ps1`-Updates bleiben möglich.

Öffentliche Version: Die Kompatibilität kann je nach PC und Terminal variieren. Installer nur aus vertrauenswürdigen Quellen ausführen.

</details>

