$utf8BOM = New-Object System.Text.UTF8Encoding $true
$files = Get-ChildItem -Path $PSScriptRoot -Recurse -Include *.cs,*.cshtml,*.css
foreach ($f in $files) {
    if ($f.Name -match "add_bom|fix") { continue }
    $content = [System.IO.File]::ReadAllText($f.FullName)
    [System.IO.File]::WriteAllText($f.FullName, $content, $utf8BOM)
    Write-Host "Added BOM to $($f.Name)"
}
Write-Host "Done!"
