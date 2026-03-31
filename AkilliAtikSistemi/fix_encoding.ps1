[System.Text.Encoding]::RegisterProvider([System.Text.CodePagesEncodingProvider]::Instance)
$enc1254 = [System.Text.Encoding]::GetEncoding(1254)
$utf8 = [System.Text.Encoding]::UTF8

$dir = "c:\Users\Halil Yıldız\OneDrive\Desktop\VeriProje\AkilliAtikSistemi\AkilliAtikSistemi"
$files = Get-ChildItem -Path $dir -Recurse -Include *.cs,*.cshtml,*.css

foreach ($f in $files) {
    $content = [System.IO.File]::ReadAllText($f.FullName, $utf8)
    if ($content -match 'Ã|Ä|Å') {
        $bytes = $enc1254.GetBytes($content)
        $recovered = $utf8.GetString($bytes)
        [System.IO.File]::WriteAllText($f.FullName, $recovered, $utf8)
        Write-Host "Fixed: $($f.FullName)"
    }
}
Write-Host "Done!"
