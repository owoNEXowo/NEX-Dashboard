param([switch]$SkipProvider)
$ErrorActionPreference='Stop'
$root=Join-Path $env:LOCALAPPDATA 'NexDashboardThermalTest'
$source=Join-Path $PSScriptRoot 'NexThermal.cs'
$launch=Join-Path $PSScriptRoot 'Start-Thermal.ps1'
if (!(Test-Path -LiteralPath $source -PathType Leaf) -or !(Test-Path -LiteralPath $launch -PathType Leaf)) {throw 'Extract the entire test ZIP before running setup.'}
Write-Host 'NEX Thermal Center TEST - separate read-only preview. No changes to installed Dashboard or fan settings.'
if ((Read-Host 'Install the test for this Windows account? [y/N]') -notmatch '^(y|yes|j|ja)$') {return}
New-Item -ItemType Directory -Path $root -Force | Out-Null
& $launch -SelfTest
Copy-Item -LiteralPath $source,$launch -Destination $root -Force
$cmd=Join-Path $root 'Start-Thermal.cmd'
[IO.File]::WriteAllLines($cmd,[string[]]@('@echo off','"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -STA -File "%~dp0Start-Thermal.ps1"','if errorlevel 1 pause'),[Text.Encoding]::ASCII)
if (!$SkipProvider -and (Read-Host 'Download optional official LibreHardwareMonitor 0.9.6 portable ZIP? [y/N]') -match '^(y|yes|j|ja)$') {
    $url='https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases/download/v0.9.6/LibreHardwareMonitor.zip'
    $expected='086d9f1b5a99e643edc2cfaaac16051685b551e4c5ac0b32a57c58c0e529c001'
    $temp=Join-Path ([IO.Path]::GetTempPath()) ('NexThermal-'+[guid]::NewGuid().ToString('N')+'.zip')
    try {
        Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $temp -TimeoutSec 120
        if ((Get-FileHash -LiteralPath $temp -Algorithm SHA256).Hash -ne $expected) {throw 'Provider SHA-256 mismatch; download not installed.'}
        $zip=Join-Path $root 'LibreHardwareMonitor-v0.9.6.zip'
        Copy-Item -LiteralPath $temp -Destination $zip -Force
        Write-Host "Verified optional portable provider saved: $zip"
        Write-Host 'No driver or provider was started.'
    } finally {Remove-Item -LiteralPath $temp -Force -ErrorAction SilentlyContinue}
}
Write-Host "Installed test: $cmd"
Write-Host 'Preview only. Keep existing BIOS/Fan Control configuration unchanged.'
if ((Read-Host 'Open Thermal Center preview now? [y/N]') -match '^(y|yes|j|ja)$') {Start-Process -FilePath $cmd}
