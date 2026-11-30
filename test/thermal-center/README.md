# NEX Thermal Center — TEST

Separate Windows GUI for NEX Dashboard. **Read-only telemetry and curve preview. No fan, pump, PWM or BIOS changes.** Stable Dashboard and PowerShell profile are untouched.

## Setup

1. Download the test branch ZIP and extract the whole archive.
2. Open test/thermal-center and run Install-Test.cmd after reviewing the source. It compiles and tests the UI using Windows PowerShell 5.1 and Windows' built-in .NET Framework.
3. Optional: setup downloads the official LibreHardwareMonitor 0.9.6 portable ZIP and verifies its published SHA-256. It saves the archive but does not start the provider or install drivers.
4. Open Start-Thermal.cmd in %LOCALAPPDATA%/NexDashboardThermalTest.

## Sensors

Reads an already-running compatible local provider from older LibreHardwareMonitor WMI (root/LibreHardwareMonitor) or local-only http://127.0.0.1:8085/data.json. It does not enable any server, access remote hosts, or send writes. CPU package/Tctl/Tdie, CCD, GPU core/hot spot, storage temperatures, RPM and control duty appear only if the provider reports them. CPU hotspot is not universal; CCD temperatures are not labeled as CPU hotspot. The Windows Storage reliability counters and NVIDIA's installed nvidia-smi provide read-only fallbacks for supported physical disk temperatures, GPU core temperature and reported GPU fan duty. These fallbacks do not supply CPU temperature or GPU hot spot. Unsupported readings are unavailable, never invented. Select actual RPM and duty sensors separately; there is no assumption their IDs correspond.

## Preview

Create/rename channels and curves, select fixed percent or assign a curve, pick a live temperature source, drag the pink points, and compare the calculated target with actual RPM/duty. Green marker follows live temperature. Profiles are saved separately as preview.json; no changes are applied to hardware. Initial points are illustrative, not recommended cooling settings. Real control is out of scope until hardware-specific support, exclusive control and fail-safe behavior can be validated on physical hardware.

Windows CI checks compilation and interpolation, missing readings, and profile validation; no real hardware or visual validation in CI. The preview is English only. Provider: [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases/tag/v0.9.6), separate project and licenses.
