<div align="center">

<img src="docs/assets/nex-logo.webp" alt="NEX Dashboard" width="100">

# NEX Dashboard

Ein anpassbares Dashboard für Windows PowerShell: PC-Monitoring, Terminal-Personalisierung und Windows-Verwaltung an einem Ort.

![Version](https://img.shields.io/github/v/release/owoNEXowo/NEX-Dashboard?sort=semver&label=Version&color=F5BDE6&style=flat-square)
![Windows](https://img.shields.io/badge/Windows-11-89B4FA?style=flat-square)
![Downloads](https://img.shields.io/github/downloads/owoNEXowo/NEX-Dashboard/total?label=Downloads&color=94E2D5&style=flat-square)

**[Website](https://owonexowo.github.io/NEX-Dashboard/?lang=de) · [Download](https://github.com/owoNEXowo/NEX-Dashboard/releases)**

[English](README.md) · [Русский](README.ru.md) · **Deutsch**

</div>

![NEX Dashboard overview](overview.png)

*Screenshot einer älteren Version; die aktuelle Oberfläche kann abweichen.* · [Screenshot-Galerie](https://owonexowo.github.io/NEX-Dashboard/?lang=de#gallery)

## Installation

**Windows 11 · Windows PowerShell 5.1**

Empfohlen: EasyInstall-ZIP unter [Releases](https://github.com/owoNEXowo/NEX-Dashboard/releases) herunterladen, entpacken und `Install.cmd` starten. Dem Setup-Assistenten folgen.

<details>
<summary><strong>Alternative: Installation mit einem PowerShell-Befehl</strong></summary>

Den [Quellcode des exakt geprüften Installers](https://github.com/owoNEXowo/NEX-Dashboard/blob/211f61111d0ebd71c014f89d5752fe4bb875613e/install.ps1) prüfen, dann Windows PowerShell 5.1 öffnen. Der Befehl überprüft den fest hinterlegten SHA-256-Hash des Installers und fragt vor der Ausführung nach Zustimmung. Der Installer ermittelt die neueste stabile Version und prüft ihre Dateien.

```powershell
& { $ErrorActionPreference='Stop'; $d=Join-Path ([IO.Path]::GetTempPath()) ('NexInstall-'+[guid]::NewGuid().ToString('N')); New-Item -ItemType Directory -Path $d | Out-Null; try { $p=Join-Path $d 'install.ps1'; Invoke-WebRequest -UseBasicParsing -Uri 'https://owonexowo.github.io/NEX-Dashboard/install.ps1' -OutFile $p -TimeoutSec 30; $h=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash; if ($h -ne '92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a') { throw 'Installer SHA-256 mismatch. Installation stopped.' }; Write-Host "SHA-256 verified: $h"; Write-Host "Installer: $p"; if ((Read-Host 'Run verified NEX installer? [y/N]') -match '^(y|yes|j|ja)$') { & $p } else { Write-Host 'Installation cancelled.' } } finally { Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue } }
```

WinGet und Scoop sind nicht erforderlich. Wenn Browser oder PowerShell den Befehl blockieren, die ZIP-Installation verwenden und den Schutz nicht deaktivieren.

</details>

Bereits installiert? Im Update-Center nach kompatiblen veröffentlichten Releases suchen.

## Funktionen

- **Monitoring** — CPU, GPU, RAM, Laufwerke und Netzwerkaktivität.
- **Personalisierung** — 32 Farboptionen, Hellmodus, Fastfetch-Layouts, verschiebbare Karten und Animationen.
- **Windows-Werkzeuge** — Dateimanager, Anwendungsstarter, Autostart, Energieverwaltung und Systemdiagnose.
- **Terminal-Editor** — Tabs, Syntaxfarben, Suche und lokale Codevervollständigung.
- **Benchmarks und Laufwerke** — zeitbegrenzte CPU-, RAM- und GPU-Tests sowie schreibgeschützte Suche nach großen Dateien und Ordnern.
- **Navigation und Updates** — Ctrl+K-Suche, F1-Hilfe, integrierte Widgets, Konfigurationssicherung und Update-Center.

Die Sensorverfügbarkeit hängt von Hardware und Treibern ab. Benchmarks ersetzen keinen vollständigen Stabilitätstest; die Vervollständigung basiert auf Wörterbüchern, nicht auf einem vollständigen Sprachserver.

[Detaillierte Funktionen und Versionshistorie](docs/overview-history.de.md)

## Sicherheit

VirusTotal-Ergebnisse für v2.7.2 und den Online-Installer, geprüft am 29. November 2026:

| Datei | Erkennungen |
| --- | ---: |
| EasyInstall-ZIP | [0/63](https://www.virustotal.com/gui/file/1efcf4fb79738fb5d65af35816bec1efefa8875de750238f2824a3fbe4b17e3f) |
| PowerShell-Hauptskript | [0/61](https://www.virustotal.com/gui/file/4f99ff473c986875ced40f58f1bf9aba74d7e83c1d28adc67d187deab9e5d047) |
| Online-Installer | [0/62](https://www.virustotal.com/gui/file/92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a) |

Die Berichte gelten nur für die konkret geprüften Dateien. Keine Erkennungen sind keine Sicherheitsgarantie. SHA-256 mit den Berichten oder [Release-Prüfsummen](https://github.com/owoNEXowo/NEX-Dashboard/releases/tag/v2.7.2) vergleichen. Der Befehl prüft die Integrität, nicht eine unabhängige digitale Signatur. Bei Änderungen des Installers müssen Hash und Bericht aktualisiert werden; sonst stoppt die Installation.

## Hilfe und Feedback

`F1` → Hilfe und Feedback öffnen oder mit `Ctrl+K` suchen. GitHub öffnet sich im Browser; Berichte werden nicht automatisch gesendet.

[Fehler melden](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Funktion vorschlagen](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Feedback geben](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

---

[PowerShell-Quellcode](src/NexDashboard.ps1) · [Repository-Installer](installer/Install.cmd) · [Changelog](CHANGELOG.md) · [MIT-Lizenz](LICENSE)

Für Drittsoftware, Schriftarten und Logos gelten weiterhin ihre jeweiligen Lizenzen.

Erstellt von **NEX**.
