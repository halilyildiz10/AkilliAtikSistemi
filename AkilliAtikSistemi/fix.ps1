$enc1254 = [System.Text.Encoding]::GetEncoding(1254)
$utf8 = [System.Text.Encoding]::UTF8
$files = Get-ChildItem -Path $PSScriptRoot -Recurse -Include *.cs,*.cshtml,*.css
$searchStr = [string][char]0xC3 + '|' + [string][char]0xC4 + '|' + [string][char]0xC5
foreach ($f in $files) {
    if ($f.Name -match "fix") { continue }
    $content = [System.IO.File]::ReadAllText($f.FullName, $utf8)
    if ($content -match $searchStr) {
        $bytes = $enc1254.GetBytes($content)
        $recovered = $utf8.GetString($bytes)
        [System.IO.File]::WriteAllText($f.FullName, $recovered, $utf8)
        Write-Host "Fixed: $($f.FullName)"
    }
}
Write-Host "Done!"
