param([Parameter(Mandatory=$true)][string]$Package)
$ErrorActionPreference='Stop'
$path=Join-Path $PSScriptRoot '..\src\NexDashboard.ps1'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
if ($errors.Count) {throw ($errors|Out-String)}
$fn=$ast.Find({param($n) $n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Install-NexThermalReaderFiles'},$true)
if (-not $fn) {throw 'Actual installer function missing'}
. ([scriptblock]::Create($fn.Extent.Text))
$Package=(Resolve-Path -LiteralPath $Package).Path
$root=Join-Path ([IO.Path]::GetTempPath()) ('NEX setup test '+[guid]::NewGuid().ToString('N'))
$dest=Join-Path $root 'installed reader'
$null=New-Item -ItemType Directory -Path $root
try {
    $expected=ConvertFrom-Json -InputObject ([IO.File]::ReadAllText((Join-Path $Package 'SHA256.json')))
    if (@($expected).Count -lt 100) {throw 'Expected real runtime package, not a fixture'}
    Install-NexThermalReaderFiles $Package $dest
    foreach ($entry in $expected) {
        if ((Get-FileHash -LiteralPath (Join-Path $dest $entry.Path)).Hash -ne $entry.Hash) {throw ('Installed file mismatch: '+$entry.Path)}
    }
    if (@(Get-ChildItem -LiteralPath $dest -File -Recurse).Count -ne @($expected).Count) {throw 'Installed count mismatch'}
    & (Join-Path $dest 'NexSensorReader.exe') --self-test
    if ($LASTEXITCODE -ne 0) {throw 'Installed reader self-test failed'}
    # Repeat to exercise upgrade/replace, not merely first install.
    Install-NexThermalReaderFiles $Package $dest
    & (Join-Path $dest 'NexSensorReader.exe') --self-test
    if ($LASTEXITCODE -ne 0) {throw 'Upgraded reader self-test failed'}
    # A bad manifest must fail before replacing existing installation.
    $bad=Join-Path $root 'bad package'
    $null=New-Item -ItemType Directory -Path $bad
    Copy-Item -LiteralPath (Join-Path $Package 'NexSensorReader.exe') -Destination $bad
    '[{"Path":"NexSensorReader.exe","Hash":"0000000000000000000000000000000000000000000000000000000000000000"}]' | Set-Content -LiteralPath (Join-Path $bad 'SHA256.json') -Encoding UTF8
    $failed=$false
    try {Install-NexThermalReaderFiles $bad $dest} catch {$failed=$true}
    if (-not $failed) {throw 'Bad hash accepted'}
    & (Join-Path $dest 'NexSensorReader.exe') --self-test
    if ($LASTEXITCODE -ne 0) {throw 'Valid prior install was lost'}
    Write-Host "Installer regression passed: $(@($expected).Count) real files, fresh installation, upgrade and bad hash."
} finally {Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue}
