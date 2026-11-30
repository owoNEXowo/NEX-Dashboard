$ErrorActionPreference='Stop'
$path=Join-Path $PSScriptRoot '..\src\NexDashboard.ps1'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
if ($errors.Count) {throw ($errors|Out-String)}
foreach ($name in @('Get-NexThermalPreviewValue','New-NexThermalCurve','Test-NexThermalProfile','Get-NexThermalSensorRows','Merge-NexThermalChannels')) {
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

$fixture=@([pscustomobject]@{Id='/amdcpu/0/temperature/0';Name='CPU Tctl';Kind='Temperature';Value=56.4},[pscustomobject]@{Id='/gpu/0/temperature/1';Name='Hot Spot';Kind='Temperature';Value=62},[pscustomobject]@{Id='/nvme/0/temperature/0';Name='SSD';Kind='Temperature';Value=38},[pscustomobject]@{Id='/fan/0';Name='Fan';Kind='Fan';Value=1200},[pscustomobject]@{Id='/control/0';Name='Control';Kind='Control';Value=31},[pscustomobject]@{Id='/cpu/invalid';Name='Invalid';Kind='Temperature';Value=0})
$nested=New-Object 'System.Collections.Generic.List[object]'
$nested.Add($fixture)
$rows=@(Get-NexThermalSensorRows $nested)
if ($rows.Count -ne 5 -or $rows[0].Name -ne 'CPU Tctl' -or $rows[3].Value -ne 1200) {throw 'Sensor normalization failed'}
Merge-NexThermalChannels $empty $rows
Merge-NexThermalChannels $empty $rows
if ($empty.Channels.Count -ne 2 -or $empty.Channels[0].Curve -ne -1 -or $empty.Channels[0].Rpm -ne '/fan/0' -or $empty.Channels[1].Duty -ne '/control/0' -or -not (Test-NexThermalProfile $empty)) {throw 'Channel import failed'}
$empty.Channels[0].Name='Front';$empty.Channels[0].Curve=0
Merge-NexThermalChannels $empty $rows
if ($empty.Channels[0].Name -ne 'Front' -or $empty.Channels[0].Curve -ne 0) {throw 'User mapping overwritten'}
Write-Host 'Sensor and channel fixtures passed.'
