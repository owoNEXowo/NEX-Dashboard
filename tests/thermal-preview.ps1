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
if ((Get-NexThermalPreviewValue $c.Points -1) -ne 40 -or (Get-NexThermalPreviewValue $c.Points 120) -ne 100) {throw 'Interpolation failed'}
foreach ($pt in $c.Points) {if ([Math]::Abs((Get-NexThermalPreviewValue $c.Points $pt.X)-$pt.Y) -gt 0.00001) {throw 'Curve misses control point'}}
$prev=-1.0
for ($x=0.0;$x -le 110;$x+=0.25) {
    $v=Get-NexThermalPreviewValue $c.Points $x
    if ($v -lt $prev-0.00001 -or $v -lt 0 -or $v -gt 100) {throw 'Curve overshoot or non-monotone segment'}
    $prev=$v
}
$left=(Get-NexThermalPreviewValue $c.Points 65)-(Get-NexThermalPreviewValue $c.Points 64.999)
$right=(Get-NexThermalPreviewValue $c.Points 65.001)-(Get-NexThermalPreviewValue $c.Points 65)
if ([Math]::Abs($left-$right) -gt 0.00001) {throw 'Curve tangent is discontinuous'}
$p=[pscustomobject]@{Curves=@($c);Channels=@([pscustomobject]@{Name='test';Mode='Curve';Curve=0;Percent=50;Rpm='';Duty=''})}
if (-not (Test-NexThermalProfile $p)) {throw 'Valid profile rejected'}
$c.Points[1].X=0
if (Test-NexThermalProfile $p) {throw 'Invalid duplicate temperature accepted'}
Write-Host 'Thermal preview tests passed.'

$empty=[pscustomobject]@{Curves=@((New-NexThermalCurve 'empty'));Channels=@()}
if (-not (Test-NexThermalProfile $empty)) {throw 'Empty fan selection must be valid'}
