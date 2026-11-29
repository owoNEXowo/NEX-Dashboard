<div align="center">

<img src="docs/assets/nex-logo.webp" alt="NEX Dashboard" width="100">

# NEX Dashboard

A customizable Windows PowerShell dashboard for monitoring your PC, personalizing your terminal and managing Windows — all in one place.

![Version](https://img.shields.io/github/v/release/owoNEXowo/NEX-Dashboard?sort=semver&label=Version&color=F5BDE6&style=flat-square)
![Windows](https://img.shields.io/badge/Windows-11-89B4FA?style=flat-square)
![Downloads](https://img.shields.io/github/downloads/owoNEXowo/NEX-Dashboard/total?label=Downloads&color=94E2D5&style=flat-square)

**[Website](https://owonexowo.github.io/NEX-Dashboard/?lang=en) · [Download](https://github.com/owoNEXowo/NEX-Dashboard/releases)**

**English** · [Русский](README.ru.md) · [Deutsch](README.de.md)

</div>

![NEX Dashboard overview](overview.png)

*Screenshot from an earlier version; current appearance may differ.* · [Screenshot gallery](https://owonexowo.github.io/NEX-Dashboard/?lang=en#gallery)

## Installation

**Windows 11 · Windows PowerShell 5.1**

Recommended: download the EasyInstall ZIP from [Releases](https://github.com/owoNEXowo/NEX-Dashboard/releases), extract it and run `Install.cmd`. Follow the setup wizard.

<details>
<summary><strong>Alternative: installation with one PowerShell command</strong></summary>

Review the [exact scanned installer source](https://github.com/owoNEXowo/NEX-Dashboard/blob/211f61111d0ebd71c014f89d5752fe4bb875613e/install.ps1), then open Windows PowerShell 5.1. The command checks the installer’s pinned SHA-256 and asks for permission before running it. It then finds the latest stable release and verifies its files.

```powershell
& { $ErrorActionPreference='Stop'; $d=Join-Path ([IO.Path]::GetTempPath()) ('NexInstall-'+[guid]::NewGuid().ToString('N')); New-Item -ItemType Directory -Path $d | Out-Null; try { $p=Join-Path $d 'install.ps1'; Invoke-WebRequest -UseBasicParsing -Uri 'https://owonexowo.github.io/NEX-Dashboard/install.ps1' -OutFile $p -TimeoutSec 30; $h=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash; if ($h -ne '92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a') { throw 'Installer SHA-256 mismatch. Installation stopped.' }; Write-Host "SHA-256 verified: $h"; Write-Host "Installer: $p"; if ((Read-Host 'Run verified NEX installer? [y/N]') -match '^(y|yes|j|ja)$') { & $p } else { Write-Host 'Installation cancelled.' } } finally { Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue } }
```

No WinGet or Scoop is required. If the browser or PowerShell blocks the command, use the ZIP method instead; do not disable protection.

</details>

Already installed? Use the Update Center to check for compatible published releases.

## Features

- **Monitoring** — CPU, GPU, RAM, storage and network activity.
- **Personalization** — 32 color options, light mode, Fastfetch layouts, draggable cards and animations.
- **Windows tools** — file explorer, application launcher, startup manager, power plans and system diagnostics.
- **Terminal editor** — tabs, syntax highlighting, search and local code completion.
- **Benchmarks and storage** — time-limited CPU, RAM and GPU tests, read-only search for large files and folders.
- **Navigation and updates** — Ctrl+K search, F1 help, built-in widgets, configuration backup and Update Center.

Sensor availability depends on hardware and drivers. Benchmarks are not a full stability test; local completion is dictionary-based, not a full language server.

[Detailed features and version history](docs/overview-history.en.md)

## Security

VirusTotal results for v2.7.2 and the online installer, checked on 29 November 2026:

| File | Detections |
| --- | ---: |
| EasyInstall ZIP | [0/63](https://www.virustotal.com/gui/file/1efcf4fb79738fb5d65af35816bec1efefa8875de750238f2824a3fbe4b17e3f) |
| Public PowerShell script | [0/61](https://www.virustotal.com/gui/file/4f99ff473c986875ced40f58f1bf9aba74d7e83c1d28adc67d187deab9e5d047) |
| Online installer | [0/62](https://www.virustotal.com/gui/file/92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a) |

These reports apply only to the exact scanned files. Zero detections do not guarantee safety. Compare SHA-256 with the linked reports or [release checksums](https://github.com/owoNEXowo/NEX-Dashboard/releases/tag/v2.7.2). The online command checks integrity, not an independent digital signature. If the installer changes, its pinned hash and report must be updated; otherwise installation stops.

## Help and feedback

Press `F1` → Support and feedback, or use `Ctrl+K`. GitHub opens in your browser; no reports are sent automatically.

[Report a bug](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Suggest a feature](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Share feedback](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

---

[PowerShell source](src/NexDashboard.ps1) · [Repository installer](installer/Install.cmd) · [Changelog](CHANGELOG.md) · [MIT License](LICENSE)

Third-party software, fonts and logos remain under their respective licenses.

Created by **NEX**.
