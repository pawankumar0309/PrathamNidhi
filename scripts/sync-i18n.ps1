# Syncs missing keys from en.json into all other 23 i18n/*.json files without overwriting existing translations.
param(
    [string]$I18nDir = "$PSScriptRoot\..\windows\src\PrathamNidhi.Infrastructure\i18n"
)

$enPath = Join-Path $I18nDir "en.json"
if (-not (Test-Path $enPath)) { throw "en.json not found at $enPath" }

$enObj = Get-Content $enPath -Raw -Encoding UTF8 | ConvertFrom-Json
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
$updatedCount = 0

Get-ChildItem -Path $I18nDir -Filter "*.json" | Where-Object { $_.Name -ne "en.json" } | ForEach-Object {
    $raw = Get-Content $_.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    $map = [ordered]@{}
    foreach ($p in $raw.PSObject.Properties) { $map[$p.Name] = $p.Value }

    $added = 0
    foreach ($p in $enObj.PSObject.Properties) {
        if (-not $map.Contains($p.Name)) {
            $map[$p.Name] = $p.Value
            $added++
        }
    }

    if ($added -gt 0) {
        $json = ($map | ConvertTo-Json -Depth 4)
        [System.IO.File]::WriteAllText($_.FullName, $json + "`r`n", $utf8NoBom)
        Write-Host "Synced $added missing key(s) -> $($_.Name)"
        $updatedCount++
    }
}

Write-Host "Done. Updated $updatedCount file(s)."
