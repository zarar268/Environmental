$html = Get-Content -Path "C:\Users\Wahid Computer\Desktop\care_design.html" -Raw
$matches = [regex]::Matches($html, "<img[^>]+>")
Write-Host "Total img tags found: $($matches.Count)"
foreach ($m in $matches) {
    Write-Host $m.Value
}
