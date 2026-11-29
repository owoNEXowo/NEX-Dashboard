<div align="center">

<a href="https://owonexowo.github.io/NEX-Dashboard/?lang=en"><img src="docs/assets/nex-readme-header.svg" alt="NEX Dashboard" width="100%"></a>

# NEX Dashboard

**Your terminal. Your style. Your control.**

A customizable Windows PowerShell dashboard for monitoring your PC, personalizing your terminal and managing Windows — all in one place.

[![Version](https://img.shields.io/github/v/release/owoNEXowo/NEX-Dashboard?sort=semver&label=Version&color=F5BDE6&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest)
![Windows](https://img.shields.io/badge/Windows-11-89B4FA?style=for-the-badge)
![PowerShell](https://img.shields.io/badge/PowerShell-5.1-CBA6F7?style=for-the-badge)
[![License](https://img.shields.io/badge/License-MIT-A6E3A1?style=for-the-badge)](LICENSE)

[![Downloads](https://img.shields.io/github/downloads/owoNEXowo/NEX-Dashboard/total?label=Downloads&color=94E2D5&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases)
[![Stars](https://img.shields.io/github/stars/owoNEXowo/NEX-Dashboard?label=Stars&color=F9E2AF&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/stargazers)
[![PowerShell checks](https://img.shields.io/github/actions/workflow/status/owoNEXowo/NEX-Dashboard/powershell-syntax.yml?branch=main&label=PowerShell%20checks&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/actions/workflows/powershell-syntax.yml)
[![Website checks](https://img.shields.io/github/actions/workflow/status/owoNEXowo/NEX-Dashboard/website-checks.yml?branch=main&label=Website%20checks&style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/actions/workflows/website-checks.yml)
![Languages](https://img.shields.io/badge/Languages-EN%20%7C%20RU%20%7C%20DE-F5BDE6?style=for-the-badge)

[![Website](https://img.shields.io/badge/NEX_Dashboard-Website-F5C2E7?style=for-the-badge)](https://owonexowo.github.io/NEX-Dashboard/?lang=en)
[![Download](https://img.shields.io/badge/Download-Latest_Release-A6E3A1?style=for-the-badge)](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest)

**English** · [Русский](README.ru.md) · [Deutsch](README.de.md)

</div>

**[Website](https://owonexowo.github.io/NEX-Dashboard/?lang=en) · [Download](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest) · [Get started](#installation) · [Features](#features) · [Screenshots](#screenshots-and-features) · [Security](#security) · [Support](#help-and-feedback)**

![NEX Dashboard overview](overview.png)

*Screenshot from an earlier version; current appearance may differ.* · [Screenshot gallery](https://owonexowo.github.io/NEX-Dashboard/?lang=en#gallery)

## Installation

### What you need

Windows 11 and Windows PowerShell 5.1. Windows Terminal is recommended for the full appearance and supported terminal features. A compatible Nerd Font is needed for icons.

### Option 1 — Download and install (recommended)

1. Open the [latest release](https://github.com/owoNEXowo/NEX-Dashboard/releases/latest) and find **Assets**.
2. Download the file named `NexDashboard-<version>-EasyInstall.zip` (not the source-code ZIP).
3. Right-click the downloaded archive, choose **Extract All**, then open the extracted folder.
4. Double-click `Install.cmd`. Review the prompts, confirm installation and choose your language, theme and preferences.

<details>
<summary><strong>Option 2 — Install with one PowerShell command</strong></summary>

Review the installer source first. Open Start, search for **Windows PowerShell** and open it. Copy the complete command below using GitHub’s copy button, paste it into PowerShell and press Enter. The command checks the installer’s SHA-256 against the published hash; only confirm the prompt if you trust the source. It then finds the latest stable release and verifies its files.

[install.ps1 — source](https://github.com/owoNEXowo/NEX-Dashboard/blob/211f61111d0ebd71c014f89d5752fe4bb875613e/install.ps1)

```powershell
& { $ErrorActionPreference='Stop'; $d=Join-Path ([IO.Path]::GetTempPath()) ('NexInstall-'+[guid]::NewGuid().ToString('N')); New-Item -ItemType Directory -Path $d | Out-Null; try { $p=Join-Path $d 'install.ps1'; Invoke-WebRequest -UseBasicParsing -Uri 'https://owonexowo.github.io/NEX-Dashboard/install.ps1' -OutFile $p -TimeoutSec 30; $h=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash; if ($h -ne '92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a') { throw 'Installer SHA-256 mismatch. Installation stopped.' }; Write-Host "SHA-256 verified: $h"; Write-Host "Installer: $p"; if ((Read-Host 'Run verified NEX installer? [y/N]') -match '^(y|yes|j|ja)$') { & $p } else { Write-Host 'Installation cancelled.' } } finally { Remove-Item -LiteralPath $d -Recurse -Force -ErrorAction SilentlyContinue } }
```

No WinGet or Scoop is required. If the browser or PowerShell blocks the command, use the ZIP method instead; do not disable protection.

</details>

### After installation

Open **Start**, search for **NEX Dashboard** and launch it, or reopen PowerShell. If setup offers to apply the shared appearance to all Windows Terminal profiles, choose whether you want that change. To change themes later, open Personalization in NEX.

**Already installed?** Use the Update Center inside NEX to check for compatible published releases.

## Features

- **Monitoring** — CPU, GPU, RAM, storage and network activity.
- **Personalization** — 32 color options, light mode, Fastfetch layouts, draggable cards and animations.
- **Windows tools** — file explorer, application launcher, startup manager, power plans and system diagnostics.
- **Terminal editor** — tabs, syntax highlighting, search and local code completion.
- **Benchmarks and storage** — time-limited CPU, RAM and GPU tests, read-only search for large files and folders.
- **Navigation and updates** — Ctrl+K search, F1 help, built-in widgets, configuration backup and Update Center.

Sensor availability depends on hardware and drivers. Benchmarks are not a full stability test; local completion is dictionary-based, not a full language server.

[Detailed features and version history](docs/overview-history.en.md)

### Useful shortcuts

| Shortcut | Action |
| :--- | :--- |
| `Ctrl+K` | Find a feature or action |
| `F1` | Open contextual help |
| `F6` | Open favorites |

## Screenshots and features

<table>
<tr>
<td width="50%" valign="top"><a href="system-monitor.png"><img src="system-monitor.png" alt="Live monitoring" width="100%"></a><br><strong>Live monitoring</strong><br>CPU, GPU, RAM, network and storage.</td>
<td width="50%" valign="top"><a href="theme-selector.png"><img src="theme-selector.png" alt="Personalization" width="100%"></a><br><strong>Personalization</strong><br>32 color options, light mode and Fastfetch.</td>
</tr>
<tr>
<td width="50%" valign="top"><a href="editor-completion.png"><img src="editor-completion.png" alt="Terminal Editor" width="100%"></a><br><strong>Terminal Editor</strong><br>Tabs, syntax colors and local completion.</td>
<td width="50%" valign="top"><a href="benchmark-center.png"><img src="benchmark-center.png" alt="Benchmark Center" width="100%"></a><br><strong>Benchmark Center</strong><br>Time-limited CPU, RAM and GPU tests.</td>
</tr>
<tr>
<td width="50%" valign="top"><a href="large-files.png"><img src="large-files.png" alt="File tools" width="100%"></a><br><strong>File tools</strong><br>Browse folders and find large files.</td>
<td width="50%" valign="top"><a href="update-center.png"><img src="update-center.png" alt="Update Center" width="100%"></a><br><strong>Update Center</strong><br>Compatible releases and SHA-256 checks.</td>
</tr>
</table>

*Screenshots from earlier versions; current appearance may differ.*

### 2.7.0 preview

Screenshots from the final FIX14 test build; the public version has the same interface without the TEST label.

| Benchmark Center | Pink light mode |
| :---: | :---: |
| ![Benchmark Center](benchmark-center.png) | ![Pink light mode](theme-light-pink.png) |

<details>
<summary>2.7.0 preview — Open file in editor tab</summary>

### Large files and folders

![Large files and folders](large-files.png)

### Rename preview

![Rename preview](rename-preview.png)

### Inline code completion

![Inline code completion](editor-completion.png)

### Open file in editor tab

![Open file in editor tab](editor-open-tab.png)

### Midnight Aurora light mode

![Midnight Aurora light mode](theme-light-aurora.png)

</details>


### More screenshots

*Earlier-version screenshots; current appearance may differ.*

<details>
<summary>Dashboard 2.6.0</summary>

### System Monitor
![System Monitor](system-monitor.png)

### Personalization
![Personalization](personalization.png)

### Update Center
![Update Center](update-center.png)

</details>

<details>
<summary>Other features — earlier screenshots (2.4.9)</summary>

### System Info
![System Info](system-info.png)

### Network
![Network](network.png)

### File Explorer
![File Explorer](file-explorer.png)

### System Health
![System Health](system-health.png)

</details>


<details>
<summary>Fastfetch styles</summary>

### Cards

![Fastfetch Cards](fastfetch-cards.png)

### System Overview

![Fastfetch System Overview](fastfetch-classic.png)

### Preset selector

![Fetch preset selector](fetch-presets.png)

</details>

<details>
<summary>Color themes</summary>

### Mint & Glacier (2.4.9)

| Mint | Glacier |
| :---: | :---: |
| ![Mint theme](theme-mint.png) | ![Glacier theme](theme-glacier.png) |

### Theme selector

![Built-in color themes](theme-selector.png)

</details>

## Security

VirusTotal results for v2.7.2 and the online installer, checked on 29 November 2026:

| File | Detections |
| --- | ---: |
| EasyInstall ZIP | [0/63](https://www.virustotal.com/gui/file/1efcf4fb79738fb5d65af35816bec1efefa8875de750238f2824a3fbe4b17e3f) |
| Public PowerShell script | [0/61](https://www.virustotal.com/gui/file/4f99ff473c986875ced40f58f1bf9aba74d7e83c1d28adc67d187deab9e5d047) |
| Online installer | [0/62](https://www.virustotal.com/gui/file/92dce529c347dfc1937dd68fd5ae7db5d71428c7022cb114e68e9d87f2a9179a) |

These reports apply only to the exact scanned files. Zero detections do not guarantee safety. Compare SHA-256 with the linked reports or [release checksums](https://github.com/owoNEXowo/NEX-Dashboard/releases/tag/v2.7.2). The online command checks integrity, not an independent digital signature. If the installer changes, its pinned hash and report must be updated; otherwise installation stops.

SHA-256 is a file fingerprint. Matching it confirms file integrity, not that the publisher or code is trustworthy.

## Help and feedback

Press `F1` → Support and feedback, or use `Ctrl+K`. GitHub opens in your browser; no reports are sent automatically.

[Report a bug](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Suggest a feature](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Share feedback](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

## Source and license

[PowerShell source](src/NexDashboard.ps1) · [Repository installer](installer/Install.cmd) · [Changelog](CHANGELOG.md) · [MIT License](LICENSE)

Third-party software, fonts and logos remain under their respective licenses.

Created by **NEX**.

## Release history

Detailed changes are available below and in the linked release notes.

[2.7.2](docs/release-notes/2.7.2.md) · [2.7.1](docs/release-notes/2.7.1.md) · [2.7.0](docs/release-notes/2.7.0.md) · [Changelog](CHANGELOG.md)

<details>
<summary><strong>Show detailed release history</strong></summary>

### What's new in 2.7.2

Need help? Open **F1 → Support and feedback** or find it using Ctrl+K. You can also use the NEX Update Center. GitHub opens in your browser; no reports or personal data are sent automatically.

[Report a bug](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=bug_report.md) · [Suggest a feature](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feature_request.md) · [Share feedback](https://github.com/owoNEXowo/NEX-Dashboard/issues/new?template=feedback.md)

[2.7.2](docs/release-notes/2.7.2.md)

### What's new in 2.7.1

- Update Center now shows installer size, live download progress, and SHA-256 verification status.

[2.7.1](docs/release-notes/2.7.1.md)

### What's new in 2.7.0

- **Built-in Terminal Editor:** Tabs, syntax colors, search with match navigation, mouse selection, clipboard, undo/redo, auto-pairs, auto-indent, local inline completion, matching brackets and zoom/reset.
- **File Explorer:** Clickable breadcrumbs, extension-preserving rename with live preview, optional Windows “Open with” registration and the NEX icon.
- **Benchmarks and storage:** Time-limited CPU, RAM and GPU workloads with selectable memory budgets and reports; read-only search for large files and folders.
- **Personalization and monitoring:** Theme-derived light mode, favorites (F6), adaptive sidebar, compact layout, home blocks, draggable monitor cards, smoother indicators and new status widgets.
- **Diagnostics and updates:** Read-only full PC scan, backed-up settings reset, F8 privilege switch through a replacement Terminal window, background release check and animated update feedback.

Benchmarks are not a complete stability test. Available sensors and safe memory budgets depend on the hardware and drivers. Code completion is dictionary-based, not a full language server. Zoom and elevation depend on Windows Terminal; F8 uses Windows UAC and replaces the session, so save work first.

[2.7.0 release notes](docs/release-notes/2.7.0.md) · [Website](https://owonexowo.github.io/NEX-Dashboard/)

### Previous release: what's new in 2.6.2

- Reorganized sidebar with optional group separators and grouped personalization settings.
- Adaptive information labels and improved startup card resizing for supported consoles.
- Live CPU, RAM and GPU process metrics, plus a Windows Resource Monitor shortcut.
- Automatic detection of local network adapter type; Ookla consent is remembered across Dashboard updates.
- Separate Windows Update and servicing restart indicators.
- Automated PowerShell 5.1 and 7 syntax, fetch layout and consent persistence tests.

The startup resize behavior depends on the console and PSReadLine version; long or multiline edits are not repainted. Per-process disk and network throughput are not included.

### Features added in 2.6.0

- **Dashboard Designer:** reorder or hide monitor cards, choose one or two columns, and preview the layout.
- **Startup Manager:** inspect startup apps and their commands, and open Windows startup settings.
- **Global Search:** press `Ctrl+K` to find Dashboard sections and key actions.
- **Plugin Manager:** enable built-in battery, session time and shortcut widgets. No external scripts are executed.
- **Animation Studio:** choose from five loading animations, adjust speed and preview the result.
- **Contextual help:** explanations inside setting dialogs, `F1` help, and clearer dotted setting rows.

**Updates:** from version 2.5.0 onward, use Update Center to check for and install compatible published releases. Local `.ps1` updates are still supported.

Public release: compatibility may vary by PC and terminal. Only run installers from a trusted source.

</details>

