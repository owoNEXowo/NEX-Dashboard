# NEX Thermal Center — TEST

**Standalone test executable, not a public release.** Reads supported temperatures and fan telemetry; previews curves, never writes fan/pump speed or changes BIOS. The stable Dashboard is not changed.

## Run the test

Download the NEX-Thermal-TEST-Installer artifact from the successful Thermal preview tests workflow, extract the ZIP, and open NEX-Thermal-Setup.exe. Setup installs per user, creates a Start menu shortcut when supported, and opens the test. Uses Windows 11's built-in .NET Framework. No PowerShell scripts are executed by this executable, no execution-policy changes, elevation, or drivers installed. The executable is unsigned; Windows may still block it. Do not disable security controls. SHA256.txt is the build checksum, not a digital signature.

The legacy .cmd and .ps1 files are developer-only and not needed for this installer. The test does not automatically install a hardware provider; CPU/Hot Spot and fan RPM availability depends on an already-running compatible local read-only provider. Windows disk and NVIDIA core temperature fallbacks are included. Missing values are shown as N/A. No physical hardware tests were performed on the CI runner.

Curve editing: choose temperature sources, rename or add channels and curves, drag the points, select a fixed percentage or a curve, and compare the preview target with read-only telemetry. Save preview settings locally. Nothing is applied to real cooling hardware. English-only standalone preview; not integrated into the stable Dashboard.
