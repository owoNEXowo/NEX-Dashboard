$ErrorActionPreference='Stop'
$path=Join-Path $PSScriptRoot '..\src\NexDashboard.ps1'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
if ($errors.Count) {throw ($errors|Out-String)}
foreach ($name in @('Get-NexThermalPreviewValue','New-NexThermalCurve','Test-NexThermalProfile')) {
    $f=$ast.Find({param($n) $n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq ('global:'+$name)},$true)
    if (-not $f) {throw "Missing function $name"}
    . ([scriptblock]::Create($f.Extent.Text))
}
$c=New-NexThermalCurve 'test'
if ((Get-NexThermalPreviewValue $c.Points 52.5) -ne 52.5 -or (Get-NexThermalPreviewValue $c.Points -1) -ne 40 -or (Get-NexThermalPreviewValue $c.Points 120) -ne 100) {throw 'Interpolation failed'}
$p=[pscustomobject]@{Curves=@($c);Channels=@([pscustomobject]@{Name='test';Mode='Curve';Curve=0;Percent=50;Rpm='';Duty=''})}
if (-not (Test-NexThermalProfile $p)) {throw 'Valid profile rejected'}
$c.Points[1].X=0
if (Test-NexThermalProfile $p) {throw 'Invalid duplicate temperature accepted'}
Write-Host 'Thermal preview tests passed.'
