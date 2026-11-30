param([switch]$SelfTest)
$ErrorActionPreference='Stop'
if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') {throw 'Start with Windows PowerShell -STA.'}
$source=Join-Path $PSScriptRoot 'NexThermal.cs'
Add-Type -Path $source -ReferencedAssemblies @('System.dll','System.Core.dll','System.Drawing.dll','System.Windows.Forms.dll','System.Management.dll','System.Web.Extensions.dll')
if ($SelfTest) {[NexThermal.App]::SelfTest(); Write-Host 'Thermal tests passed.'; return}
[NexThermal.App]::Run((Join-Path $env:LOCALAPPDATA 'NexDashboardThermalTest\preview.json'))
