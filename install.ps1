# NEX Dashboard - online installer (test build)
& {
[CmdletBinding()]
param([switch]$CheckOnly, [string]$ReleaseTag)

$ErrorActionPreference = 'Stop'
$repo = 'owoNEXowo/NEX-Dashboard'
$headers = @{
    'User-Agent' = 'NEX-Dashboard-OnlineInstaller'
    'Accept' = 'application/vnd.github+json'
    'X-GitHub-Api-Version' = '2022-11-28'
}
# Keep the web bootstrap ASCII-only: Windows PowerShell may decode HTTP text as Latin-1.
$messages = @{
    en = @{ Find='Finding the latest stable release...'; Download='Downloading'; Verify='Verifying SHA-256...'; Verified='Archive and PowerShell file verified.'; Start='Opening the original NEX setup wizard...'; Done='Setup finished. Reopen PowerShell.'; Cancel='Setup cancelled.'; Check='Check passed. No installation or settings changes were made.'; Cleanup='Could not remove temporary installer files.' }
    ru = @{ Find=[regex]::Unescape('\u041f\u043e\u0438\u0441\u043a \u043f\u043e\u0441\u043b\u0435\u0434\u043d\u0435\u0433\u043e \u0441\u0442\u0430\u0431\u0438\u043b\u044c\u043d\u043e\u0433\u043e \u0440\u0435\u043b\u0438\u0437\u0430...'); Download=[regex]::Unescape('\u0421\u043a\u0430\u0447\u0438\u0432\u0430\u043d\u0438\u0435'); Verify=[regex]::Unescape('\u041f\u0440\u043e\u0432\u0435\u0440\u043a\u0430 SHA-256...'); Verified=[regex]::Unescape('\u0410\u0440\u0445\u0438\u0432 \u0438 \u0444\u0430\u0439\u043b PowerShell \u043f\u0440\u043e\u0432\u0435\u0440\u0435\u043d\u044b.'); Start=[regex]::Unescape('\u0417\u0430\u043f\u0443\u0441\u043a \u043e\u0440\u0438\u0433\u0438\u043d\u0430\u043b\u044c\u043d\u043e\u0433\u043e \u043c\u0430\u0441\u0442\u0435\u0440\u0430 NEX...'); Done=[regex]::Unescape('\u0423\u0441\u0442\u0430\u043d\u043e\u0432\u043a\u0430 \u0437\u0430\u0432\u0435\u0440\u0448\u0435\u043d\u0430. \u041e\u0442\u043a\u0440\u043e\u0439\u0442\u0435 PowerShell \u0437\u0430\u043d\u043e\u0432\u043e.'); Cancel=[regex]::Unescape('\u0423\u0441\u0442\u0430\u043d\u043e\u0432\u043a\u0430 \u043e\u0442\u043c\u0435\u043d\u0435\u043d\u0430.'); Check=[regex]::Unescape('\u041f\u0440\u043e\u0432\u0435\u0440\u043a\u0430 \u043f\u0440\u043e\u0439\u0434\u0435\u043d\u0430. \u0423\u0441\u0442\u0430\u043d\u043e\u0432\u043a\u0430 \u043d\u0435 \u0432\u044b\u043f\u043e\u043b\u043d\u044f\u043b\u0430\u0441\u044c, \u043d\u0430\u0441\u0442\u0440\u043e\u0439\u043a\u0438 \u043d\u0435 \u0438\u0437\u043c\u0435\u043d\u0435\u043d\u044b.'); Cleanup=[regex]::Unescape('\u041d\u0435 \u0443\u0434\u0430\u043b\u043e\u0441\u044c \u0443\u0434\u0430\u043b\u0438\u0442\u044c \u0432\u0440\u0435\u043c\u0435\u043d\u043d\u044b\u0435 \u0444\u0430\u0439\u043b\u044b \u0443\u0441\u0442\u0430\u043d\u043e\u0432\u0449\u0438\u043a\u0430.') }
    de = @{ Find='Neueste stabile Version wird gesucht...'; Download='Download'; Verify=[regex]::Unescape('SHA-256 wird gepr\u00fcft...'); Verified=[regex]::Unescape('Archiv und PowerShell-Datei wurden gepr\u00fcft.'); Start=[regex]::Unescape('Der urspr\u00fcngliche NEX-Setup-Assistent wird gestartet...'); Done=[regex]::Unescape('Setup abgeschlossen. PowerShell erneut \u00f6ffnen.'); Cancel='Setup abgebrochen.'; Check=[regex]::Unescape('Pr\u00fcfung erfolgreich. Keine Installation oder Einstellungs\u00e4nderung.'); Cleanup=[regex]::Unescape('Tempor\u00e4re Installationsdateien konnten nicht entfernt werden.') }
}
$lang = [Globalization.CultureInfo]::CurrentUICulture.TwoLetterISOLanguageName
if (-not $messages.ContainsKey($lang)) { $lang = 'en' }
$m = $messages[$lang]

function Get-NexInstallerAsset {
    param($Release, [string]$Name, [long]$Limit)
    $items = @($Release.assets | Where-Object { $_.name -ceq $Name -and $_.state -eq 'uploaded' })
    if ($items.Count -ne 1) { throw "Missing or ambiguous release asset: $Name" }
    $a = $items[0]
    $url = 'https://github.com/' + $repo + '/releases/download/' + $Release.tag_name + '/' + $Name
    if ($a.browser_download_url -cne $url -or [string]$a.digest -notmatch '^sha256:[0-9a-fA-F]{64}$' -or [long]$a.size -le 0 -or [long]$a.size -gt $Limit) {
        throw "Invalid release metadata: $Name"
    }
    [pscustomobject]@{ Name=$Name; Url=$url; Size=[long]$a.size; Hash=([string]$a.digest).Substring(7) }
}

function Assert-NexInstallerFile {
    param([string]$Path, $Asset)
    $item = Get-Item -LiteralPath $Path
    if ($item.PSIsContainer -or $item.Length -ne $Asset.Size) { throw "File size mismatch: $($Asset.Name)" }
    if ((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ine $Asset.Hash) { throw "SHA-256 mismatch: $($Asset.Name)" }
}

if ([Environment]::OSVersion.Platform -ne [PlatformID]::Win32NT) { throw 'NEX Dashboard requires Windows.' }
if ($PSVersionTable.PSVersion -lt [version]'5.1') { throw 'PowerShell 5.1 or later is required.' }

$temp = $null
$oldTls = [Net.ServicePointManager]::SecurityProtocol
try {
    if ($PSVersionTable.PSEdition -eq 'Desktop') {
        [Net.ServicePointManager]::SecurityProtocol = $oldTls -bor [Net.SecurityProtocolType]::Tls12
    }
    Write-Host 'NEX Dashboard / Online Installer' -ForegroundColor Magenta
    if ($ReleaseTag) { Write-Host ('Finding explicitly selected preview: ' + $ReleaseTag) -ForegroundColor Cyan } else { Write-Host $m.Find -ForegroundColor Cyan }
    if ($ReleaseTag) {
        if ($ReleaseTag -cnotmatch '^v\d+\.\d+\.\d+-preview\.[1-9]\d*$') { throw 'Invalid explicit preview tag.' }
        $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$repo/releases/tags/$ReleaseTag" -Headers $headers -TimeoutSec 30
        if ($null -eq $release -or $release.draft -ne $false -or $release.prerelease -ne $true -or $release.tag_name -cne $ReleaseTag) { throw 'No matching published preview release.' }
    } else {
        $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$repo/releases/latest" -Headers $headers -TimeoutSec 30
        if ($null -eq $release -or $release.draft -ne $false -or $release.prerelease -ne $false -or [string]$release.tag_name -cnotmatch '^v(\d+\.\d+\.\d+)$') { throw 'No supported stable release was returned by GitHub.' }
    }
    # Extract the validated version without depending on the automatic Matches variable.
    $version = ([string]$release.tag_name).Substring(1)
    $zipAsset = Get-NexInstallerAsset $release "NexDashboard-$version-EasyInstall.zip" 100MB
    $scriptAsset = Get-NexInstallerAsset $release "NexDashboard-$version-Public.ps1" 20MB
    Write-Host "Version: $version"
    $temp = Join-Path ([IO.Path]::GetTempPath()) ('NexOnline-' + [guid]::NewGuid().ToString('N'))
    $null = New-Item -ItemType Directory -Path $temp
    $zip = Join-Path $temp $zipAsset.Name
    Write-Host ('{0}: {1:N0} bytes' -f $m.Download, $zipAsset.Size) -ForegroundColor Cyan
    $request = [Net.HttpWebRequest][Net.WebRequest]::Create($zipAsset.Url)
    $request.UserAgent = 'NEX-Dashboard-OnlineInstaller'
    $request.Timeout = 30000
    $request.ReadWriteTimeout = 30000
    $request.AllowAutoRedirect = $true
    $request.MaximumAutomaticRedirections = 5
    $response = $null; $stream = $null; $file = $null
    $received = 0L; $timer = [Diagnostics.Stopwatch]::StartNew()
    try {
        $response = [Net.HttpWebResponse]$request.GetResponse()
        if ($response.ResponseUri.Scheme -ne 'https' -or [int]$response.StatusCode -ne 200) { throw 'Invalid download response.' }
        if ($response.ContentLength -ge 0 -and $response.ContentLength -ne $zipAsset.Size) { throw 'Download size mismatch.' }
        $stream = $response.GetResponseStream()
        $file = [IO.File]::Open($zip,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::None)
        $buffer = New-Object byte[] 32768
        while ($true) {
            if ($timer.ElapsedMilliseconds -gt 120000) { throw 'Download timed out.' }
            $n = $stream.Read($buffer,0,$buffer.Length)
            if ($n -eq 0) { break }
            if ($received + $n -gt $zipAsset.Size) { throw 'Download exceeded expected size.' }
            $file.Write($buffer,0,$n)
            $received += $n
            Write-Progress -Activity $m.Download -PercentComplete ([int](100 * $received / $zipAsset.Size))
        }
    } finally {
        if ($file) { $file.Dispose() }
        if ($stream) { $stream.Dispose() }
        if ($response) { $response.Dispose() }
        $request.Abort()
        Write-Progress -Activity $m.Download -Completed
    }
    Write-Host $m.Verify -ForegroundColor Cyan
    Assert-NexInstallerFile $zip $zipAsset
    $stage = Join-Path $temp 'setup'
    Expand-Archive -LiteralPath $zip -DestinationPath $stage
    $setup = Join-Path $stage 'Install.cmd'
    if (-not (Test-Path -LiteralPath $setup -PathType Leaf)) { throw 'Install.cmd is missing from the release.' }
    $scriptCandidates = @(
        (Join-Path $stage $scriptAsset.Name)
        (Join-Path $stage 'src/NexDashboard.ps1')
    ) | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf }
    if (@($scriptCandidates).Count -ne 1) { throw 'Missing or ambiguous PowerShell payload in release archive.' }
    Assert-NexInstallerFile (@($scriptCandidates)[0]) $scriptAsset
    Write-Host $m.Verified -ForegroundColor Green
    if ($CheckOnly) {
        Write-Host $m.Check -ForegroundColor Green
        return
    }
    Write-Host $m.Start -ForegroundColor Cyan
    & $setup
    $result = $LASTEXITCODE
    if ($result -eq 2) { Write-Host $m.Cancel -ForegroundColor Yellow }
    elseif ($result -ne 0) { throw "NEX setup failed (exit code $result)." }
    else { Write-Host $m.Done -ForegroundColor Green }
} finally {
    if ($PSVersionTable.PSEdition -eq 'Desktop') { [Net.ServicePointManager]::SecurityProtocol = $oldTls }
    if ($temp -and (Test-Path -LiteralPath $temp -PathType Container)) {
        try { Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction Stop }
        catch { Write-Warning $m.Cleanup }
    }
}
} @args
